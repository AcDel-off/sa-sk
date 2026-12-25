using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class FinalOutro : MonoBehaviour
{
    [SerializeField] private Image _blackScreen;
    [Header("UIs")]
    [SerializeField] private DialogSystem _dialogSystem;
    [SerializeField] private GameObject _gameUI;
    [SerializeField] private GameObject _cutSceneUI;
    [SerializeField] private GameObject _pauseSystem;
    [SerializeField] private GameObject _endUI;

    private void Awake()
    {
        _gameUI.SetActive(false);
        _cutSceneUI.SetActive(true);
        _pauseSystem.SetActive(false);
    }

    private void StartDialog()
    {
        _dialogSystem.StartDialog(2);
    }

    private void EndScene()
    {
        _gameUI.SetActive(true);
        _cutSceneUI.SetActive(false);
        _pauseSystem.SetActive(true);

        _blackScreen.color = Color.black;
        _endUI.SetActive(true);

        if (NetworkManager.Singleton.IsServer)
        {
            //UnityEngine.SceneManagement.SceneManager.LoadScene(1);
            //UnityEngine.SceneManagement.SceneManager.LoadScene(2);
            MultiplayerBootstrap.Instance.LoadLevel("Factory");
        }
    }

    public void ToSecondScene()
    {
        if (NetworkManager.Singleton.IsServer)
        {
            MultiplayerBootstrap.Instance.LoadLevel("Factory");
        }
    }

    public void LogoScreenActivate()
    {
        FindFirstObjectByType<GameScreenUI>().GetBlackLogoScreen().SetActive(true);
    }
}
