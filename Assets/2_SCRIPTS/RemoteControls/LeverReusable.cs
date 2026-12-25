using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class LeverReusable : NetworkBehaviour, IInteractable
{
    [Header("Mechanic")]
    [SerializeField] private bool _isActivated = false;
    [SerializeField] private float waitingTime = 2f;
    [SerializeField] private UnityEvent _leverOnEvent; //список действий для включения
    [SerializeField] private UnityEvent _leverOffEvent; //список действий для выключения
    [Header("Hints")]
    [SerializeField] private string _interactionOnText = "Активировать", _interactionOffText = "Ожидание";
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
        //if (!_isActivated)
        if (!_isActivatedNetwork.Value)
        {
            ChangeValue();
        }
    }

    private void ChangeValue()
    {
        Debug.Log($"[LeverReusable] ChangeValue start: is server = {IsServer}; _isActivated = {_isActivatedNetwork.Value}");

        if (IsServer)
        {
            ChangeValueRequest();
        }
        else
        {
            ChangeValueServerRpc();
        }

        Debug.Log($"[LeverReusable] ChangeValue end: is server = {IsServer}; _isActivated = {_isActivatedNetwork.Value}");

        //if (_isActivated)
        //{
        //    _isActivated = false;
        //    _leverOffEvent.Invoke();
        //}
        //else
        //{
        //    _isActivated = true;
        //    _leverOnEvent.Invoke();

        //    Invoke(nameof(ChangeValue), waitingTime);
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
            Invoke(nameof(ChangeValue), waitingTime);
            Debug.Log($"[LeverReusable] Invoke made: is server = {IsServer}; _isActivated = {_isActivatedNetwork.Value}");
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
