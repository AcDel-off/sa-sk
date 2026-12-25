using Unity.Cinemachine;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : NetworkBehaviour
{
    #region Переменные
    [Header("Movement Settings")]
    private float moveSpeed;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float highJumpHeight = 8f;
    [SerializeField] private float gravity = -9.81f;
    private Vector3 moveDir = Vector3.zero;
    private bool _lockControl = false;

    [Header("Crouching")]
    [SerializeField] private float _crouchColliderRadius;
    [SerializeField] private float _crouchColliderHeight;
    [SerializeField] private float _crouchSpeed = 3;
    private float _startColliderRadius = 0.5f, _startColliderHeight = 2f;
    private bool _isCrouching = true;

    [Header("Fall Damage")]
    [SerializeField] private float _fallDamageHeight = 20f;
    [SerializeField] private DeathChecker _deathChecker;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isFalling = false;
    private float jumpStartHeight = 0f, jumpEndHeight = 0f;

    [Header("Keybinds")]
    //KeyCode runButton = KeyCode.Joystick1Button8;
    //KeyCode crouchButton = KeyCode.Joystick1Button1;
    //KeyCode highJumpExtraButton = KeyCode.Joystick1Button4;
    //KeyCode jumpButton = KeyCode.Joystick1Button0;
    
    private KeyCode runButton = KeyCode.LeftShift;
    private KeyCode crouchButton = KeyCode.LeftControl;
    private KeyCode highJumpExtraButton = KeyCode.Q;
    private KeyCode jumpButton = KeyCode.Space;

    [Header("Player Setup")]
    [SerializeField] private GameObject cameraPrefab;
    [SerializeField] private GameObject freeLookCamPrefab;

    [Header("Camera Settings")]
    [SerializeField] private Transform _cameraOrientation; //отслеживание поворота камеры
    [SerializeField] private Animator _cameraAnimator;

    //old из 2224, переназначить по нормальному
    [SerializeField] private GameObject _camera;
    public float idleMoveSpeed = 8f, shiftMoveSpeed = 12f, rotateSpeed = .1f;
    float turnSmoothVelocity;
    private CharacterController controller;
    Vector3 position;

    [Header("Animation")]
    [SerializeField] private Animator _animator;
    #endregion

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (!IsOwner) return;
        moveSpeed = idleMoveSpeed;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            GetComponent<BoxInteraction>().enabled = false;
            //controller.enabled = false;
            enabled = false;
        }
        else
        {
            GameObject cameraSpawned = Instantiate(cameraPrefab);
            GameObject freelookCameraSpawned = Instantiate(freeLookCamPrefab);

            //freelookCameraSpawned.GetComponent<CinemachineCamera>().OnTargetObjectWarped(cameraSpawned.transform, cameraSpawned.transform.position);
            CinemachineCamera cinemachine = freelookCameraSpawned.GetComponent<CinemachineCamera>();
            cinemachine.Follow = _cameraOrientation;

            _cameraAnimator = freelookCameraSpawned.GetComponent<Animator>();
            _camera = cameraSpawned;

            Cursor.lockState = CursorLockMode.Locked;
        }

        base.OnNetworkSpawn();
    }

    private void Update()
    {
        if (!IsOwner) return;

        GroundCheck();
        //UpdateAnimation(moveX, moveZ);
    }
    void FixedUpdate()
    {
        if (!IsOwner) return;

        PlayerInput();
        CharacterMovement();
        ApplyingGravity();
    }
    void PlayerInput()
    {
        if (_lockControl) return;

        // Получение ввода
        position.x = Input.GetAxisRaw("Horizontal");
        position.z = Input.GetAxisRaw("Vertical");

        if (position.x != 0 || position.z != 0) {
            //бег (система скорости)
            if (Input.GetKeyDown(runButton) || Input.GetKey(runButton) && !_isCrouching)
            {
                moveSpeed = shiftMoveSpeed;

                _cameraAnimator.SetBool("run", true);
                _animator.SetInteger("move", 2);
            }
            else
            {
                if (_isCrouching)
                {
                    if (Input.GetKeyDown(runButton) || Input.GetKey(runButton))
                    {
                        moveSpeed = idleMoveSpeed;
                    }
                    else
                    {
                        moveSpeed = _crouchSpeed;
                    }

                    _animator.SetInteger("move", 3);
                }
                else
                {
                    moveSpeed = idleMoveSpeed;

                    _animator.SetInteger("move", 1);
                }

                _cameraAnimator.SetBool("run", false);
            }
        }
        else
        {
            _animator.SetInteger("move", 0);
        }

        // Прыжок
        if ((Input.GetKeyDown(jumpButton) || Input.GetKey(jumpButton)) && isGrounded)
        {
            Jump();

            _animator.SetBool("jump", true);
            _animator.SetBool("grounded", false);
        }
        //высокий прыжок
        if ((Input.GetKeyDown(highJumpExtraButton) || Input.GetKey(highJumpExtraButton)) && (Input.GetKeyDown(jumpButton) || Input.GetKey(jumpButton)) && isGrounded)
        {
            HighJump();

            _animator.SetBool("jump", true);
            _animator.SetBool("grounded", false);
        }

        //приседание
        if ((Input.GetKeyDown(crouchButton) || Input.GetKey(crouchButton)))
        {
            Crouch();
        }
        else
        {
            StandUp();
        }
    }
    #region Гравитация и прыжок
    void ApplyingGravity()
    {
        // Гравитация
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    void GroundCheck()
    {
        // Проверка земли
        isGrounded = controller.isGrounded;

        if (isGrounded && isFalling)
        {
            jumpEndHeight = gameObject.transform.position.y; ////////////////
            isFalling = false;

            _animator.SetBool("jump", false);
            _animator.SetBool("grounded", true);

            if (jumpStartHeight - jumpEndHeight >= _fallDamageHeight)
            {
                /////////////////////////////смерть
                Debug.Log("Death");
                _animator.SetBool("dead", true);
                Invoke(nameof(FalseDead), 1f);
                _deathChecker.Death();
            }
        }
        else if (isGrounded && velocity.y < 0)
        {
            _animator.SetBool("grounded", true);
            velocity.y = -2f;
        }
        else if (!isGrounded && !isFalling)
        {
            jumpStartHeight = gameObject.transform.position.y; ////////////////
            isFalling = true;
            _animator.SetBool("grounded", false);
        }
    }

    public void FalseDead()
    {
        _animator.SetBool("dead", false);
    }

    void Jump()
    {
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    private void HighJump()
    {
        velocity.y = Mathf.Sqrt(highJumpHeight * -2f * gravity);
    }
    #endregion

    private void Crouch()
    {
        if (!IsOwner) return;

        _isCrouching = true;
        RequestChangeCollider(true);

        //пока что визуал, потом анимацией заменить
        //transform.localScale = new Vector3(1, .75f, 1);
    }

    private void StandUp()
    {
        if (!IsOwner) return;

        if (_isCrouching)
        {
            _isCrouching = false;
            RequestChangeCollider(false);

            //пока что визуал, потом анимацией заменить
            //transform.localScale = new Vector3(1, 1, 1);
        }
    }

    private void RequestChangeCollider(bool toCrouch)
    {
        if (IsServer)
        {
            ChangeCollider(toCrouch);
        }
        else
        {
            ChangeColliderServerRpc(toCrouch);
        }
    }

    [ServerRpc]
    private void ChangeColliderServerRpc(bool toCrouch)
    {
        ChangeCollider(toCrouch);
    }

    private void ChangeCollider(bool toCrouch)
    {
        if (toCrouch)
        {
            controller.radius = _crouchColliderRadius;
            controller.height = _crouchColliderHeight;
        }
        else
        {
            controller.radius = _startColliderRadius;
            controller.height = _startColliderHeight;
        }
    }

    void CharacterMovement()
    {
        // Относительное камере направление движения
        Vector3 viewDir = transform.position - new Vector3(_camera.transform.position.x, transform.position.y, _camera.transform.position.z);
        _cameraOrientation.forward = viewDir.normalized;

        moveDir = _cameraOrientation.right * position.x + _cameraOrientation.forward * position.z;
        moveDir.y = 0;

        if(moveDir.magnitude >= 0.01f)
        {
            //плавный поворот персонажа
            float targetAngle = Mathf.Atan2(moveDir.x, moveDir.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotateSpeed);

            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            controller.Move(moveDir.normalized * moveSpeed * Time.fixedDeltaTime); //движение персонажа
        }
    }

    public void ChangeLockControlState(bool newValue)
    {
        _lockControl = newValue;
    }

    /*private void UpdateAnimation(float moveX, float moveZ)
    {
        if (playerAnimator != null)
        {
            playerAnimator.SetFloat("Speed", new Vector2(moveX, moveZ).magnitude);
            playerAnimator.SetBool("IsGrounded", isGrounded);
            if(canUseLadders) {
                playerAnimator.SetBool("IsClimbing", isClimbingLadder);
                if(isClimbingLadder) {
                    if(Mathf.Abs(moveZ) > 0) playerAnimator.SetFloat("climbAnimSpeed", 1f);
                    else playerAnimator.SetFloat("climbAnimSpeed", 0f);
                }
            }
        }
    }

    public void PlayDead()
    {
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsDead", true);
        }
    }*/
}