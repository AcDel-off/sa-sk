using UnityEngine;

public class Pause : MonoBehaviour
{
    [SerializeField] private GameObject _pauseWindow;
    private bool _isPaused = false;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_isPaused)
            {
                CloseWindow();
            }
            else
            {
                Cursor.lockState = CursorLockMode.Confined;
                //Time.timeScale = 0f;
                _pauseWindow.SetActive(true);
            }

            _isPaused = !_isPaused;
        }
    }

    public void CloseWindow()
    {
        Cursor.lockState = CursorLockMode.Locked;
        //Time.timeScale = 1f;
        _pauseWindow.SetActive(false);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
