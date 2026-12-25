using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ReactionPuzzle : MonoBehaviour, IPuzzle
{
    [Header("Puzzle Objects")]
    [SerializeField] private Slider[] _reactionSliders;
    [SerializeField] private RectTransform[] _targets;
    [Header("Puzzle Properties")]
    [SerializeField] private float _minTargetSize = 0.1f, _maxTargetSize = 0.3f;
    [SerializeField] private float _sliderStartSpeed = 1f, _sliderSpeedCoefficient = 0.8f;
    [Header("Сontrol")]
    [SerializeField] private KeyCode _exitPuzzleButton = KeyCode.Escape;
    [SerializeField] private KeyCode _stopSliderButton = KeyCode.Space;
    private UnityEvent _onPuzzleSolved;
    [Header("Player Freeze")]
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private CinemachineInputAxisController _cinemachine;
    [Header("MOBILE")]
    private bool _click = false;

    private void OnEnable()
    {
        MovePlayer(false); //отключать управление камеры и персонажа
        GeneratePuzzle(); //генерация головоломки
        StartCoroutine(Puzzle()); //запускать корутину головоломки или саму головоломку в отдельном методе
    }

    private void MovePlayer(bool enableMove = false)
    {
        _playerMovement.enabled = enableMove;
        _cinemachine.enabled = enableMove;
    }

    void Update()
    {
        if(Input.GetKeyDown(_exitPuzzleButton) || Input.GetKey(_exitPuzzleButton))
        {
            StopAllCoroutines();
            MovePlayer(true);
            gameObject.SetActive(false);
        }
    }

    public void GeneratePuzzle()
    {
        foreach (var slider in _reactionSliders)
        {
            slider.value = 0;
        }
        for (int i = 0; i < _targets.Length; i++)
        {
            float targetSize = Random.Range(_minTargetSize, _maxTargetSize);

            float saveZone = targetSize / 2;
            float targetPosition = Random.Range(0f + saveZone, 1f - saveZone); //проверка на сейф зоны края, чтобы не спавнилось за фоном

            _targets[i].localPosition = new Vector3((targetPosition * 700) - 350, 0f, 0f);
            _targets[i].localScale = new Vector3(targetSize, 1f, 1f);
        }
    }

    private IEnumerator Puzzle()
    {
        float timer = 0, wayCoefficient = 0, sliderSpeed = _sliderStartSpeed;
        float startAnimation = 0, endAnimation = 1;
        int i = 0;
        for (i = 0; i < _reactionSliders.Length; i++) {
            while (!Input.GetKeyDown(_stopSliderButton) && !_click) /////////////////////////// MOBILE
            {
                wayCoefficient = timer / sliderSpeed;
                if (wayCoefficient >= 1)
                {
                    (startAnimation, endAnimation) = (endAnimation, startAnimation);
                    wayCoefficient = 0;
                    timer = 0;
                }

                _reactionSliders[i].value = Mathf.Lerp(startAnimation, endAnimation, wayCoefficient);
                timer += Time.deltaTime;
                yield return null;
            }
            _click = false; /////////////////////////// MOBILE
            if ((((_targets[i].localPosition.x + 350) / 700) - (_targets[i].localScale.x / 2)) <= _reactionSliders[i].value && 
                (((_targets[i].localPosition.x + 350) / 700) + (_targets[i].localScale.x / 2)) >= _reactionSliders[i].value)
            {
                sliderSpeed *= _sliderSpeedCoefficient;
            }
            else
            {
                sliderSpeed = _sliderStartSpeed;
                i = -1;
                GeneratePuzzle();
            }
            timer = 0;
            startAnimation = 0; endAnimation = 1;
            yield return null;
        }
        _onPuzzleSolved.Invoke();
        MovePlayer(true);
        gameObject.SetActive(false);
    }

    /// <summary>
    /// MOBILE
    /// </summary>
    public void MOBILE_Click()
    {
        _click = true;
    }

    public void SetEvents(UnityEvent unityEvent)
    {
        _onPuzzleSolved = unityEvent;
    }
}
