using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class OutroNetworkScene : NetworkBehaviour
{
    [SerializeField] private GameObject gobrolosisObject;
    public void StartCutSceneRemote()
    {
        if (IsServer)
        {
            StartCutSceneClientRpc();
        }
        else
        {
            StartCutSceneServerRpc();
        }
    }

    [ServerRpc]
    private void StartCutSceneServerRpc()
    {
        StartCutSceneClientRpc();
    }

    [ClientRpc]
    private void StartCutSceneClientRpc()
    {
        FinalOutro cutScene = FindAnyObjectByType<FinalOutro>();
        cutScene.gameObject.SetActive(true);
        cutScene.GetComponent<Animator>().enabled = true;
        cutScene.GetComponent<CinemachineCamera>().enabled = true;

        gobrolosisObject.SetActive(false);

        gameObject.SetActive(false);
    }
}
