using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class LanServerBrowser : MonoBehaviour
{
    public static LanServerBrowser Instance { get; private set; }

    public event Action<IReadOnlyList<DiscoveredServer>> ServersUpdated;

    [SerializeField]
    private float timeoutSeconds = 6f;

    [SerializeField]
    private float cleanupIntervalSeconds = 2f;

    private UdpClient udp;
    private CancellationTokenSource cts;
    private bool isRunning;
    private float nextCleanupTime;

    private readonly ConcurrentDictionary<string, DiscoveredServer> servers =
        new ConcurrentDictionary<string, DiscoveredServer>();

    private readonly ConcurrentQueue<Action> mainThreadQueue =
        new ConcurrentQueue<Action>();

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

    private void Update()
    {
        while (mainThreadQueue.TryDequeue(out var action))
        {
            action.Invoke();
        }

        if (Time.unscaledTime >= nextCleanupTime)
        {
            nextCleanupTime = Time.unscaledTime + cleanupIntervalSeconds;
            CleanupOldServers();
        }
    }

    public void StartBrowser()
    {
        if (isRunning)
            return;

        try
        {
            udp = new UdpClient();
            udp.EnableBroadcast = true;

            cts = new CancellationTokenSource();
            isRunning = true;

            _ = ListenAsync(cts.Token);

            Refresh();
        }
        catch (Exception e)
        {
            Debug.LogError($"[LAN] Не удалось запустить браузер серверов: {e}");
        }
    }

    public void StopBrowser()
    {
        if (!isRunning)
            return;

        isRunning = false;

        cts?.Cancel();

        udp?.Close();
        udp?.Dispose();
        udp = null;

        cts = null;
    }

    public void Refresh()
    {
        if (!isRunning || udp == null)
            return;

        try
        {
            var query = Encoding.UTF8.GetBytes(LanProtocol.QueryMessage);

            udp.SendAsync(
                query,
                query.Length,
                new IPEndPoint(IPAddress.Broadcast, LanProtocol.DiscoveryPort)
            );
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[LAN] Не удалось отправить запрос серверов: {e}");
        }
    }

    private async Task ListenAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested && isRunning)
        {
            try
            {
                var result = await udp.ReceiveAsync();
                var message = Encoding.UTF8.GetString(result.Buffer);

                if (LanProtocol.TryParseResponse(message, out var name, out var port))
                {
                    var server = new DiscoveredServer
                    {
                        Name = name,
                        Address = result.RemoteEndPoint.Address.ToString(),
                        Port = port,
                        LastSeenUtc = DateTime.UtcNow
                    };

                    mainThreadQueue.Enqueue(() =>
                    {
                        servers[server.Key] = server;
                        RaiseServersUpdated();
                    });
                }
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException)
            {
                if (!isRunning)
                    break;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[LAN] Ошибка браузера серверов: {e}");
            }
        }
    }

    private void CleanupOldServers()
    {
        var now = DateTime.UtcNow;
        var changed = false;

        foreach (var pair in servers)
        {
            if ((now - pair.Value.LastSeenUtc).TotalSeconds > timeoutSeconds)
            {
                if (servers.TryRemove(pair.Key, out _))
                    changed = true;
            }
        }

        if (changed)
            RaiseServersUpdated();
    }

    private void RaiseServersUpdated()
    {
        var list = servers.Values
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        ServersUpdated?.Invoke(list);
    }

    public DiscoveredServer FindByName(string serverName)
    {
        return servers.Values.FirstOrDefault(
            s => string.Equals(s.Name, serverName, StringComparison.OrdinalIgnoreCase)
        );
    }

    private void OnDestroy()
    {
        StopBrowser();
    }
}