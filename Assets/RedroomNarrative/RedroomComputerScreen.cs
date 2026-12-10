using UnityEngine;

[DisallowMultipleComponent]
public class RedroomComputerScreen : MonoBehaviour
{
    [Header("Computer UI")]
    [SerializeField] private UnityEngine.UI.Button _createArticleButton;
    [SerializeField] private TMPro.TextMeshProUGUI _statusText;

    [Header("Story Flags")]
    [SerializeField] private string _requiredFlag = "returned_to_office";
    [SerializeField] private string _submittedFlag = "article_submitted";

    private RedroomGameState _gameState;

    private void OnEnable()
    {
        ConnectToGameState();
        Refresh();
    }

    private void Start()
    {
        ConnectToGameState();
        Refresh();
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

    public void CreateArticle()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }
        ConnectToGameState();
        if (_gameState == null || !_gameState.HasFlag(_requiredFlag) ||
            _gameState.HasFlag(_submittedFlag))
        {
            Refresh();
            return;
        }
        if (_createArticleButton == null || _statusText == null)
        {
            Debug.LogError("Assign the Create Article Button and Status Text on the computer screen.", this);
            return;
        }
        _gameState.SetFlag(_submittedFlag);
    }

    private void Refresh()
    {
        bool submitted = _gameState != null && _gameState.HasFlag(_submittedFlag);
        if (_createArticleButton != null)
        {
            _createArticleButton.interactable = _gameState != null &&
                _gameState.HasFlag(_requiredFlag) && !submitted;
        }
        if (_statusText != null)
        {
            _statusText.text = "Done";
            _statusText.gameObject.SetActive(submitted);
        }
    }
}
