using Unity.Cinemachine;
using UnityEngine;

public class GobrolosisScene : MonoBehaviour
{
    [Header("Cameras")]
    [SerializeField] private CinemachineCamera _gobCamera;
    [SerializeField] private CinemachineCamera _mainCamera;
    [Header("UIs")]
    [SerializeField] private DialogSystem _dialogSystem;
    [SerializeField] private GameObject _gameUI;
    [SerializeField] private GameObject _cutSceneUI;
    [SerializeField] private GameObject _pauseSystem;
    [Header("Player")]
    [SerializeField] private PlayerMovement _playerMovement;
    [Header("Audio")]
    [SerializeField] private AudioClip _gobMusic;
    [SerializeField] private AudioSource _audioSource;

    public void StartScene()
    {
        _gameUI.SetActive(false);
        _cutSceneUI.SetActive(true);
        _pauseSystem.SetActive(false);

        _audioSource.resource = _gobMusic;
        _audioSource.Play();
        _playerMovement.enabled = false;
    }

    public void ShowDialog()
    {
        _dialogSystem.StartDialog(1);
    }

    public void EndScene()
    {
        _gameUI.SetActive(true);
        _cutSceneUI.SetActive(false);
        _pauseSystem.SetActive(true);

        _gobCamera.Priority = -1;
        _mainCamera.Priority = 1;

        _gobCamera.gameObject.SetActive(false);
        _playerMovement.enabled = true;
    }
}
