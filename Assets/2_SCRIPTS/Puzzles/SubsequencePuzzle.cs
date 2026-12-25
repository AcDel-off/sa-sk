using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SubsequencePuzzle : MonoBehaviour, IPuzzle
{
    [Header("Puzzle Objects")]
    [SerializeField] private List<Button> _chooseButtons = new List<Button>();
    [SerializeField] private List<Image> _chooseButtonColors = new List<Image>();
    [SerializeField] private Image _answerField;
    [Header("Puzzle Properties")]
    [SerializeField] private Color _hintColor;
    [SerializeField] private Color _rightColor, _wrongColor;
    [SerializeField] private Sprite _baseSprite, _rightSprite, _wrongSprite;
    private List<int> _wordToSolve = new List<int>();
    private List<int> _typedWord = new List<int>();
    [Header("Сontrol")]
    [SerializeField] private KeyCode _exitPuzzleButton = KeyCode.Escape;
    private UnityEvent _onPuzzleSolved;
    [Header("Player Freeze")]
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private CinemachineInputAxisController _cinemachine; 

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
        if (Input.GetKeyDown(_exitPuzzleButton) || Input.GetKey(_exitPuzzleButton))
        {
            StopAllCoroutines();
            MovePlayer(true);
            gameObject.SetActive(false);
        }
    }

    public void GeneratePuzzle()
    {
        List<int> subsequence = new List<int>();
        string finalSubsequence = "";
        int value;
        for (int i = 0; i < 6; i++)
        {
            value = Random.Range(0, 4);

            subsequence.Add(value);
            finalSubsequence += value.ToString();
        }

        _wordToSolve = subsequence;
        Debug.Log(finalSubsequence);

        //_answerField.color = Color.white;
        _answerField.sprite = _baseSprite;
        _typedWord.Clear();
    }

    public void MakeChoise(int buttonIndex)
    {
        _typedWord.Add(buttonIndex);
    }

    private IEnumerator Puzzle()
    {
        Cursor.lockState = CursorLockMode.Confined;
        bool solved = false;
        while (!solved)
        {
            foreach (var button in _chooseButtons)
            {
                button.interactable = false;
            }

            yield return new WaitForSeconds(1f);

            for (int i = 0; i < 6; i++)
            {
                Color mainColor = _chooseButtonColors[_wordToSolve[i]].color;
                _chooseButtonColors[_wordToSolve[i]].color = _hintColor;

                yield return new WaitForSeconds(0.2f);

                _chooseButtonColors[_wordToSolve[i]].color = mainColor;

                yield return new WaitForSeconds(0.5f);
            }

            foreach (var button in _chooseButtons)
            {
                button.interactable = true;
            }

            while (_typedWord.Count < 6)
            {
                yield return null;
            }

            foreach (var button in _chooseButtons)
            {
                button.interactable = false;
            }

            yield return new WaitForSeconds(0.5f);

            bool right = true;

            for (int i = 0; i < 6; i++)
            {
                if (_typedWord[i] != _wordToSolve[i])
                {
                    right = false;
                }
            }

            if (right)
            {
                //_answerField.color = _rightColor;
                _answerField.sprite = _rightSprite;

                yield return new WaitForSeconds(1f);

                Cursor.lockState = CursorLockMode.Locked;
                solved = true;
                _onPuzzleSolved.Invoke();
                MovePlayer(true);
                gameObject.SetActive(false);
            }
            else
            {
                //_answerField.color = _wrongColor;
                _answerField.sprite = _wrongSprite;

                yield return new WaitForSeconds(1f);

                GeneratePuzzle();
                yield return null;
            }
        }
    }

    public void SetEvents(UnityEvent unityEvent)
    {
        _onPuzzleSolved = unityEvent;
    }
}