using Unity.Netcode;
using UnityEngine;

public class BoxInteraction : NetworkBehaviour
{
    [SerializeField] private Transform _hands;
    [SerializeField] private float _throwForce = 5f;
    [SerializeField] private KeyCode _throwKey = KeyCode.Mouse1;

    private Box _pickedBox;

    private void Update()
    {
        if (!IsOwner || _pickedBox == null) return;

        // владелец держит коробку в руках и сам рассылает её трансформ остальным
        //_pickedBox.transform.localPosition = Vector3.zero;
        //_pickedBox.transform.localRotation = Quaternion.identity;

        if (Input.GetKeyDown(_throwKey))
        {
            Vector3 direction = _hands.position - transform.position;
            direction.y = 0f;

            //_pickedBox.transform.SetParent(null);
            _pickedBox.ThrowServerRpc(direction.normalized * _throwForce);
            _pickedBox = null;
        }
    }

    // вызывает Box.Interact у локального игрока
    public void PickUp(Box box)
    {
        if (_pickedBox != null) return;
        _pickedBox = box;
        //box.transform.SetParent(_hands);
        box.PickUpServerRpc();      // привязкой теперь занимается Box на всех машинах
    }

    public Transform Hands => _hands;

    //[SerializeField] private GameObject _hands;
    ////KeyCode throwBoxKey = KeyCode.JoystickButton3;
    ///*[SerializeField]*/ KeyCode throwBoxKey = KeyCode.Mouse1;
    //[SerializeField] private float _throwForce = 5f;
    //private GameObject _pickedObject;
    //private Box _pickedBox;
    //private Rigidbody _pickedRigitbody;
    //private float _pastMass = 0f;
    //private bool _objectInHands = false;

    //private void Update()
    //{
    //    if (!IsOwner) return;

    //    if (_objectInHands)
    //    {
    //        if (Input.GetKeyDown(throwBoxKey))
    //        {
    //            Throw();
    //        }
    //    }
    //}

    //public void PickUp(GameObject pickedObject)
    //{
    //    if (!IsOwner) return;

    //    if (!_objectInHands)
    //    {
    //        _pickedObject = pickedObject;

    //        _pickedBox = _pickedObject.GetComponent<Box>();
    //        _pickedBox.enabled = false;

    //        _pickedRigitbody = _pickedObject.GetComponent<Rigidbody>();
    //        _pickedRigitbody.constraints = RigidbodyConstraints.FreezeAll;

    //        _pickedObject.transform.SetParent(_hands.transform);
    //        _pickedObject.transform.localPosition = Vector3.zero;
    //        _pickedObject.transform.rotation = _hands.transform.rotation;

    //        _objectInHands = true;
    //    }
    //}

    //public void Throw()
    //{
    //    if (!IsOwner) return;

    //    _pickedObject.transform.SetParent(null);

    //    _pickedBox.enabled = true;
    //    _pickedRigitbody.constraints = RigidbodyConstraints.None;

    //    Vector3 forceDirection = (_hands.transform.position - gameObject.transform.position);
    //    forceDirection.y = 0f;
    //    forceDirection.Normalize();
    //    _pickedRigitbody.AddForce(forceDirection * _throwForce, ForceMode.Impulse);

    //    _pickedObject = null;
    //    _objectInHands = false;
    //}
}
