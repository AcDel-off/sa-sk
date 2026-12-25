using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DeathChecker : MonoBehaviour
{
    [SerializeField] private CheckPoints _checkPoints;
    [SerializeField] private Image _blackScreen;
    [Header("Player Freeze")]
    [SerializeField] private PlayerMovement _playerMovement;

    private void Awake()
    {
        RegistrateSystem();
    }

    private void RegistrateSystem()
    {
        if (_blackScreen == null)
        {
            _blackScreen = FindFirstObjectByType<GameScreenUI>().GetBlackScreen().GetComponent<Image>();
        }

        if (_checkPoints == null)
        {
            _checkPoints = GetComponent<CheckPoints>();
        }

        if (_playerMovement == null)
        {
            _playerMovement = GetComponent<PlayerMovement>();
        }
    }

    public void Death()
    {
        //player animation
        StartCoroutine(ScreenFade());
    }

    private void SpawnPlayer()
    {
        _checkPoints.RespawnPlayer();
    }

    private IEnumerator ScreenFade()
    {
        RegistrateSystem();

        _playerMovement.enabled = false;

        float timer = 0f, alfa = 0f;
        while (timer < 1)
        {
            alfa = Mathf.Lerp(0f, 1f, timer);
            _blackScreen.color = new Color(0f, 0f, 0f, alfa);

            timer += Time.deltaTime;
            yield return null;
        }
        _blackScreen.color = new Color(0f, 0f, 0f, 1f);
        SpawnPlayer();
        yield return new WaitForSeconds(1f);
        _playerMovement.enabled = true;
        _blackScreen.color = new Color(0f, 0f, 0f, 0f);
    }
}
