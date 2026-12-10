using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(TMPro.TextMeshProUGUI))]
public class RedroomObjectiveDisplay : MonoBehaviour
{
    [Header("Objective Label")]
    [Tooltip("The existing top-left TextMeshPro UI label.")]
    [SerializeField] private TMPro.TextMeshProUGUI _objectiveText;
    [SerializeField] private string _heading = "OBJECTIVES";

    private RedroomGameState _gameState;

    private void Awake()
    {
        if (_objectiveText == null)
        {
            _objectiveText = GetComponent<TMPro.TextMeshProUGUI>();
        }
    }

    private void OnEnable()
    {
        ConnectToGameState();
        Refresh();
    }

    private void Start()
    {
        // All scene Awake methods have finished by Start, so this also
        // handles a GameState that initialized after this label's OnEnable.
        ConnectToGameState();
        Refresh();

        if (_gameState == null)
        {
            Debug.LogWarning(
                "Objective display could not connect to GameState. Start your playtest from StartScreen.",
                this);
        }
    }

    private void OnDisable()
    {
        if (_gameState != null)
        {
            _gameState.Changed -= Refresh;
        }

        _gameState = null;
    }

    private void ConnectToGameState()
    {
        RedroomGameState state = RedroomGameState.Instance;
        if (_gameState == state)
        {
            return;
        }

        if (_gameState != null)
        {
            _gameState.Changed -= Refresh;
        }

        _gameState = state;
        if (_gameState != null)
        {
            _gameState.Changed += Refresh;
        }
    }

    private void Refresh()
    {
        if (_objectiveText == null)
        {
            return;
        }

        string objective = _gameState != null
            ? _gameState.CurrentObjectiveText
            : string.Empty;

        _objectiveText.text = string.IsNullOrEmpty(objective)
            ? _heading
            : string.IsNullOrEmpty(_heading) ? objective : $"{_heading}\n{objective}";
    }
}
