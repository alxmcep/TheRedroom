using System;
using UnityEngine;

[DisallowMultipleComponent]
public class RedroomDialogueController : MonoBehaviour
{
    [Header("Existing Dialogue UI")]
    [SerializeField] private GameObject _dialoguePanel;
    [SerializeField] private UnityEngine.UI.Image _portrait;
    [SerializeField] private TMPro.TMP_Text _characterName;
    [SerializeField] private TMPro.TMP_Text _characterDialogue;

    [Header("Existing Player and HUD")]
    [SerializeField] private InputManager _playerInput;
    [SerializeField] private GameplayHUDController _hudController;

    private UnityEngine.InputSystem.InputAction _advanceAction;
    private string[] _lines;
    private int _lineIndex;
    private string _completionFlag;
    private Action _onCompleted;
    private RedroomGameState _gameState;
    private bool _inputWasEnabled;
    private bool _previousCursorVisible;
    private CursorLockMode _previousCursorLock;

    public bool IsShowing { get; private set; }

    private void Awake()
    {
        _advanceAction = new UnityEngine.InputSystem.InputAction(
            "AdvanceRedroomDialogue",
            UnityEngine.InputSystem.InputActionType.Button,
            "<Keyboard>/space");

        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        _advanceAction.performed += OnAdvance;
    }

    private void OnDisable()
    {
        _advanceAction.performed -= OnAdvance;
        CancelDialogue();
    }

    private void OnDestroy()
    {
        _advanceAction.Dispose();
    }

    public bool TryStartDialogue(string speaker, Sprite portrait, string[] lines,
        string completionFlag = "", Action onCompleted = null)
    {
        if (!isActiveAndEnabled || IsShowing || lines == null || lines.Length == 0)
        {
            return false;
        }

        if (_dialoguePanel == null || _portrait == null ||
            _characterName == null || _characterDialogue == null ||
            _playerInput == null || _hudController == null)
        {
            Debug.LogError("Assign all six references on RedroomDialogueController.", this);
            return false;
        }

        _gameState = RedroomGameState.Instance;
        if (_gameState == null)
        {
            Debug.LogError("Dialogue needs GameState. Start the game from StartScreen.", this);
            return false;
        }

        // Close any existing HUD screen through its normal restoration logic.
        _hudController.CloseScreen();
        if (!_playerInput.enabled)
        {
            // Another system (such as the exit popup) owns gameplay input.
            return false;
        }

        _inputWasEnabled = _playerInput.enabled;
        _previousCursorVisible = Cursor.visible;
        _previousCursorLock = Cursor.lockState;
        _playerInput.enabled = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _lines = (string[])lines.Clone();
        _lineIndex = 0;
        _completionFlag = completionFlag;
        _onCompleted = onCompleted;
        _characterName.text = speaker;
        _portrait.sprite = portrait;
        _portrait.enabled = portrait != null;
        _portrait.preserveAspect = true;
        _characterDialogue.text = _lines[_lineIndex];
        IsShowing = true;
        _dialoguePanel.SetActive(true);
        _advanceAction.Enable();
        return true;
    }

    public void AdvanceDialogue()
    {
        if (!IsShowing)
        {
            return;
        }

        _lineIndex++;
        if (_lineIndex < _lines.Length)
        {
            _characterDialogue.text = _lines[_lineIndex];
            return;
        }

        string flag = _completionFlag;
        Action completed = _onCompleted;
        RedroomGameState state = _gameState;
        CancelDialogue();

        if (state != null && !string.IsNullOrWhiteSpace(flag))
        {
            state.SetFlag(flag);
        }

        completed?.Invoke();
    }

    // Cancelling never marks a conversation complete.
    public void CancelDialogue()
    {
        _advanceAction.Disable();
        if (!IsShowing)
        {
            return;
        }

        IsShowing = false;
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        if (_playerInput != null)
        {
            _playerInput.enabled = _inputWasEnabled;
        }

        Cursor.visible = _previousCursorVisible;
        Cursor.lockState = _previousCursorLock;
        _lines = null;
        _completionFlag = null;
        _onCompleted = null;
        _gameState = null;
    }

    private void OnAdvance(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        AdvanceDialogue();
    }
}
