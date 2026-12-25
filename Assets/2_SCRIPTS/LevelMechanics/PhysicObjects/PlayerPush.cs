using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerPush : MonoBehaviour
{
    [Header("Push Settings")]
    [SerializeField] private float _pushForce = 5f;
    private CharacterController _controller;
    private float _playerMass = 1f;

    [Header("Check Object")]
    [SerializeField] private float _checkRayLength = 5f; 
    [SerializeField] private bool _isObjectUnderIt = false; 
    [SerializeField] private LayerMask _layerMask;

    void Start() => _controller = GetComponent<CharacterController>();
    void Update() => CheckObject(); 

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody hitRigidbody = hit.collider.attachedRigidbody;

        if (hitRigidbody != null && !hitRigidbody.isKinematic && !_isObjectUnderIt)
        {
            Vector3 forceDirection = hit.gameObject.transform.position - transform.position;
            forceDirection.y = 0;
            forceDirection.Normalize();
            
            hitRigidbody.AddForceAtPosition(
                forceDirection * _pushForce * _playerMass,
                transform.position,
                ForceMode.Impulse
            );

        }
        if(hit.collider.CompareTag("Box"))
        {
            if(_isObjectUnderIt)
            {
                hitRigidbody.linearVelocity = Vector3.zero;
                hitRigidbody.angularVelocity = Vector3.zero; 
            }
        }
    }
    void CheckObject()
    {
        bool hitBall = Physics.Raycast(
            transform.position,
            Vector3.down,
            _checkRayLength,
            _layerMask,
            QueryTriggerInteraction.Ignore
        );

        // Дополнительная отладочная визуализация
        Debug.DrawRay(transform.position, Vector3.down * _checkRayLength, 
                     hitBall ? Color.green : Color.red);

        _isObjectUnderIt = hitBall;
    }
}