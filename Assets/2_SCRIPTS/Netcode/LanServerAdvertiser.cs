using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class LanServerAdvertiser : MonoBehaviour
{
    public static LanServerAdvertiser Instance { get; private set; }

    private UdpClient udp;
    private CancellationTokenSource cts;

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

    public void StartAdvertising(string serverName, ushort gamePort)
    {
        StopAdvertising();

        try
        {
            udp = new UdpClient(LanProtocol.DiscoveryPort);
            udp.EnableBroadcast = true;

            cts = new CancellationTokenSource();

            var response = Encoding.UTF8.GetBytes(
                LanProtocol.BuildResponse(serverName, gamePort)
            );

            _ = ListenAsync(cts.Token, response);

            Debug.Log(
                $"[LAN] Адвертайзер запущен: '{LanProtocol.SanitizeName(serverName)}', " +
                $"игровой порт {gamePort}."
            );
        }
        catch (Exception e)
        {
            Debug.LogError($"[LAN] Не удалось запустить адвертайзер: {e}");
        }
    }

    public void StopAdvertising()
    {
        cts?.Cancel();

        udp?.Close();
        udp?.Dispose();
        udp = null;

        cts = null;
    }

    private async Task ListenAsync(CancellationToken token, byte[] response)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                var result = await udp.ReceiveAsync();
                var request = Encoding.UTF8.GetString(result.Buffer);

                if (request == LanProtocol.QueryMessage)
                {
                    await udp.SendAsync(response, response.Length, result.RemoteEndPoint);
                }
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException)
            {
                if (!token.IsCancellationRequested)
                    break;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[LAN] Ошибка адвертайзера: {e}");
            }
        }
    }

    private void OnDestroy()
    {
        StopAdvertising();
    }
}