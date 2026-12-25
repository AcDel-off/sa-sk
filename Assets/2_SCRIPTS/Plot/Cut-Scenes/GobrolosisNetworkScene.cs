using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class GobrolosisNetworkScene : NetworkBehaviour
{
    [SerializeField] private GameObject gobrolosisObject;
    [SerializeField] private GameObject extraPlatform;

    public void BuildScene()
    {
        //if (!IsServer) return;

        if (IsServer)
        {
            BuildSceneClientRpc();
        }
        else
        {
            BuildSceneServerRpc();
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void BuildSceneServerRpc()
    {
        BuildSceneClientRpc();
    }

    [ClientRpc]
    private void BuildSceneClientRpc()
    {
        gobrolosisObject.SetActive(false);
        extraPlatform.SetActive(false);
        //gameObject.SetActive(false);
    }

    public void RemoteStartCutScene()
    {
        if (IsServer)
        {
            RemoteStartClientRpc();
        }
        else
        {
            RemoteStartServerRpc();
        }
    }

    [ServerRpc]
    private void RemoteStartServerRpc()
    {
        RemoteStartClientRpc();
    }

    [ClientRpc]
    private void RemoteStartClientRpc()
    {
        //Debug.Log($"[GobrolosisNetworkScene] RemoteStartCutScene started on player {OwnerClientId}");

        gobrolosisObject.SetActive(true);
        extraPlatform.SetActive(true);

        //Debug.Log($"[GobrolosisNetworkScene] gobrolosisObject and extraPlatform switched on player {OwnerClientId}");

        GobrolosisScene cutScene = FindAnyObjectByType<GobrolosisScene>();
        //Debug.Log($"[GobrolosisNetworkScene] cutScene found = {cutScene} on player {OwnerClientId}");

        cutScene.gameObject.SetActive(true);
        cutScene.GetComponent<Animator>().enabled = true;
        cutScene.GetComponent<CinemachineCamera>().enabled = true;

        //Debug.Log($"[GobrolosisNetworkScene] RemoteStartCutScene ended on player {OwnerClientId}");

        gameObject.SetActive(false);
    }
}
