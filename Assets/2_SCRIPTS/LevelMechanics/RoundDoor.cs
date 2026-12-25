using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class RoundDoor : NetworkBehaviour
{
    [SerializeField] private float _moveDuration = 0.5f;
    [SerializeField] private Vector4 _yQuaterRotation;

    private bool _rotate = false;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsServer)
        {
            StartCoroutine(DoorRotating());
        }
    }

    //private void Start()
    //{
    //    StartCoroutine(DoorRotating());
    //}

    public void RotateDoor()
    {
        if (IsServer)
        {
            ChangeRotateState(true);
            //_rotate = true;
        }
        else
        {
            RequestChangeRotateStateServerRpc(true);
        }
    }

    public void StopRotateDoor()
    {
        if (IsServer)
        {
            ChangeRotateState(false);
            //_rotate = false;
        }
        else
        {
            RequestChangeRotateStateServerRpc(false);
        }
    }

    [ServerRpc]
    private void RequestChangeRotateStateServerRpc(bool newValue)
    {
        ChangeRotateState(newValue);
    }

    private void ChangeRotateState(bool newValue)
    {
        _rotate = newValue;
    }

    private IEnumerator DoorRotating()
    {
        float timer = 0f;
        float start = _yQuaterRotation.x, end = _yQuaterRotation.y;

        while (true)
        {
            timer = 0f;

            while (timer < _moveDuration)
            {
                while (!_rotate)
                {
                    yield return null;
                }

                transform.rotation = Quaternion.Slerp(Quaternion.Euler(0, start, 0), Quaternion.Euler(0, end, 0), timer / _moveDuration);

                timer += Time.deltaTime;
                yield return null;
            }

            if (start == _yQuaterRotation.x)
            {
                start = _yQuaterRotation.y;
                end = _yQuaterRotation.z;
            }
            else if(start == _yQuaterRotation.y)
            {
                start = _yQuaterRotation.z;
                end = _yQuaterRotation.w;
            }
            else if(start == _yQuaterRotation.z)
            {
                start = _yQuaterRotation.w;
                end = _yQuaterRotation.x;
            }
            else if (start == _yQuaterRotation.w)
            {
                start = _yQuaterRotation.x;
                end = _yQuaterRotation.y;
            }
        }
    }
}
