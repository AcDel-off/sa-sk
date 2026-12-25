using Unity.Netcode;
using UnityEngine;

public class BaseDoor : NetworkBehaviour
{
    [SerializeField] private Animator doorAnimator;
    private string _openTrigger = "open", _closeTrigger = "close";

    public void RequestChangeDoorState(bool openValue)
    {
        if (IsServer)
        {
            ChangeDoorState(openValue);
        }
        else
        {
            ChangeDoorStateServerRpc(openValue);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void ChangeDoorStateServerRpc(bool openValue)
    {
        ChangeDoorState(openValue);
    }

    private void ChangeDoorState(bool openValue)
    {
        if (openValue)
        {
            doorAnimator.SetTrigger(_openTrigger);
        }
        else
        {
            doorAnimator.SetTrigger(_closeTrigger);
        }
    }
}
