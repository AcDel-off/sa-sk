using Unity.Netcode;
using UnityEngine;

public class Box : NetworkBehaviour, IInteractable
{
    [SerializeField] private string _interactionText = "ѕодобрать";

    private Rigidbody _rigidbody;
    private Collider _collider;

    // + ClientId держащего игрока; ulong.MaxValue Ч коробка свободна. ¬иден всем пирам.
    private readonly NetworkVariable<ulong> _holderId = new NetworkVariable<ulong>(ulong.MaxValue);

    // + руки держащего игрока, найденные Ќј Ё“ќ… машине (у сервера и клиента свои экземпл€ры игрока)
    private Transform _holderHands;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
    }

    //public override void OnNetworkSpawn()
    //{
    //    // физику считает сервер, клиенты просто получают трансформ
    //    _rigidbody.isKinematic = !IsServer;
    //}

    public override void OnNetworkSpawn()
    {
        _rigidbody.isKinematic = !IsServer;
        _collider.enabled = true;
        _holderId.OnValueChanged += OnHolderChanged;        // + подбор/бросок
        OnHolderChanged(ulong.MaxValue, _holderId.Value);   // + актуальное состо€ние дл€ подключившихс€ позже
    }

    // + у каждого пира свой экземпл€р игрока, ищем его по OwnerClientId
    private void OnHolderChanged(ulong previousId, ulong currentId)
    {
        _holderHands = null;
        if (currentId == ulong.MaxValue) return;            // коробку отпустили

        foreach (var interaction in FindObjectsByType<BoxInteraction>(FindObjectsSortMode.None))
            if (interaction.OwnerClientId == currentId)
                _holderHands = interaction.Hands;
    }

    // + LateUpdate, а не Update: игрок и камера уже успели подвинутьс€ в этом кадре
    private void LateUpdate()
    {
        if (_holderHands == null) return;                   // свободна Ч ей управл€ет физика/сеть
                                                            // if (!IsServer) return;  // раскомментируй, если коробка подрагивает на клиентах: тогда еЄ ведЄт только авторитет
        transform.SetPositionAndRotation(_holderHands.position, _holderHands.rotation);
    }

    public string GetDescription() => _interactionText;

    public void Interact()
    {
        if (_holderId.Value != ulong.MaxValue) return;      // уже кто-то держит
        NetworkManager.LocalClient.PlayerObject.GetComponent<BoxInteraction>().PickUp(this);
    }

    [ServerRpc(RequireOwnership = false)]
    public void PickUpServerRpc(ServerRpcParams rpcParams = default)
    {
        if (_holderId.Value != ulong.MaxValue) return;

        _rigidbody.isKinematic = true;
        ChangeColliderStateClientRpc(false);
        _holderId.Value = rpcParams.Receive.SenderClientId; // вместо ChangeOwnership Ч это узнают все пиры
    }

    [ServerRpc(RequireOwnership = false)]
    public void ThrowServerRpc(Vector3 impulse)
    {
        _holderId.Value = ulong.MaxValue;                   // + коробка снова свободна
        _rigidbody.isKinematic = false;
        ChangeColliderStateClientRpc(true);
        _rigidbody.AddForce(impulse, ForceMode.Impulse);
    }

    [ClientRpc]
    private void ChangeColliderStateClientRpc(bool newValue)
    {
        _collider.enabled = newValue;
    }

    //// вызываетс€ локальным игроком
    //public void Interact()
    //{
    //    if (NetworkObject.OwnerClientId != NetworkManager.ServerClientId) return; // уже кто-то держит

    //    NetworkManager.LocalClient.PlayerObject.GetComponent<BoxInteraction>().PickUp(this);
    //}

    //[ServerRpc(RequireOwnership = false)]
    //public void PickUpServerRpc(ServerRpcParams rpcParams = default)
    //{
    //    if (NetworkObject.OwnerClientId != NetworkManager.ServerClientId) return;

    //    _rigidbody.isKinematic = true;
    //    NetworkObject.ChangeOwnership(rpcParams.Receive.SenderClientId);
    //}

    //[ServerRpc(RequireOwnership = false)]
    //public void ThrowServerRpc(Vector3 impulse)
    //{
    //    NetworkObject.RemoveOwnership();
    //    _rigidbody.isKinematic = false;
    //    _rigidbody.AddForce(impulse, ForceMode.Impulse);
    //}








    //[Header("Mechanics")]
    //private BoxInteraction _boxInteraction;
    //[Header("Hints")]
    //[SerializeField] private string _interactionText = "ѕодобрать";

    //private readonly NetworkVariable<bool> _isPicked = new NetworkVariable<bool>(
    //    false,
    //    NetworkVariableReadPermission.Everyone,
    //    NetworkVariableWritePermission.Server);

    //public string GetDescription()
    //{
    //    return _interactionText;
    //}

    //public void Interact()
    //{
    //    PickUpBox();
    //}

    //private void PickUpBox()
    //{
    //    if (_isPicked.Value) return;

    //    if (IsServer)
    //    {
    //        PickUpBoxClientRpc();
    //    }
    //    else
    //    {
    //        PickUpBoxServerRpc();
    //    }

    //    //_boxInteraction.PickUp(gameObject);
    //}

    //[ServerRpc(RequireOwnership = false)]
    //private void PickUpBoxServerRpc(ServerRpcParams rpcParams = default)
    //{
    //    _isPicked.Value = true;

    //    ulong senderId = rpcParams.Receive.SenderClientId;

    //    // јдресный ClientRpc Ч только этому клиенту
    //    var clientRpcParams = new ClientRpcParams
    //    {
    //        Send = new ClientRpcSendParams
    //        {
    //            TargetClientIds = new[] { senderId }
    //        }
    //    };

    //    NetworkManager.Singleton.ConnectedClients.TryGetValue(senderId, out var client);
    //    var playerObject = client.PlayerObject;

    //    PickUpBoxClientRpc(playerObject.NetworkObjectId, clientRpcParams);
    //}

    //[ClientRpc]
    //private void PickUpBoxClientRpc(ulong playerObjectId, ClientRpcParams rpcParams = default)
    //{
    //    NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(playerObjectId, out NetworkObject client);
    //    //NetworkManager.Singleton.ConnectedClients.TryGetValue(senderId, out var client);
    //    _boxInteraction = client.GetComponent<BoxInteraction>();
    //    _boxInteraction.PickUp(gameObject);
    //}
}
