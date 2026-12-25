using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ChangeObjectPosition : NetworkBehaviour
{
    [Header("States Settings")]
    [SerializeField] private List<Vector3> posiblePositions = new();
    [SerializeField] private float changeTime = 2f;
    //private int _currentState = 0;
    public NetworkVariable<int> _currentStateNetwork = new(0);

    private void Start()
    {
        if (IsServer)
        {
            transform.position = posiblePositions[_currentStateNetwork.Value];
        }
    }

    public void ChangeState()
    {
        if (IsServer)
        {
            ChangeStateOnServer();
        }
        //else
        //{
        //    ChangeStateServerRpc();
        //}
    }

    [ServerRpc(RequireOwnership = false)]
    private void ChangeStateServerRpc()
    {
        ChangeStateOnServer();
    }

    private void ChangeStateOnServer()
    {
        if (!IsServer) return;

        _currentStateNetwork.Value++;
        if (_currentStateNetwork.Value == posiblePositions.Count)
        {
            _currentStateNetwork.Value = 0;
        }

        StopAllCoroutines();
        StartCoroutine(ClampMove());
    }

    private IEnumerator ClampMove()
    {
        float timer = 0f;
        Vector3 pastPosition = transform.position, newPosition = posiblePositions[_currentStateNetwork.Value];
        while(timer < changeTime)
        {
            //transform.position = Vector3.Lerp(pastPosition, newPosition, timer / changeTime);
            transform.position = Vector3.Lerp(pastPosition, newPosition, timer / changeTime);

            timer += Time.deltaTime;
            yield return null;
        }

        //transform.position = newPosition;
        transform.position = newPosition;
    }
}
