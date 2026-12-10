using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class RedroomAddiWelcome : MonoBehaviour
{
    [Header("Office Dialogue")]
    [SerializeField] private RedroomDialogueController _dialogueController;
    [SerializeField] private Sprite _addiPortrait;
    [SerializeField] private string _speakerName = "Addison Mata";

    [Header("Welcome Lines (Press Space to Advance)")]
    [SerializeField, TextArea(2, 5)] private string[] _welcomeLines =
    {
        "Welcome to the paper! I'm Addison Mata, but you can call me Addi. I'll help you settle in today.",
        "Let's get you to your desk. Follow me, and use WASD to move around.",
        "Press Space to finish this conversation. Then meet me at your desk."
    };

    [Header("Story Progress")]
    [SerializeField] private string _completionFlag = "met_addi";

    private IEnumerator Start()
    {
        // Let the player and HUD finish their normal Start initialization.
        yield return null;

        RedroomGameState state = RedroomGameState.Instance;
        if (state == null)
        {
            Debug.LogError("Addi's welcome needs GameState. Start your playtest from StartScreen.", this);
            yield break;
        }

        // Returning from the crash scene must not repeat the introduction.
        if (state.HasFlag(_completionFlag))
        {
            yield break;
        }

        if (_dialogueController == null || _addiPortrait == null ||
            _welcomeLines == null || _welcomeLines.Length == 0 ||
            string.IsNullOrWhiteSpace(_completionFlag))
        {
            Debug.LogError("Assign Addi's dialogue controller, portrait, welcome lines and completion flag.", this);
            yield break;
        }

        bool started = _dialogueController.TryStartDialogue(
            _speakerName, _addiPortrait, _welcomeLines, _completionFlag);

        if (!started)
        {
            Debug.LogWarning("Addi's welcome did not start. Check the dialogue references and whether another screen owns player input.", this);
        }
    }
}
