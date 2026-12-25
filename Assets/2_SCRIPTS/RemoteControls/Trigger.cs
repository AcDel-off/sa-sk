using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class Trigger : NetworkBehaviour
{
    private enum TriggerActivation { Network, Local }
    [SerializeField] private TriggerActivation activationType = TriggerActivation.Network;

    [Header("Mechanic")]
    [SerializeField] private UnityEvent _triggerEnterEvent; //список действий дл€ входа в триггер
    [SerializeField] private UnityEvent _triggerExitEvent; //список действий дл€ выхода из триггера

    public NetworkVariable<bool> _isActivatedNetwork = new();
    private bool _activated = false; //local variable

    [Header("Tags")]
    [SerializeField] private List<string> _tagsToActivate = new List<string>{ "Player", "Box" }; 

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        if (activationType == TriggerActivation.Network)
        {
            if (_tagsToActivate.Contains(other.tag) && !_isActivatedNetwork.Value)
            {
                ChangeValueRequest(true);
            }
        }
        else if (activationType == TriggerActivation.Local)
        {
            if (_tagsToActivate.Contains(other.tag) && !_isActivatedNetwork.Value)
            {
                // NetworkObject может быть на родителе (капсула Ч дочерний коллайдер)
                NetworkObject netObj = other.gameObject.GetComponent<NetworkObject>();
                if (netObj == null)
                {
                    Debug.Log($"[Trigger] NetworkObject is not on the object with colider: {other}; and other.gameObject: {other.gameObject}");
                    return;
                }
                //if (!netObj.IsPlayerObject) return;

                ulong senderId = netObj.OwnerClientId;

                // јдресный ClientRpc Ч только этому клиенту
                var clientRpcParams = new ClientRpcParams
                {
                    Send = new ClientRpcSendParams
                    {
                        TargetClientIds = new[] { senderId }
                    }
                };

                _isActivatedNetwork.Value = true;
                LocalChangeStateClientRpc(true, clientRpcParams);

                //if (IsServer)
                //{
                //    LocalChangeStateClientRpc(true);
                //}
                //else
                //{
                //    LocalChangeStateServerRpc(true);
                //}
            }
            //_triggerEnterEvent.Invoke(); //проигрывание всех действий входа
            //_activated = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsServer) return;

        if (activationType == TriggerActivation.Network)
        {
            if (_tagsToActivate.Contains(other.tag) && _isActivatedNetwork.Value)
            {
                ChangeValueRequest(false);
            }
        }
        else if (activationType == TriggerActivation.Local)
        {
            if (_tagsToActivate.Contains(other.tag) && _isActivatedNetwork.Value)
            {
                // NetworkObject может быть на родителе (капсула Ч дочерний коллайдер)
                NetworkObject netObj = other.gameObject.GetComponent<NetworkObject>();
                if (netObj == null)
                {
                    Debug.Log($"[Trigger] NetworkObject is not on the object with colider: {other}; and other.gameObject: {other.gameObject}");
                    return;
                }
                //if (!netObj.IsPlayerObject) return;

                ulong senderId = netObj.OwnerClientId;

                // јдресный ClientRpc Ч только этому клиенту
                var clientRpcParams = new ClientRpcParams
                {
                    Send = new ClientRpcSendParams
                    {
                        TargetClientIds = new[] { senderId }
                    }
                };

                _isActivatedNetwork.Value = false;
                LocalChangeStateClientRpc(false, clientRpcParams);

                //if (IsServer)
                //{
                //    LocalChangeStateClientRpc(false);
                //}
                //else
                //{
                //    LocalChangeStateServerRpc(false);
                //}
            }
            //_triggerExitEvent.Invoke(); //проигрывание всех действий выхода
            //_activated = false;
        }
    }

    private void ChangeValueRequest(bool newValue)
    {
        _isActivatedNetwork.Value = newValue;

        RequestChangeStateClientRpc(newValue);
    }

    [ClientRpc]
    private void RequestChangeStateClientRpc(bool newValue)
    {
        ChangeState(newValue);
    }

    private void ChangeState(bool newValue)
    {
        if (newValue)
        {
            _triggerEnterEvent.Invoke();
        }
        else
        {
            _triggerExitEvent.Invoke();
        }
    }

    //[ServerRpc(RequireOwnership = false)]
    //private void LocalChangeStateServerRpc(bool newValue, ServerRpcParams rpcParams = default)
    //{
    //    // ID клиента, который вызвал ServerRpc
    //    ulong senderId = rpcParams.Receive.SenderClientId;

    //    // јдресный ClientRpc Ч только этому клиенту
    //    var clientRpcParams = new ClientRpcParams
    //    {
    //        Send = new ClientRpcSendParams
    //        {
    //            TargetClientIds = new[] { senderId }
    //        }
    //    };

    //    LocalChangeStateClientRpc(newValue, clientRpcParams);
    //}

    [ClientRpc]
    private void LocalChangeStateClientRpc(bool newValue, ClientRpcParams rpcParams = default)
    {
        ChangeState(newValue);
    }
}
