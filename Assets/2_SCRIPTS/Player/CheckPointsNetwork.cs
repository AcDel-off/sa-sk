using Unity.Netcode;
using UnityEngine;

public class CheckPointsNetwork : MonoBehaviour
{
    private DeathChecker[] _deathCheckers; //список кэшированных объектов
    private CheckPoints[] _checkPoints; //список кэшированных объектов

    public void ActivateDeath()
    {
        //проверка на совпадение количества объектов с количеством игроков
        if (_deathCheckers.Length != NetworkManager.Singleton.ConnectedClientsIds.Count)
        {
            _deathCheckers = FindObjectsByType<DeathChecker>(FindObjectsSortMode.None);
        }

        foreach (var point in _deathCheckers)
        {
            point.Death();
        }
    }

    public void UpdateCheckPoints()
    {
        //проверка на совпадение количества объектов с количеством игроков
        if (_checkPoints.Length != NetworkManager.Singleton.ConnectedClientsIds.Count)
        {
            _checkPoints = FindObjectsByType<CheckPoints>(FindObjectsSortMode.None);
        }

        foreach (var point in _checkPoints)
        {
            point.UpdateCheckPoint();
        }
    }

    /*
    public void ActivateDeath()
    {
        foreach (var point in FindObjectsByType<DeathChecker>(FindObjectsSortMode.None))
        {
            point.Death();
        }
    }

    public void UpdateCheckPoints()
    {
        foreach (var point in FindObjectsByType<CheckPoints>(FindObjectsSortMode.None))
        {
            point.UpdateCheckPoint();
        }
    }
    */
}
