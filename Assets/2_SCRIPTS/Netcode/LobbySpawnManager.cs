using UnityEngine;

public class LobbySpawnManager : MonoBehaviour
{
    public static LobbySpawnManager Instance { get; private set; }

    [SerializeField]
    private Transform[] spawnPoints;

    private int nextIndex;

    private void Awake()
    {
        Instance = this;

        // Сообщаем бутстрапу, что сцена лобби локально загружена.
        MultiplayerBootstrap.Instance?.OnLobbySceneReady();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public Transform GetNextSpawnPoint()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
            return transform;

        var point = spawnPoints[nextIndex % spawnPoints.Length];
        nextIndex = (nextIndex + 1) % spawnPoints.Length;

        return point;
    }
}