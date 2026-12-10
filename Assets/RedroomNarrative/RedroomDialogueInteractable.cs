using UnityEngine;

[DisallowMultipleComponent]
public class RedroomDialogueInteractable : Interactable
{
    [Header("Dialogue")]
    [SerializeField] private RedroomDialogueController _dialogueController;
    [SerializeField] private Sprite _portrait;
    [SerializeField] private string _speakerName;
    [SerializeField, TextArea(2, 5)] private string[] _lines;

    [Header("Story Progress")]
    [Tooltip("Leave empty if there is no prerequisite for this conversation.")]
    [SerializeField] private string _requiredFlag;
    [Tooltip("Set when the player finishes all dialogue lines.")]
    [SerializeField] private string _completionFlag;
    [Tooltip("This conversation is unavailable once this flag is true. Leave empty to allow repeats.")]
    [SerializeField] private string _unavailableFlag;

    [Header("After Dialogue Finishes")]
    [SerializeField] private UnityEngine.Events.UnityEvent _onDialogueCompleted =
        new UnityEngine.Events.UnityEvent();

    [Header("Optional Follow-Up Dialogue")]
    [Tooltip("Leave empty to keep using only the original conversation. When true, this flag selects the follow-up instead.")]
    [SerializeField] private string _followUpRequiredFlag;
    [Tooltip("Set after the follow-up ends. Also prevents that conversation from repeating.")]
    [SerializeField] private string _followUpCompletionFlag;
    [SerializeField, TextArea(2, 5)] private string[] _followUpLines;

    private bool UseFollowUp(RedroomGameState state)
    {
        return !string.IsNullOrWhiteSpace(_followUpRequiredFlag) &&
            state.HasFlag(_followUpRequiredFlag);
    }

    public bool IsAvailable
    {
        get
        {
            RedroomGameState state = RedroomGameState.Instance;
            if (!isActiveAndEnabled || state == null ||
                _dialogueController == null || _dialogueController.IsShowing)
            {
                return false;
            }
            if (UseFollowUp(state))
            {
                return !state.HasFlag(_followUpCompletionFlag);
            }
            return (string.IsNullOrWhiteSpace(_requiredFlag) || state.HasFlag(_requiredFlag)) &&
                (string.IsNullOrWhiteSpace(_unavailableFlag) || !state.HasFlag(_unavailableFlag));
        }
    }

    protected override void Interact()
    {
        if (!IsAvailable)
        {
            return;
        }

        bool followUp = UseFollowUp(RedroomGameState.Instance);
        string[] lines = followUp ? _followUpLines : _lines;
        if (_portrait == null || string.IsNullOrWhiteSpace(_speakerName) ||
            lines == null || lines.Length == 0)
        {
            Debug.LogError("Assign the character portrait, speaker name, and dialogue lines.", this);
            return;
        }

        // The assignment popup belongs only to the first conversation.
        // The follow-up completes its own flag without firing that event again.
        _dialogueController.TryStartDialogue(_speakerName, _portrait, lines,
            followUp ? _followUpCompletionFlag : _completionFlag,
            followUp ? null : (System.Action)OnDialogueCompleted);
    }

    private void OnDialogueCompleted()
    {
        if (isActiveAndEnabled)
        {
            _onDialogueCompleted.Invoke();
        }
    }
}
