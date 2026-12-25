using System;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    private enum LocalizationName { ru, en, sp }
    [SerializeField] private LocalizationName localization = LocalizationName.ru;
    public Action<int> OnLocalizationChanged;
    public int GetLocalizationIndex => (int)localization;
    public static SettingsManager Instance { get; private set; }
    private const string LANGUAGE = "Language";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (PlayerPrefs.HasKey(LANGUAGE))
        {
            ChangeLocalization(PlayerPrefs.GetInt(LANGUAGE));
        }
    }

    public void ChangeLocalization(int index)
    {
        switch (index)
        {
            case 0:
                localization = LocalizationName.ru;
                break;
            case 1:
                localization = LocalizationName.en;
                break;
            case 2:
                localization = LocalizationName.sp;
                break;
            default:
                break;
        }

        OnLocalizationChanged?.Invoke(index);
        PlayerPrefs.SetInt(LANGUAGE, index);
    }

    public void SaveSettings()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
