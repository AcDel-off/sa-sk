using System;
using TMPro;
using UnityEngine;

public class TextLocalization : MonoBehaviour
{
    [Serializable]
    private struct Localization
    {
        public string ruText; //русский
        public string enText; //английский
        public string spText; //испанский

        public Localization(string ruText, string enText, string spText)
        {
            this.ruText = ruText;
            this.enText = enText;
            this.spText = spText;
        }

        public string GetText(int index)
        {
            switch (index)
            {
                case 0: return ruText;
                case 1: return enText;
                case 2: return spText;
                default: return string.Empty;
            }
        }
    }

    [SerializeField] private Localization localization;
    private int localizationIndex = 0;
    private TextMeshProUGUI currentText;

    void Awake()
    {
        //if (SettingsManager.Instance != null)
        //{
        //    localizationIndex = SettingsManager.Instance.GetLocalizationIndex;

        //    SettingsManager.Instance.OnLocalizationChanged += ChangeText;
        //}

        currentText = GetComponent<TextMeshProUGUI>();
        ChangeText(localizationIndex);
    }

    private void ChangeText(int index)
    {
        currentText.text = localization.GetText(index);
    }

    //private void OnDestroy()
    //{
    //    if (SettingsManager.Instance != null)
    //    {
    //        SettingsManager.Instance.OnLocalizationChanged -= ChangeText;
    //    }
    //}
}
