using UnityEngine;

public class GameplayHUDController : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private InputManager _playerInput;

    [Header("Screens")]
    [SerializeField] private GameObject[] _screens;

    private UnityEngine.InputSystem.InputAction _closeAction;
    private int _openScreen = -1;

    private bool _inputWasEnabled;
    private bool _previousCursorVisible;
    private CursorLockMode _previousCursorLock;

    private void Awake()
    {
        _closeAction =
            new UnityEngine.InputSystem.InputAction(
                name: "CloseHUDScreen",
                type:
                    UnityEngine.InputSystem.InputActionType.Button,
                binding: "<Keyboard>/escape");

        HideAllScreens();
    }

    private void OnEnable()
    {
        _closeAction.performed += OnClosePressed;
        _closeAction.Enable();
    }

    private void OnDisable()
    {
        _closeAction.performed -= OnClosePressed;
        _closeAction.Disable();

        CloseScreen();
    }

    private void OnDestroy()
    {
        _closeAction.Dispose();
    }

    public void OpenScreen(int index)
    {
        if (_screens == null ||
            index < 0 ||
            index >= _screens.Length ||
            _screens[index] == null)
        {
            return;
        }

        // Clicking the same icon again closes its screen.
        if (_openScreen == index)
        {
            CloseScreen();
            return;
        }

        if (_openScreen == -1)
        {
            if (_playerInput == null)
            {
                Debug.LogError(
                    "Assign the player's InputManager to the HUD.",
                    this);
                return;
            }

            // Do not open over another system that already
            // disabled gameplay input, such as the exit popup.
            if (!_playerInput.enabled)
            {
                return;
            }

            _inputWasEnabled = _playerInput.enabled;
            _previousCursorLock = Cursor.lockState;
            _previousCursorVisible = Cursor.visible;

            _playerInput.enabled = false;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        HideAllScreens();

        _openScreen = index;
        _screens[index].SetActive(true);
    }

    public void CloseScreen()
    {
        if (_openScreen == -1)
        {
            return;
        }

        HideAllScreens();
        _openScreen = -1;

        if (_playerInput != null)
        {
            _playerInput.enabled = _inputWasEnabled;
        }

        Cursor.lockState = _previousCursorLock;
        Cursor.visible = _previousCursorVisible;
    }

    private void HideAllScreens()
    {
        if (_screens == null)
        {
            return;
        }

        foreach (GameObject screen in _screens)
        {
            if (screen != null)
            {
                screen.SetActive(false);
            }
        }
    }

    private void OnClosePressed(
        UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        CloseScreen();
    }
}
