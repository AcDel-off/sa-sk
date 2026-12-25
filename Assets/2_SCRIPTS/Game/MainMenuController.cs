using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public TMP_InputField ServerNameInput;
    public TMP_Dropdown ServerDropdown;

    private List<DiscoveredServer> currentServers = new List<DiscoveredServer>();

    private void Start()
    {
        if (ServerNameInput != null && string.IsNullOrWhiteSpace(ServerNameInput.text))
            ServerNameInput.text = "MyServer";

        if (LanServerBrowser.Instance != null)
        {
            LanServerBrowser.Instance.ServersUpdated += OnServersUpdated;
            LanServerBrowser.Instance.StartBrowser();
        }
    }

    private void OnDestroy()
    {
        if (LanServerBrowser.Instance != null)
            LanServerBrowser.Instance.ServersUpdated -= OnServersUpdated;
    }

    public void OnCreateServerButton()
    {
        var serverName = ServerNameInput != null
            ? ServerNameInput.text
            : "Server";

        MultiplayerBootstrap.Instance?.CreateServer(serverName);
    }

    public void OnRefreshServersButton()
    {
        LanServerBrowser.Instance?.Refresh();
    }

    public void OnJoinServerButton()
    {
        if (ServerDropdown == null || currentServers.Count == 0)
            return;

        if (ServerDropdown.value < 0 || ServerDropdown.value >= currentServers.Count)
            return;

        var server = currentServers[ServerDropdown.value];
        MultiplayerBootstrap.Instance?.JoinServer(server);
    }

    private void OnServersUpdated(IReadOnlyList<DiscoveredServer> servers)
    {
        currentServers = servers.ToList();

        if (ServerDropdown == null)
            return;

        ServerDropdown.ClearOptions();
        ServerDropdown.AddOptions(
            currentServers.Select(s => s.Name).ToList()
        );

        if (currentServers.Count > 0)
            ServerDropdown.value = 0;
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}