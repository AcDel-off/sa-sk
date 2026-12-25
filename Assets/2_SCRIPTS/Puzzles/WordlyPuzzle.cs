using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class WordlyPuzzle : MonoBehaviour, IPuzzle
{
    [Header("Puzzle Objects")]
    [SerializeField] private List<Image> _lightImages = new List<Image>();
    [SerializeField] private List<TextMeshProUGUI> _letterTexts = new List<TextMeshProUGUI>();
    
    [Header("Puzzle Properties")]
    [SerializeField] private Color _baseColor;
    [SerializeField] private Color _inWordColor, _rightPlaceColor, _notInWordColor;
    [SerializeField] private Sprite _baseSprite, _inWordSprite, _rightPlaceSprite, _notInWordSprite;
    private List<int> _wordToSolve = new List<int>();
    private List<int> _typedWord = new List<int>();
    [Header("Сontrol")]
    [SerializeField] private KeyCode _exitPuzzleButton = KeyCode.Escape;
    private UnityEvent _onPuzzleSolved;
    [Header("Player Freeze")]
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private CinemachineInputAxisController _cinemachine;
    [Header("MOBILE")]
    private bool waitForButton = true;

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
        List<int> word = new List<int>();
        string finalWord = "";
        int letter;
        for (int i = 0; i < 5; i++)
        {
            do
            {
                letter = Random.Range(0, 10);
            } while (word.Contains(letter));

            word.Add(letter);
            finalWord += letter.ToString();
        }

        foreach(Image img in _lightImages)
        {
            //img.color = _baseColor;
            img.sprite = _baseSprite;
        }
        foreach(TextMeshProUGUI tmp in _letterTexts)
        {
            tmp.text = "_";
        }

        _wordToSolve = word;
        //Debug.Log(finalWord);
    }

    private IEnumerator Puzzle()
    {
        int tryNumber = 0;
        int guessed = 0;
        for (tryNumber = 0; tryNumber < 5; tryNumber++)
        {
            for(int letter = 0; letter < 5; letter++)
            {
                yield return ButtonPressCheck();

                int index = (tryNumber * 5) + letter;
                _letterTexts[index].text = _typedWord[letter].ToString();
            }

            for (int i = 0; i < 5; i++)
            {
                int index = (tryNumber * 5) + i;
                if (_typedWord[i] == _wordToSolve[i])
                {
                    guessed++;
                    //_lightImages[index].color = _rightPlaceColor;
                    _lightImages[index].sprite = _rightPlaceSprite;
                }
                else if (_wordToSolve.Contains(_typedWord[i]))
                {
                    //_lightImages[index].color = _inWordColor;
                    _lightImages[index].sprite = _inWordSprite;
                }
                else
                {
                    //_lightImages[index].color = _notInWordColor;
                    _lightImages[index].sprite = _notInWordSprite;
                }
            }

            if (guessed == 5)
            {
                yield return new WaitForSeconds(1f);
                _onPuzzleSolved.Invoke();
                MovePlayer(true);
                gameObject.SetActive(false);
            }
            else if (tryNumber == 4)
            {
                GeneratePuzzle();
                tryNumber = -1;
            }

            guessed = 0;
            _typedWord.Clear();
        }
    }

    private IEnumerator ButtonPressCheck()
    {
        //bool waitForButton = true;
        waitForButton = true; /////////////////// MOBILE
        while (waitForButton)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0))
            {
                _typedWord.Add(0);
                waitForButton = false;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                _typedWord.Add(1);
                waitForButton = false;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                _typedWord.Add(2);
                waitForButton = false;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                _typedWord.Add(3);
                waitForButton = false;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                _typedWord.Add(4);
                waitForButton = false;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                _typedWord.Add(5);
                waitForButton = false;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha6))
            {
                _typedWord.Add(6);
                waitForButton = false;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha7))
            {
                _typedWord.Add(7);
                waitForButton = false;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha8))
            {
                _typedWord.Add(8);
                waitForButton = false;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha9))
            {
                _typedWord.Add(9);
                waitForButton = false;
            }
            yield return null;
        }
    }

    /// <summary>
    /// MOBILE
    /// </summary>
    public void MOBILE_ButtonPressCheck(int number)
    {
        _typedWord.Add(number);
        waitForButton = false;
    }

    public void SetEvents(UnityEvent unityEvent)
    {
        _onPuzzleSolved = unityEvent;
    }
}
