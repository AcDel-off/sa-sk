using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class MovablePlatform : NetworkBehaviour
{
    [Header("Platform Parametres")]
    [SerializeField] private Vector3 _startPosition;
    [SerializeField] private Vector3 _endPosition;
    [SerializeField] private float _moveDuration;
    [SerializeField] private bool _moveFromStart = true;
    [Header("Platform Riding")]
    private CharacterController _controller;
    private Vector3 _previousPosition;
    private Vector3 _currentVelocity;
    private bool _onPlatform = false;
    private Vector3 _lastPlatformPosition;
    [Header("Box Riding")]
    private List<GameObject> _boxRiders = new();


    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsServer)
        {
            //_controller = FindFirstObjectByType<CharacterController>();
            _previousPosition = transform.position;
            StartCoroutine(MoveWithEaseInOut());
        }
    }

    public void StartMove()
    {
        if (IsServer)
        {
            ChangeMoveValue(true);
        }
        else
        {
            RequestChangeMoveValueServerRpc(true);
        }
        //_moveFromStart = true;
    }

    public void StopMove()
    {
        if (IsServer)
        {
            ChangeMoveValue(false);
        }
        else
        {
            RequestChangeMoveValueServerRpc(false);
        }
        //_moveFromStart = false;
    }

    [ServerRpc]
    private void RequestChangeMoveValueServerRpc(bool newValue)
    {
        ChangeMoveValue(newValue);
    }

    private void ChangeMoveValue(bool newValue)
    {
        _moveFromStart = newValue;
    }

    private IEnumerator MoveWithEaseInOut()
    {
        float timer = 0f;
        Vector3 startPosition = _startPosition, endPosition = _endPosition;

        while (true)
        {
            timer = 0f;
            (startPosition, endPosition) = (endPosition, startPosition);

            while (timer < _moveDuration)
            {
                while (!_moveFromStart)
                {
                    yield return null;
                }

                // Нормализуем время от 0 до 1 и применяем SmoothStep
                float t = Mathf.SmoothStep(0, 1, timer / _moveDuration);
                transform.position = Vector3.Lerp(startPosition, endPosition, t);

                // Расчет скорости после перемещения
                _currentVelocity = (transform.position - _previousPosition) / Time.deltaTime;
                _previousPosition = transform.position;

                timer += Time.deltaTime;
                yield return null;
            }

            transform.position = endPosition; // Фиксируем конечную позицию
        }
    }

    // ---------- Перенос СВОЕГО игрока (каждая машина сама) ----------
    private void LateUpdate()
    {
        if (!IsSpawned)
            return;

        // Дельта считается от фактического transform:
        // на сервере его двигает корутина, на клиентах — NetworkTransform.
        // LateUpdate гарантирует, что позиция платформы в этом кадре уже обновлена.
        Vector3 platformDelta = transform.position - _lastPlatformPosition;
        _lastPlatformPosition = transform.position;

        //if (!_onPlatform || _controller == null)
        if (_onPlatform && _controller != null)
        {
            // Двигаем ТОЛЬКО своего игрока и только на его машине.
            // Результат уедет остальным через owner-авторитетный NetworkTransform игрока.
            _controller.Move(platformDelta + Vector3.down * (0.01f * Time.deltaTime));
        }

        //if (!IsServer) return;

        //foreach(var box in _boxRiders)
        //{
        //    box.transform.position += platformDelta;
        //}
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var playerObject = other.GetComponent<NetworkObject>();
            if (playerObject == null || !playerObject.IsOwner)
            {
                Debug.Log("playerObject == null || !playerObject.IsOwner == true");
                return;
            }

            var controller = other.GetComponent<CharacterController>();
            if (controller == null)
                return;

            _controller = controller;
            _onPlatform = true;
            return;
        }

        if (!IsServer) return;

        if (other.CompareTag("Box"))// && other.transform.parent == null)
        {
            //_boxRiders.Add(other.gameObject);
            //Debug.Log($"[MovablePlatform] Add new box: {other}; _boxRiders.Count = {_boxRiders.Count}");
            other.transform.SetParent(gameObject.transform);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var playerObject = other.GetComponent<NetworkObject>();
            if (playerObject == null || !playerObject.IsOwner)
            {
                Debug.Log("playerObject == null || !playerObject.IsOwner == true");
                return;
            }

            _controller = null;
            _onPlatform = false;
            return;
        }

        if (!IsServer) return;

        if (other.CompareTag("Box"))// && other.transform.parent != null)
        {
            if (other.transform.parent.gameObject == transform.gameObject)
            {
                //_boxRiders.Remove(other.gameObject);
                //Debug.Log($"[MovablePlatform] Remove box: {other}; _boxRiders.Count = {_boxRiders.Count}");
                other.transform.SetParent(null);
            }
        }
    }
}
