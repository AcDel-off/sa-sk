using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogSystem : MonoBehaviour
{
    [Header("Dialog References")]
    [SerializeField] private GameObject _dialogWindow;
    [SerializeField] private Image _windowBackground; //для анимирования fade in/out
    [SerializeField] private TextMeshProUGUI _dialogNameText, _dialogSpeechText;
    private bool _dialogStarted = false;
    [Header("Text Control")]
    [SerializeField] private float _letterShowSpeed = 0.2f;
    [SerializeField] private float _fullDialogShowtime = 3f;
    [Header("Сontrol")]
    [SerializeField] private KeyCode _skipDialog_1 = KeyCode.Escape;
    [SerializeField] private KeyCode _skipDialog_2 = KeyCode.Space;
    [SerializeField] private KeyCode _skipDialog_3 = KeyCode.Mouse0;

    [Serializable]
    private struct Speech
    {
        public string name;
        [TextArea] public string text;
        public string name_en;
        [TextArea] public string text_en;
        public string name_sp;
        [TextArea] public string text_sp;
        public Speech(string name_ru, string text_ru,
            string name_en, string text_en,
            string name_sp, string text_sp)
        {
            this.name = name_ru;
            this.text = text_ru;

            this.name_en = name_en;
            this.text_en = text_en;

            this.name_sp = name_sp;
            this.text_sp = text_sp;
        }

        public string GetName(int index)
        {
            switch (index)
            {
                case 0: return name;
                case 1: return name_en;
                case 2: return name_sp;
                default: return name;
            }
        }

        public string GetText(int index)
        {
            switch (index)
            {
                case 0: return text;
                case 1: return text_en;
                case 2: return text_sp;
                default: return text;
            }
        }
    }
    [Header("Start Game Dialog")]
    [SerializeField] private List<Speech> _startDialog = new();
    [Header("Gobrolosis Dialog")]
    [SerializeField] private List<Speech> _gobrolosisDialog = new();
    [Header("Final Dialog")]
    [SerializeField] private List<Speech> _finalDialog = new();
    [Header("Factory DEMO Dialog")]
    [SerializeField] private List<Speech> _factoryDialog = new();

    private int localizationIndex = 0;

    private void Awake()
    {
        if (SettingsManager.Instance != null)
        {
            localizationIndex = SettingsManager.Instance.GetLocalizationIndex;
            SettingsManager.Instance.OnLocalizationChanged += ChangeLocalization;
        }
    }

    private void ChangeLocalization(int index)
    {
        localizationIndex = index;
    }

    public void StartDialog(int dialogIndex)
    {
        if (!_dialogStarted)
        {
            _dialogStarted = true;

            switch (dialogIndex)
            {
                case 0:
                    StartCoroutine(DialogAppear(_startDialog));
                    break;
                case 1:
                    StartCoroutine(DialogAppear(_gobrolosisDialog));
                    break;
                case 2:
                    StartCoroutine(DialogAppear(_finalDialog));
                    break;
                case 3:
                    StartCoroutine(DialogAppear(_factoryDialog));
                    break;
                default:
                    break;
            }
        }
    }

    private IEnumerator DialogAppear(List<Speech> dialog)
    {
        _dialogNameText.text = string.Empty;
        _dialogSpeechText.text = string.Empty;
        _dialogWindow.SetActive(true);
        float timer = 0f;
        //while(timer < 1)
        //{
        //    float alfa = Mathf.Lerp(0f, 1f, timer);
        //    _windowBackground.color = new Color(1f, 1f, 1f, alfa);
        //    timer += Time.deltaTime;
        //    yield return null;
        //}
        _windowBackground.color = new Color(1f, 1f, 1f, 1f);
        for (int i = 0; i < dialog.Count; i++)
        {
            _dialogNameText.text = dialog[i].GetName(localizationIndex);
            _dialogSpeechText.text = string.Empty;
            string dialogText = dialog[i].GetText(localizationIndex);
            timer = 0f;
            float nextLetter = timer + _letterShowSpeed;
            int letterIndex = 0;
            while (true)
            {
                if (Input.GetKeyDown(_skipDialog_1) || Input.GetKeyDown(_skipDialog_2) || Input.GetKeyDown(_skipDialog_3))
                {
                    break;
                }
                if(dialogText.Length == letterIndex)
                {
                    break;
                }
                if (timer >= _letterShowSpeed)
                {
                    _dialogSpeechText.text += dialogText[letterIndex].ToString();
                    letterIndex++;
                    timer += _letterShowSpeed;
                }
                timer += Time.deltaTime;
                yield return null;
            }
            _dialogSpeechText.text = dialogText;
            timer = 0;
            while (true) //задержка полного текста дилога на время
            {
                if (Input.GetKeyDown(_skipDialog_1) || Input.GetKeyDown(_skipDialog_2) || Input.GetKeyDown(_skipDialog_3))
                {
                    break;
                }
                if (timer >= _fullDialogShowtime)
                {
                    break;
                }
                timer += Time.deltaTime;
                yield return null;
            }
            ///доделать систему, сделать в цикле появление
            ///букв постепенное, и прерывать с полным показем 
            ///текста при нажатии на пробел или лкм,
            ///потом подождать некоторое время либо снова сразу заменить
            ///на следующую ветку диалога при нажатии на управление
            yield return null;
        }
        timer = 0f;
        //while (timer < 1)
        //{
        //    float alfa = Mathf.Lerp(1f, 0f, timer);
        //    _windowBackground.color = new Color(1f, 1f, 1f, alfa);
        //    timer += Time.deltaTime;
        //    yield return null;
        //}
        _windowBackground.color = new Color(1f, 1f, 1f, 0f);
        _dialogWindow.SetActive(false);
        _dialogStarted = false;
    }

    private void OnDestroy()
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.OnLocalizationChanged -= ChangeLocalization;
        }
    }
}
