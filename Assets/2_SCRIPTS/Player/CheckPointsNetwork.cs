using UnityEngine;

public class CheckPointsNetwork : MonoBehaviour
{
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
}
