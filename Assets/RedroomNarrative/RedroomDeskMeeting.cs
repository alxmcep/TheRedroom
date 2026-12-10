using UnityEngine;

[DisallowMultipleComponent]
public class RedroomDeskMeeting : MonoBehaviour
{
    [Header("Existing Dialogue Components")]
    [SerializeField] private RedroomDialogueController _dialogueController;
    [SerializeField] private RedroomAddiDeskDialogue _deskDialogue;

    [Header("Player Meeting Area")]
    [SerializeField] private BoxCollider _deskArea;
    [SerializeField] private CharacterController _player;

    [Header("Story Flags")]
    [SerializeField] private string _playerArrivalFlag = "reached_desk";
    [SerializeField] private string _addiArrivalFlag = "addi_at_desk";
    [SerializeField] private string _explanationCompleteFlag = "desk_explained";

    private RedroomGameState _state;
    private bool _configured;
    private bool _waitingForPlayer;
    private bool _failed;

    private void OnEnable()
    {
        ConnectToState();
        RefreshWaitingState();
    }

    private void Start()
    {
        if (_dialogueController == null || _deskDialogue == null ||
            _deskArea == null || _player == null ||
            string.IsNullOrWhiteSpace(_playerArrivalFlag) ||
            string.IsNullOrWhiteSpace(_addiArrivalFlag) ||
            string.IsNullOrWhiteSpace(_explanationCompleteFlag))
        {
            _failed = true;
            Debug.LogError("Assign all four object references and all three flags on RedroomDeskMeeting.", this);
            return;
        }

        _configured = true;
        ConnectToState();
        if (_state == null)
        {
            _failed = true;
            Debug.LogError("The desk meeting needs GameState. Start from StartScreen.", this);
            return;
        }
        RefreshWaitingState();
    }

    private void OnDisable()
    {
        if (_state != null) _state.Changed -= RefreshWaitingState;
        _state = null;
        _waitingForPlayer = false;
    }

    private void Update()
    {
        // Flags update this bool by event. Only check physical presence
        // while the conversation is eligible to start.
        if (_waitingForPlayer) CheckMeeting();
    }

    // Connect the desk trigger's On Desk Reached event to this method.
    public void CheckMeeting()
    {
        if (!_configured || _failed || !isActiveAndEnabled || _state == null)
            return;

        RefreshWaitingState();
        if (!_waitingForPlayer || _dialogueController.IsShowing)
            return;

        if (!_deskArea.enabled || !_deskArea.gameObject.activeInHierarchy ||
            !_player.enabled || !_player.gameObject.activeInHierarchy)
            return;

        // The meeting box is axis-aligned in this scene. Check current
        // presence, not just whether the player visited earlier.
        if (!_deskArea.bounds.Intersects(_player.bounds))
            return;

        _deskDialogue.BeginDeskDialogue();
        if (!_dialogueController.IsShowing)
        {
            _failed = true;
            Debug.LogWarning("The desk meeting was ready but the explanation could not start. Check the desk dialogue references and player input ownership.", this);
        }
    }

    private void ConnectToState()
    {
        if (_state != null) return;
        _state = RedroomGameState.Instance;
        if (_state != null) _state.Changed += RefreshWaitingState;
    }

    private void RefreshWaitingState()
    {
        _waitingForPlayer = _configured && !_failed && _state != null &&
            _state.HasFlag(_playerArrivalFlag) &&
            _state.HasFlag(_addiArrivalFlag) &&
            !_state.HasFlag(_explanationCompleteFlag);
    }
}
