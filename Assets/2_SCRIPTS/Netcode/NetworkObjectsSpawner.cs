using UnityEngine;
using Unity.Netcode;

public class NetworkObjectsSpawner : MonoBehaviour
{
    [SerializeField] private Transform pivotSpawn;
    [SerializeField] private NetworkObject prefab;
    private bool isSpawned = false;


    private void Update()
    {
        if (!isSpawned && NetworkManager.Singleton.IsServer)
        {
            NetworkObject obj = Instantiate(prefab, pivotSpawn.transform.position, pivotSpawn.transform.rotation);
            obj.Spawn();

            isSpawned = true;
            gameObject.SetActive(false);
        }
    }
}
