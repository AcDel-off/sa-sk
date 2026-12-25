using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class Lever : NetworkBehaviour, IInteractable
{
    [Header("Mechanic")]
    [SerializeField] private bool _isActivated = false;
    [SerializeField] private UnityEvent _leverOnEvent; //список действий для включения
    [SerializeField] private UnityEvent _leverOffEvent; //список действий для выключения
    [Header("Hints")]
    [SerializeField] private string _interactionOnText = "Включить", _interactionOffText = "Выключить";

    public NetworkVariable<bool> _isActivatedNetwork = new();

    public string GetDescription()
    {
        //if (_isActivated)
        if (_isActivatedNetwork.Value)
        {
            return _interactionOffText;
        }
        else
        {
            return _interactionOnText;
        }
    }

    public void Interact()
    {
        ChangeValue();
    }

    private void ChangeValue()
    {
        if (IsServer)
        {
            ChangeValueRequest();
        }
        else
        {
            ChangeValueServerRpc();
        }

        ////if (_isActivated)
        //if (_isActivatedNetwork.Value)
        //{
        //    //_isActivated = false;
        //    _isActivatedNetwork.Value = false;
        //    //_leverOffEvent.Invoke();
        //}
        //else
        //{
        //    //_isActivated = true;
        //    _isActivatedNetwork.Value = true;
        //    //_leverOnEvent.Invoke();
        //}
    }

    [ServerRpc(RequireOwnership = false)]
    private void ChangeValueServerRpc()
    {
        ChangeValueRequest();
    }

    private void ChangeValueRequest()
    {
        if (_isActivatedNetwork.Value)
        {
            _isActivatedNetwork.Value = false;
        }
        else
        {
            _isActivatedNetwork.Value = true;
        }

        RequestChangeStateClientRpc(!_isActivatedNetwork.Value, _isActivatedNetwork.Value);
    }

    [ClientRpc]
    private void RequestChangeStateClientRpc(bool previousValue, bool newValue)
    {
        ChangeState(previousValue, newValue);
    }

    private void ChangeState(bool previousValue, bool newValue)
    {
        if (previousValue)
        {
            _leverOffEvent.Invoke();
        }
        else
        {
            _leverOnEvent.Invoke();
        }
    }
}
