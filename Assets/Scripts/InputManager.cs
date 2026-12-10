// This script is responsible for managing player input using the new Input System in Unity.
// It initializes the PlayerInput component and sets up the OnFoot action map for handling player movement and actions.

using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput; // Reference to the PlayerInput component
    private PlayerInput.OnFootActions onFoot; // Reference to the OnFoot action map

    private PlayerMotor motor; // Reference to the PlayerMotor component
    private PlayerLook look; // Reference to the PlayerLook component

    [Header("HUD Mouse Access")]
    [Tooltip("Hold either Shift key to stop mouse-look and freely click HUD buttons.")]
    [SerializeField] private bool _holdShiftForCursor;

    private UnityEngine.InputSystem.InputAction _cursorAction;
    private bool _cursorHeld;

    // Start is called before the first frame update
    void Awake()
    {
        playerInput = new PlayerInput();
        onFoot = playerInput.OnFoot;
        motor = GetComponent<PlayerMotor>();
        look = GetComponent<PlayerLook>();
        onFoot.Jump.performed += ctx => motor.Jump(); // an event
        _cursorAction = new UnityEngine.InputSystem.InputAction(
            name: "HoldShiftForCursor",
            type: UnityEngine.InputSystem.InputActionType.Button,
            binding: "<Keyboard>/shift");
        _cursorAction.wantsInitialStateCheck = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // tell the playermotor to move using the value from our movement action
        motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
    }

    void LateUpdate()
    {
        if (_holdShiftForCursor)
        {
            // This component is disabled by HUD screens/dialogue, so their
            // cursor and movement pause remain in charge while they are open.
            Cursor.lockState = _cursorHeld ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = _cursorHeld;
            if (_cursorHeld)
            {
                return;
            }
        }

        // tell the playerlook to move using the value from our look action
        look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
    }

    // This method is called when the script is enabled. It enables the OnFoot action map to start receiving input.
    private void OnEnable()
    {
        onFoot.Enable();
        _cursorAction.performed += OnCursorPressed;
        _cursorAction.canceled += OnCursorReleased;
        _cursorAction.Enable();
        _cursorHeld = _cursorAction.IsPressed();
    }

    // This method is called when the script is disabled. It disables the OnFoot action map to stop receiving input.
    private void OnDisable()
    {
        onFoot.Disable();
        _cursorAction.performed -= OnCursorPressed;
        _cursorAction.canceled -= OnCursorReleased;
        _cursorAction.Disable();
        _cursorHeld = false;
        // Do not change the cursor here: the popup that paused input owns it.
    }

    private void OnDestroy()
    {
        _cursorAction.Dispose();
    }

    private void OnCursorPressed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        _cursorHeld = true;
    }

    private void OnCursorReleased(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        _cursorHeld = false;
    }
}
