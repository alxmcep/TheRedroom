using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private Camera cam;
    [SerializeField]
    private float distance = 3f;

    [Header("Interaction Prompt")]
    [SerializeField] private TMPro.TextMeshProUGUI _promptText;
    [Tooltip("Height above the target collider, in world units.")]
    [SerializeField] private float _promptHeight = 0.2f;

    private InputManager _playerInput;
    private UnityEngine.InputSystem.InputAction _interactAction;
    private Collider _targetCollider;
    private Interactable _target;
    private RectTransform _promptParent;
    private Canvas _promptCanvas;

    private void Awake()
    {
        PlayerLook look = GetComponent<PlayerLook>();
        cam = look == null ? null : look.cam;
        _playerInput = GetComponent<InputManager>();
        _interactAction = new UnityEngine.InputSystem.InputAction(
            name: "InteractWithEvidence",
            type: UnityEngine.InputSystem.InputActionType.Button,
            binding: "<Keyboard>/e");

        if (_promptText != null)
        {
            _promptText.raycastTarget = false;
            _promptParent = _promptText.rectTransform.parent as RectTransform;
            _promptCanvas = _promptText.GetComponentInParent<Canvas>();
            _promptText.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        _interactAction.performed += OnInteract;
        _interactAction.Enable();
    }

    private void Start()
    {
        // PlayerLook may assign its camera during Awake.
        if (cam == null)
        {
            PlayerLook look = GetComponent<PlayerLook>();
            cam = look == null ? null : look.cam;
        }
    }

    private void OnDisable()
    {
        _interactAction.performed -= OnInteract;
        _interactAction.Disable();
        HidePrompt();
        _target = null;
        _targetCollider = null;
    }

    private void OnDestroy()
    {
        _interactAction.Dispose();
    }

    private void LateUpdate()
    {
        RefreshTarget();
    }

    private void RefreshTarget()
    {
        HidePrompt();
        if (cam == null || _playerInput == null || !_playerInput.enabled)
        {
            _target = null;
            _targetCollider = null;
            return;
        }

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance);
        if (!Physics.Raycast(ray, out RaycastHit hit, distance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            _target = null;
            _targetCollider = null;
            return;
        }

        // Only look up the component when the aimed-at collider changes.
        if (_targetCollider != hit.collider)
        {
            _targetCollider = hit.collider;
            _target = hit.collider.GetComponentInParent<Interactable>();
        }

        if (_target == null || !_target.isActiveAndEnabled)
        {
            return;
        }
        RedroomDialogueInteractable dialogue = _target as RedroomDialogueInteractable;
        if (dialogue != null && !dialogue.IsAvailable)
        {
            return;
        }

        _target.SetPromptVisible(true, cam);

        if (_promptText == null || _promptParent == null)
        {
            return;
        }
        Bounds bounds = _targetCollider.bounds;
        Vector3 worldPoint = new Vector3(bounds.center.x,
            bounds.max.y + _promptHeight, bounds.center.z);
        Vector3 screenPoint = cam.WorldToScreenPoint(worldPoint);
        if (screenPoint.z <= 0f)
        {
            return;
        }

        Camera uiCamera = _promptCanvas == null ||
            _promptCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null : _promptCanvas.worldCamera;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            _promptParent, screenPoint, uiCamera, out Vector3 uiPoint))
        {
            _promptText.text = string.IsNullOrWhiteSpace(_target.promptMessage)
                ? "E" : _target.promptMessage;
            _promptText.rectTransform.position = uiPoint;
            _promptText.gameObject.SetActive(true);
        }
    }

    private void OnInteract(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (_playerInput == null || !_playerInput.enabled)
        {
            return;
        }
        RefreshTarget();
        if (_target == null || !_target.isActiveAndEnabled)
        {
            return;
        }
        RedroomDialogueInteractable dialogue = _target as RedroomDialogueInteractable;
        if (dialogue != null && !dialogue.IsAvailable)
        {
            return;
        }
        _target.BaseInteract();
        if (!_playerInput.enabled)
        {
            HidePrompt();
        }
    }

    private void HidePrompt()
    {
        if (_target != null)
        {
            _target.SetPromptVisible(false);
        }
        if (_promptText != null)
        {
            _promptText.gameObject.SetActive(false);
        }
    }
}
