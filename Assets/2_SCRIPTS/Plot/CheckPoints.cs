using UnityEngine;

public class CheckPoints : MonoBehaviour
{
    private GameObject _player;
    private CharacterController _characterController;
    private Vector3 _currentCheckPoint = new Vector3(0f, 1f, 0f);

    private void RegistratePlayer()
    {
        _player = gameObject;
        _characterController = _player.GetComponent<CharacterController>();
    }

    public void UpdateCheckPoint()
    {
        _currentCheckPoint = _player.transform.position;
    }

    public void RespawnPlayer()
    {
        if (_characterController == null) //lazy loading
        {
            RegistratePlayer();
        }

        _characterController.enabled = false;
        _player.transform.position = _currentCheckPoint;
        _characterController.enabled = true;
    }
}
