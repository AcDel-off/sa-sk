using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class Prologue : MonoBehaviour
{
    [Header("UIs")]
    [SerializeField] private DialogSystem _dialogSystem;
    [SerializeField] private GameObject _gameUI;
    [SerializeField] private GameObject _cutSceneUI;
    [SerializeField] private GameObject _pauseSystem;
    [Header("Objects")]
    [SerializeField] private GameObject _gameLogo;
    [Header("Cameras")]
    [SerializeField] private CinemachineCamera _cinemachineCutScene;
    [SerializeField] private CinemachineCamera _cinemachineFPS;
    [Header("Skip Settings")]
    [SerializeField] private bool skipableScene = true;
    [SerializeField] private GameObject skipButtonRoot;
    [SerializeField] private Image skipIndicator;
    [SerializeField] private KeyCode skipKey = KeyCode.Space;
    [Header("Audio")]
    [SerializeField] private AudioClip _gameMusic;
    [SerializeField] private AudioSource _audioSource;

    private void Update()
    {
        if (skipableScene)
        {
            if (Input.GetKey(skipKey))
            {
                skipButtonRoot.SetActive(true);

                skipIndicator.fillAmount = Mathf.MoveTowards(skipIndicator.fillAmount, 1, 1f * Time.deltaTime);
                if (skipIndicator.fillAmount == 1)
                {
                    skipButtonRoot.SetActive(false);
                    // —брасываем индикатор
                    skipIndicator.fillAmount = 0;

                    SkipScene();
                }
            }
            else
            {
                skipIndicator.fillAmount = Mathf.MoveTowards(skipIndicator.fillAmount, 0, 1f * Time.deltaTime);
            }
        }
    }

    public void StartDialog()
    {
        _dialogSystem.StartDialog(0);
    }

    public void ChangeCamera()
    {
        _gameLogo.SetActive(false);
        _gameUI.SetActive(true);
        _cutSceneUI.SetActive(false);
        _pauseSystem.SetActive(true);

        _audioSource.resource = _gameMusic;
        _audioSource.Play();

        _cinemachineCutScene.Priority = -2;
        _cinemachineFPS.Priority = 1;

        gameObject.SetActive(false);
    }

    public void SkipScene()
    {
        gameObject.GetComponent<Animator>().enabled = false;
        ChangeCamera();
    }
}
