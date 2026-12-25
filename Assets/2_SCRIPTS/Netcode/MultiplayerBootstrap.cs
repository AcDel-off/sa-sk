using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MultiplayerBootstrap : MonoBehaviour
{
    public static MultiplayerBootstrap Instance { get; private set; }

    [Header("Scenes")]
    public string MainMenuSceneName = "MainMenu";
    public string LobbySceneName = "Pluto";

    private const string LoadSceneMessage = "LoadScene"; ///
    //private const string ClientLoadedSceneMessage = "ClientLoadedScene"; // клиент -> серверу
    private string currentSceneName = "Pluto";

    [Header("Network")]
    public GameObject PlayerPrefab;
    public ushort GamePort = 7777;
    public int MaxPlayers = 2;

    private const string ClientLoadedLobbyMessage = "ClientLoadedLobby";

    private string pendingServerName = "Server";
    private bool messageHandlersRegistered;

    private readonly Dictionary<ulong, NetworkObject> spawnedPlayers =
        new Dictionary<ulong, NetworkObject>();

    private readonly List<ulong> pendingSpawns =
        new List<ulong>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.LogError("MultiplayerBootstrap: NetworkManager не найден.");
            enabled = false;
            return;
        }

        // NetworkManager должен переживать загрузку сцен.
        // Желательно, чтобы объект NetworkManager был корневым.
        DontDestroyOnLoad(NetworkManager.Singleton.gameObject);

        NetworkManager.Singleton.OnServerStarted += HandleServerStarted;
        NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnect;
        //NetworkManager.Singleton.OnServerStopped += HandleServerStopped;
        //NetworkManager.Singleton.OnClientStopped += HandleClientStopped;
        NetworkManager.Singleton.OnServerStopped += HandleServerStopped;
        NetworkManager.Singleton.OnClientStopped += HandleClientStopped;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnServerStarted -= HandleServerStarted;
            NetworkManager.Singleton.OnClientConnectedCallback -= HandleClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= HandleClientDisconnect;
            //NetworkManager.Singleton.OnServerStopped -= HandleServerStopped;
            //NetworkManager.Singleton.OnClientStopped -= HandleClientStopped;
            NetworkManager.Singleton.OnServerStopped -= HandleServerStopped;
            NetworkManager.Singleton.OnClientStopped -= HandleClientStopped;
        }

        UnregisterServerMessageHandlers();
    }

    public void CreateServer(string serverName)
    {
        if (NetworkManager.Singleton == null)
            return;

        if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsClient)
        {
            Debug.LogWarning("MultiplayerBootstrap: сеть уже запущена.");
            return;
        }

        pendingServerName = LanProtocol.SanitizeName(serverName);

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        if (transport == null)
        {
            Debug.LogError("MultiplayerBootstrap: на NetworkManager нет UnityTransport.");
            return;
        }

        // Для хоста важно слушать 0.0.0.0,
        // чтобы к нему можно было подключиться из локальной сети.
        transport.SetConnectionData("127.0.0.1", GamePort, "0.0.0.0");

        if (!NetworkManager.Singleton.StartHost())
        {
            Debug.LogError("MultiplayerBootstrap: StartHost завершился с ошибкой.");
        }
    }

    public void JoinServer(DiscoveredServer server)
    {
        if (NetworkManager.Singleton == null || server == null)
            return;

        if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsClient)
        {
            Debug.LogWarning("MultiplayerBootstrap: сеть уже запущена.");
            return;
        }

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        if (transport == null)
        {
            Debug.LogError("MultiplayerBootstrap: на NetworkManager нет UnityTransport.");
            return;
        }

        transport.SetConnectionData(server.Address, server.Port);

        if (!NetworkManager.Singleton.StartClient())
        {
            Debug.LogError("MultiplayerBootstrap: StartClient завершился с ошибкой.");
        }
    }

    public void JoinServerByName(string serverName)
    {
        var server = LanServerBrowser.Instance?.FindByName(serverName);

        if (server == null)
        {
            Debug.LogWarning($"MultiplayerBootstrap: сервер с именем '{serverName}' не найден.");
            return;
        }

        JoinServer(server);
    }

    public void Leave()
    {
        if (NetworkManager.Singleton == null)
            return;

        if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsClient)
        {
            NetworkManager.Singleton.Shutdown();
        }
        else
        {
            ReturnToMainMenu();
        }
    }

    // ==== LEVEL SWITCH ====
    public void LoadLevel(string sceneName)
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer)
            return;

        // 1. Удаляем старых игроков — в новой сцене заспавним заново
        foreach (var pair in spawnedPlayers)
            if (pair.Value != null && pair.Value.IsSpawned)
                pair.Value.Despawn(true);

        spawnedPlayers.Clear();
        pendingSpawns.Clear();

        // 2. Команда всем клиентам загрузить сцену
        var writer = new FastBufferWriter(256, Allocator.Temp);
        writer.WriteValueSafe(sceneName);
        NetworkManager.Singleton.CustomMessagingManager.SendNamedMessageToAll(LoadSceneMessage, writer);
        writer.Dispose();

        // 3. Хост грузит сцену сам (себе сообщения он не получает)
        currentSceneName = sceneName;
        //SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        StartCoroutine(LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        op.allowSceneActivation = false; //не переключать сцену сразу

        while (op.progress < 1f)
        {
            yield return null;
        }

        op.allowSceneActivation = true; //загружаем сцену
    }

    // Клиент получил команду грузить сцену
    private void HandleLoadSceneMessage(ulong senderClientId, FastBufferReader payload)
    {
        if (NetworkManager.Singleton.IsServer) return;

        payload.ReadValueSafe(out string sceneName);
        currentSceneName = sceneName;
        //SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        StartCoroutine(LoadRoutine(sceneName));
    }

    // Клиент отчитался о загрузке — спавним его игрока в новой сцене
    private void HandleClientLoadedScene(ulong senderClientId, FastBufferReader payload)
    {
        payload.ReadValueSafe(out byte _);

        if (NetworkManager.Singleton.IsServer)
            SpawnPlayer(senderClientId);
    }

    private void RegisterMessageHandlers()
    {
        if (messageHandlersRegistered || NetworkManager.Singleton.CustomMessagingManager == null)
            return;

        var cm = NetworkManager.Singleton.CustomMessagingManager;
        cm.RegisterNamedMessageHandler(LoadSceneMessage, HandleLoadSceneMessage);
        cm.RegisterNamedMessageHandler(ClientLoadedLobbyMessage, HandleClientLoadedScene); ///
        messageHandlersRegistered = true;
    }

    private void HandleServerStarted()
    {
        RegisterServerMessageHandlers();

        RegisterMessageHandlers(); ///

        if (NetworkManager.Singleton.IsHost)
        {
            LanServerAdvertiser.Instance?.StartAdvertising(pendingServerName, GamePort);
            EnterLobbyScene();
        }
    }

    private void HandleClientConnected(ulong clientId)
    {
        if (NetworkManager.Singleton.IsServer)
        {
            // Ограничение количества игроков.
            // Для схемы "хост + один клиент" оставляем 2.
            if (NetworkManager.Singleton.ConnectedClientsIds.Count > MaxPlayers)
            {
                NetworkManager.Singleton.DisconnectClient(clientId);
                return;
            }

            // Спавн клиента произойдёт не сразу,
            // а после того как клиент загрузит лобби
            // и пришлёт сообщение ClientLoadedLobbyMessage.
            return;
        }

        if (clientId == NetworkManager.Singleton.LocalClientId)
        {
            RegisterMessageHandlers(); ///

            EnterLobbyScene();
        }
    }

    private void HandleClientDisconnect(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer)
            return;

        pendingSpawns.Remove(clientId);

        if (spawnedPlayers.TryGetValue(clientId, out var networkObject))
        {
            if (networkObject != null && networkObject.IsSpawned)
                networkObject.Despawn(true);

            spawnedPlayers.Remove(clientId);
        }
    }

    private void HandleServerStopped(bool _)
    {
        CleanupNetworkSession();
        ReturnToMainMenu();
    }

    private void HandleClientStopped(bool _)
    {
        CleanupNetworkSession();
        ReturnToMainMenu();
    }

    private void CleanupNetworkSession()
    {
        UnregisterServerMessageHandlers();

        spawnedPlayers.Clear();
        pendingSpawns.Clear();

        LanServerAdvertiser.Instance?.StopAdvertising();
    }

    private void ReturnToMainMenu()
    {
        if (SceneManager.GetActiveScene().name != MainMenuSceneName)
        {
            SceneManager.LoadScene(MainMenuSceneName, LoadSceneMode.Single);
        }
    }

    private void EnterLobbyScene()
    {
        if (SceneManager.GetActiveScene().name == LobbySceneName)
        {
            OnLobbySceneReady();
        }
        else
        {
            SceneManager.LoadScene(LobbySceneName, LoadSceneMode.Single);
        }
    }

    // Вызывается из LobbySpawnManager.Awake после загрузки лобби.
    // На хосте и на клиенте этот момент наступает локально.
    public void OnLobbySceneReady()
    {
        if (NetworkManager.Singleton == null)
            return;

        if (NetworkManager.Singleton.IsServer)
        {
            RegisterServerMessageHandlers();

            SpawnPendingPlayers();
            SpawnPlayer(NetworkManager.ServerClientId);
        }
        else if (NetworkManager.Singleton.IsClient)
        {
            //SendClientLoadedLobbyToServer();

            var writer = new FastBufferWriter(sizeof(byte), Allocator.Temp);
            writer.WriteValueSafe((byte)1);
            NetworkManager.Singleton.CustomMessagingManager.SendNamedMessage(
                ClientLoadedLobbyMessage, NetworkManager.ServerClientId, writer); ///

            writer.Dispose();
        }
    }

    private void SpawnPendingPlayers()
    {
        if (!NetworkManager.Singleton.IsServer)
            return;

        for (var i = pendingSpawns.Count - 1; i >= 0; i--)
        {
            var clientId = pendingSpawns[i];

            if (TrySpawnPlayerInternal(clientId))
                pendingSpawns.RemoveAt(i);
        }
    }

    private void SpawnPlayer(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer)
            return;

        if (spawnedPlayers.ContainsKey(clientId))
            return;

        if (LobbySpawnManager.Instance == null)
        {
            if (!pendingSpawns.Contains(clientId))
                pendingSpawns.Add(clientId);

            return;
        }

        TrySpawnPlayerInternal(clientId);
    }

    private bool TrySpawnPlayerInternal(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer)
            return false;

        if (spawnedPlayers.ContainsKey(clientId))
            return true;

        if (PlayerPrefab == null)
        {
            Debug.LogError("MultiplayerBootstrap: PlayerPrefab не назначен.");
            return false;
        }

        if (LobbySpawnManager.Instance == null)
            return false;

        var spawnPoint = LobbySpawnManager.Instance.GetNextSpawnPoint();

        var position = spawnPoint != null ? spawnPoint.position : Vector3.zero;
        var rotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

        var playerGameObject = Instantiate(PlayerPrefab, position, rotation);
        var networkObject = playerGameObject.GetComponent<NetworkObject>();

        if (networkObject == null)
        {
            Destroy(playerGameObject);
            Debug.LogError("MultiplayerBootstrap: на PlayerPrefab нет NetworkObject.");
            return false;
        }

        //networkObject.SpawnWithOwnership(clientId, true);
        networkObject.SpawnAsPlayerObject(clientId, false);
        spawnedPlayers[clientId] = networkObject;

        return true;
    }

    private void RegisterServerMessageHandlers()
    {
        if (messageHandlersRegistered)
            return;

        if (NetworkManager.Singleton.CustomMessagingManager == null)
            return;

        NetworkManager.Singleton.CustomMessagingManager.RegisterNamedMessageHandler(
            ClientLoadedLobbyMessage,
            HandleClientLoadedLobbyMessage
        );

        messageHandlersRegistered = true;
    }

    private void UnregisterServerMessageHandlers()
    {
        if (!messageHandlersRegistered)
            return;

        if (NetworkManager.Singleton != null && NetworkManager.Singleton.CustomMessagingManager != null)
        {
            NetworkManager.Singleton.CustomMessagingManager.UnregisterNamedMessageHandler(
                ClientLoadedLobbyMessage
            );
        }

        messageHandlersRegistered = false;
    }

    private void SendClientLoadedLobbyToServer()
    {
        if (NetworkManager.Singleton.CustomMessagingManager == null)
        {
            Debug.LogWarning("MultiplayerBootstrap: CustomMessagingManager ещё не готов.");
            return;
        }

        var writer = new FastBufferWriter(sizeof(byte), Allocator.Temp);
        writer.WriteValueSafe((byte)1);

        NetworkManager.Singleton.CustomMessagingManager.SendNamedMessage(
            ClientLoadedLobbyMessage,
            NetworkManager.ServerClientId,
            writer
        );

        writer.Dispose();
    }

    private void HandleClientLoadedLobbyMessage(ulong senderClientId, FastBufferReader payload)
    {
        if (!NetworkManager.Singleton.IsServer)
            return;

        payload.ReadValueSafe(out byte _);

        SpawnPlayer(senderClientId);
    }
}