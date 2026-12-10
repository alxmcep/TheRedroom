/* RedroomAddiDeskDialogue.cs
 * 
 * This script is attached to the desk trigger in the Redroom scene. 
 * It handles Addi's dialogue when the player reaches their desk for the first time.
 */
using UnityEngine;

[DisallowMultipleComponent]
public class RedroomAddiDeskDialogue : MonoBehaviour
{
    [Header("Addi's Dialogue")]
    [SerializeField] private RedroomDialogueController _dialogueController;
    [SerializeField] private Sprite _addiPortrait;
    [SerializeField] private string _speakerName = "Addison Mata";

    [Header("Desk Explanation (Press Space to Advance)")]
    [SerializeField, TextArea(2, 5)]
    private string[] _lines =
    {
        "This is your desk. You'll receive your assignments here.",
        "When you've gathered your evidence, use this computer to write your article, save it, and submit it to the boss.",
        "Before your first assignment, let me show you your camera, notepad, and phone."
    };

    [Header("Story Progress")]
    [SerializeField] private string _requiredFlag = "reached_desk";
    [SerializeField] private string _completionFlag = "desk_explained";

    // This public method appears in the DeskTrigger's UnityEvent dropdown.
    public void BeginDeskDialogue()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        RedroomGameState state = RedroomGameState.Instance;
        if (state == null)
        {
            Debug.LogError("Addi's desk explanation needs GameState. Start from StartScreen.", this);
            return;
        }

        if (state.HasFlag(_completionFlag) ||
            (!string.IsNullOrWhiteSpace(_requiredFlag) && !state.HasFlag(_requiredFlag)))
        {
            return;
        }

        if (_dialogueController == null || _addiPortrait == null ||
            _lines == null || _lines.Length == 0 || string.IsNullOrWhiteSpace(_completionFlag))
        {
            Debug.LogError("Assign Addi's desk dialogue controller, portrait, lines and completion flag.", this);
            return;
        }

        if (!_dialogueController.TryStartDialogue(_speakerName, _addiPortrait, _lines, _completionFlag))
        {
            Debug.LogWarning("Addi's desk explanation could not start. Check whether another conversation or screen is active.", this);
        }
    }
}
