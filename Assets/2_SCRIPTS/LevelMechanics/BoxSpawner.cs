using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class BoxSpawner : NetworkBehaviour
{
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private List<GameObject> _boxesToSpawn = new List<GameObject>();
    [SerializeField] private List<Rigidbody> _boxesRigitbody = new List<Rigidbody>();
    //private GameObject _currentBox;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        if (other.CompareTag("Box"))
        {
            RespawnBox(other.gameObject);
            ///network
            //if (!_boxesToSpawn.Contains(other.gameObject))
            //{
            //    _boxesToSpawn.Add(other.gameObject);
            //    _boxesRigitbody.Add(other.gameObject.GetComponent<Rigidbody>());
            //}
            ///network
        }
    }

    //NETWORK
    //public void SpawnBox()
    //{
    //    if (_boxesToSpawn.Count == 0) return;

    //    RespawnBox(_boxesToSpawn[0]);

    //    _boxesToSpawn.Remove(_boxesToSpawn[0]);
    //    _boxesRigitbody.Remove(_boxesRigitbody[0]);
    //}
    //NETWORK

    public void RespawnBox(GameObject box)
    {
        //добавление в список отсутствующих объектов
        if (!_boxesToSpawn.Contains(box))
        {
            _boxesToSpawn.Add(box);
            _boxesRigitbody.Add(box.GetComponent<Rigidbody>());
        }
        int index = _boxesToSpawn.IndexOf(box);

        //перемещение объектов из списка вместо создания новых
        if (_boxesToSpawn[index] != null && _boxesRigitbody[index] != null)
        {
            _boxesToSpawn[index].transform.position = _spawnPoint.position;
            _boxesRigitbody[index].linearVelocity = Vector3.zero;
        }
        else
        {
            Debug.LogError("Error Find Box and it's Rigitbody");
        }
    }
}
