using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class InteractionController : NetworkBehaviour
{
    //[SerializeField] Camera mainCam;
    [Header("Sphere Raycast")]
    [SerializeField] float interactionDistance = 1.25f;
    [SerializeField] private float _raycastRadius = 1.25f;
    [SerializeField] private LayerMask _interactableLayer;
    //private float _hitDistance;

    //[SerializeField] GameObject interactionUI;
    //[SerializeField] TextMeshProUGUI interactionHintText;
    //[SerializeField] TextMeshProUGUI interactionText;
    private Image interactIndicator;

    [SerializeField] float targetingTime = 2f;
    [SerializeField] float FillAmount;

    /*KeyCode interactionKey = KeyCode.JoystickButton2;
    KeyCode interactionBoxKey = KeyCode.JoystickButton5;*/
    /*
    [SerializeField]*/
    KeyCode interactionKey = KeyCode.E;
    /*[SerializeField]*/
    KeyCode interactionBoxKey = KeyCode.Mouse0;
    [SerializeField] bool interacted = false;

    // Добавленные переменные для отслеживания состояния
    private GameObject lastInteractedObject = null;
    private GameObject currentTargetObject = null;
    private bool shouldShowUI = true;

    [SerializeField] private GameScreenUI _gameScreenUI;
    private bool lastHitSomething = false;
    private float indicatorValue = 0f;

    //private void Awake()
    //{
    //    if (!IsOwner) return;

    //    _gameScreenUI = FindFirstObjectByType<GameScreenUI>();
    //    interactIndicator = _gameScreenUI.GetInteractIndicator();
    //}

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner) return;

        if (_gameScreenUI == null)
        {
            _gameScreenUI = FindFirstObjectByType<GameScreenUI>();
            //interactIndicator = _gameScreenUI.GetInteractIndicator().GetComponent<Image>();
            _gameScreenUI.GetInteractIndicator(out GameObject indicator);
            interactIndicator = indicator.GetComponent<Image>();
        }
        InteractionRay();
    }

    void InteractionRay()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit[] hits = Physics.SphereCastAll(transform.position, _raycastRadius, transform.forward, interactionDistance, _interactableLayer, QueryTriggerInteraction.Ignore);

        bool hitSomething = false;

        if (hits.Length == 1)
        {
            RaycastHit hit = hits[0];
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            // Проверяем, сменился ли целевой объект
            if (currentTargetObject != hit.collider.gameObject)
            {
                currentTargetObject = hit.collider.gameObject;
                shouldShowUI = true; // Разрешаем показ UI при наведении на новый объект
            }

            if (interactable != null && shouldShowUI)
            {
                hitSomething = true;
                _gameScreenUI.RequestChangeInteractDescription(interactable.GetDescription());

                if (hit.collider.CompareTag("NeedFill"))
                {
                    _gameScreenUI.RequestChangeInteractHint(interactionKey.ToString());

                    _gameScreenUI.RequestChangeInteractIndicatorState(true);

                    if (Input.GetKey(interactionKey))
                    {
                        indicatorValue = Mathf.MoveTowards(indicatorValue, 1, targetingTime * Time.deltaTime);
                        _gameScreenUI.RequestChangeInteractIndicatorValue(indicatorValue);

                        if (_gameScreenUI.InteractionFillIsOne() && !interacted)
                        {
                            interactable.Interact();
                            interacted = true;

                            // Запоминаем объект и скрываем UI после взаимодействия
                            lastInteractedObject = hit.collider.gameObject;
                            shouldShowUI = false; // Запрещаем показ UI для этого объекта

                            // Сбрасываем индикатор
                            indicatorValue = 0f;
                            _gameScreenUI.RequestChangeInteractIndicatorValue(indicatorValue);

                            _gameScreenUI.RequestChangeInteractIndicatorState(false);
                        }
                    }
                    else
                    {
                        indicatorValue = Mathf.MoveTowards(indicatorValue, 0, targetingTime * Time.deltaTime);
                        _gameScreenUI.RequestChangeInteractIndicatorValue(indicatorValue);

                        interacted = false;
                    }
                }
                else if (hit.collider.CompareTag("Box"))
                {
                    _gameScreenUI.RequestChangeInteractHint("RMB");

                    _gameScreenUI.RequestChangeInteractIndicatorState(false);
                    if (Input.GetKeyDown(interactionBoxKey))
                    {
                        interactable.Interact();

                        // Запоминаем объект и скрываем UI после взаимодействия
                        lastInteractedObject = hit.collider.gameObject;
                        //shouldShowUI = false; // Запрещаем показ UI для этого объекта
                    }
                }
                else
                {
                    _gameScreenUI.RequestChangeInteractIndicatorState(false);

                    if (Input.GetKeyDown(interactionKey))
                    {
                        interactable.Interact();

                        // Запоминаем объект и скрываем UI после взаимодействия
                        lastInteractedObject = hit.collider.gameObject;
                        //shouldShowUI = false; // Запрещаем показ UI для этого объекта
                    }
                }
            }
            else
            {
                indicatorValue = 0f;
                _gameScreenUI.RequestChangeInteractIndicatorValue(indicatorValue);
            }
        }
        else
        {
            // Сбрасываем целевой объект, когда луч не попадает ни в что
            currentTargetObject = null;
            shouldShowUI = true; // Разрешаем показ UI при следующем наведении
        }

        if (lastHitSomething != hitSomething)
        {
            //interactionUI.SetActive(hitSomething);
            _gameScreenUI.RequestChangeInteractUI(hitSomething);
        }
        lastHitSomething = hitSomething;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + transform.forward * interactionDistance, _raycastRadius);
    }
}
