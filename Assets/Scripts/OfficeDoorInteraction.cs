using UnityEngine;
using UnityEngine.SceneManagement;

public class OfficeDoorInteraction : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform _player;
    [SerializeField] private InputManager _playerInput;

    [Header("Doors")]
    [SerializeField] private OfficeDoor[] _doors;

    [Header("Confirmation")]
    [SerializeField] private GameObject _confirmationPanel;
    [SerializeField] private UnityEngine.UI.Button _okButton;
    [SerializeField] private string _homeSceneName = "Home of MC";

    [Header("Exit Story Progress")]
    [Tooltip("Leave empty for unrestricted exits. Otherwise the exit requires this GameState flag.")]
    [SerializeField] private string _exitRequiredFlag;
    [Tooltip("Optional flag set when the player confirms leaving for a valid destination.")]
    [SerializeField] private string _exitCompletionFlag;

    private bool CanLeaveOffice => string.IsNullOrWhiteSpace(_exitRequiredFlag) ||
        (RedroomGameState.Instance != null && RedroomGameState.Instance.HasFlag(_exitRequiredFlag));

    private UnityEngine.InputSystem.InputAction _interactAction;
    private OfficeDoor _currentDoor;

    private bool _confirmationOpen;
    private bool _loading;
    private bool _inputWasEnabled;
    private bool _previousCursorVisible;
    private CursorLockMode _previousCursorLock;

    private void Awake()
    {
        _interactAction = new UnityEngine.InputSystem.InputAction(
            name: "OfficeInteract",
            type: UnityEngine.InputSystem.InputActionType.Button,
            binding: "<Keyboard>/e");

        if (_confirmationPanel != null)
        {
            _confirmationPanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        _interactAction.performed += OnInteract;
        _interactAction.Enable();
    }

    private void OnDisable()
    {
        _interactAction.performed -= OnInteract;
        _interactAction.Disable();

        HidePrompts();

        if (_confirmationOpen)
        {
            RestorePlayerControl();
            _confirmationOpen = false;

            if (_confirmationPanel != null)
            {
                _confirmationPanel.SetActive(false);
            }
        }
    }

    private void OnDestroy()
    {
        _interactAction.Dispose();
    }

    private void Update()
    {
        RefreshTarget();
    }

    private void RefreshTarget()
    {
        _currentDoor = null;
        HidePrompts();

        if (_confirmationOpen || _loading || _player == null ||
            _doors == null)
        {
            return;
        }

        float nearestDistance = float.PositiveInfinity;

        foreach (OfficeDoor door in _doors)
        {
            if (door == null ||
                (door.IsExitDoor && !CanLeaveOffice) ||
                !door.IsInRange(_player.position))
            {
                continue;
            }

            float distance = door.DistanceFrom(_player.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                _currentDoor = door;
            }
        }

        if (_currentDoor != null)
        {
            _currentDoor.SetPromptVisible(true);
        }
    }

    private void HidePrompts()
    {
        if (_doors == null)
        {
            return;
        }

        foreach (OfficeDoor door in _doors)
        {
            if (door != null)
            {
                door.SetPromptVisible(false);
            }
        }
    }

    private void OnInteract(
        UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (_confirmationOpen || _loading)
        {
            return;
        }

        if (_playerInput == null || !_playerInput.enabled)
        {
            return;
        }

        RefreshTarget();

        if (_currentDoor == null)
        {
            return;
        }

        if (_currentDoor.IsExitDoor)
        {
            ShowConfirmation();
        }
        else
        {
            _currentDoor.Open();
        }
    }

    private void ShowConfirmation()
    {
        if (_confirmationPanel == null || _playerInput == null)
        {
            Debug.LogError(
                "Assign the confirmation panel and player InputManager.",
                this);
            return;
        }

        _confirmationOpen = true;
        HidePrompts();

        _inputWasEnabled = _playerInput.enabled;
        _previousCursorLock = Cursor.lockState;
        _previousCursorVisible = Cursor.visible;

        _playerInput.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        _confirmationPanel.SetActive(true);

        if (_okButton != null)
        {
            _okButton.Select();
        }
    }

    public void CancelLeave()
    {
        if (!_confirmationOpen || _loading)
        {
            return;
        }

        _confirmationPanel.SetActive(false);
        RestorePlayerControl();

        _confirmationOpen = false;
        RefreshTarget();
    }

    public void ConfirmLeave()
    {
        if (!_confirmationOpen || _loading || !CanLeaveOffice)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(_exitCompletionFlag) && RedroomGameState.Instance == null)
        {
            Debug.LogError("Leaving needs GameState. Start the game from StartScreen.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(_homeSceneName))
        {
            Debug.LogError(
                $"Scene '{_homeSceneName}' is not available. " +
                "Add it to the Build Profiles Scene List.",
                this);
            return;
        }

        _loading = true;

        if (!string.IsNullOrWhiteSpace(_exitCompletionFlag))
        {
            RedroomGameState.Instance.SetFlag(_exitCompletionFlag);
        }

        // Remove the popup before the fade begins.
        _confirmationPanel.SetActive(false);

        if (SceneFade.Instance != null)
        {
            SceneFade.Instance.GoToScene(_homeSceneName);
        }
        else
        {
            SceneManager.LoadSceneAsync(_homeSceneName);
        }
    }

    private void RestorePlayerControl()
    {
        if (_playerInput != null)
        {
            _playerInput.enabled = _inputWasEnabled;
        }

        Cursor.lockState = _previousCursorLock;
        Cursor.visible = _previousCursorVisible;
    }
}