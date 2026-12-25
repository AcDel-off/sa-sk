using UnityEngine;

public class PlayerOld : MonoBehaviour
{
    public float idleMoveSpeed = 8f, shiftMoveSpeed = 12f, rotateSpeed = .1f, cameraSpeed = 1f;
    private float moveSpeed = 8f;
    float turnSmoothVelocity;
    public CharacterController cc;
    Vector3 position;

    [SerializeField] private GameObject _camera;

    //[SerializeField] private Animator _animator;

    void Update()
    {
        position.x = Input.GetAxisRaw("Horizontal");
        position.z = Input.GetAxisRaw("Vertical");

        if (Input.GetKey(KeyCode.LeftShift))
        {
            moveSpeed = shiftMoveSpeed;
            //_animator.SetBool("run", true);
        }
        else
        {
            moveSpeed = idleMoveSpeed;
            //_animator.SetBool("run", false);
            //_animator.SetBool("walk", true);
        }

        Vector3 direction = new Vector3(position.x, 0f, position.z).normalized;

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(position.x, position.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotateSpeed);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            cc.Move(position * moveSpeed * Time.deltaTime);

            _camera.transform.position = Vector3.Lerp(_camera.transform.position, transform.position, cameraSpeed);
        }
        else
        {
            //_animator.SetBool("walk", false);
            //_animator.SetBool("run", false);
        }
    }
}
