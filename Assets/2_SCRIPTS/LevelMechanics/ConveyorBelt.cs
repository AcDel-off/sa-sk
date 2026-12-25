using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ConveyorBelt : NetworkBehaviour
{
    [Header("Objects Move")]
    [SerializeField] private List<Rigidbody> objectsOnBelt;
    [SerializeField] private Vector3 velocity;
    [Header("Player Move")]
    private CharacterController _controller;
    private bool _onPlatform = false;
    [Header("Visual Animation")]
    [SerializeField] private GameObject visualStrips;

    //private void OnEnable()
    //{
    //    _controller = FindFirstObjectByType<CharacterController>();
    //}

    void Update()
    {
        if (!IsSpawned)
            return;

        if (_onPlatform && _controller != null)
        {
            // Использование скорости для логики
            _controller.Move(velocity * 1f * Time.deltaTime);
        }

        VisualDisplay();

        if (!IsServer) return;

        foreach(var obj in objectsOnBelt)
        {
            //obj.GetComponent<Rigidbody>().AddForce(velocity * 1f * Time.deltaTime, ForceMode.VelocityChange);
            obj.transform.position += velocity * 1f * Time.deltaTime;
        }
    }

    private void VisualDisplay()
    {
        //float z = (velocity.x / transform.localScale.x) + (velocity.z / transform.localScale.z);
        float z = - velocity.x + velocity.z;
        Vector3 visualVelocity = z / transform.localScale.z * Vector3.forward;
        visualStrips.transform.localPosition += visualVelocity * 1f * Time.deltaTime;

        if (visualStrips.transform.localPosition.z >= 0.1f)
        {
            visualStrips.transform.localPosition = new Vector3(visualStrips.transform.localPosition.x,
                visualStrips.transform.localPosition.y,
                -0.099f);
        }
        if (visualStrips.transform.localPosition.z <= -0.1f)
        {
            visualStrips.transform.localPosition = new Vector3(visualStrips.transform.localPosition.x,
                visualStrips.transform.localPosition.y,
                0.099f);
        }
    }

    public void ChangeDirection()
    {
        velocity = -velocity;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Enter Belt {name}");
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
        }

        if (!IsServer) return;

        if (other.CompareTag("Box"))
        {
            objectsOnBelt.Add(other.gameObject.GetComponent<Rigidbody>());
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Exit Belt {name}");
            var playerObject = other.GetComponent<NetworkObject>();
            if (playerObject == null || !playerObject.IsOwner)
            {
                Debug.Log("playerObject == null || !playerObject.IsOwner == true");
                return;
            }

            _controller = null;
            _onPlatform = false;
        }
        
        if (!IsServer) return;

        if (other.CompareTag("Box"))
        {
            objectsOnBelt.Remove(other.gameObject.GetComponent<Rigidbody>());
        }
    }
}
