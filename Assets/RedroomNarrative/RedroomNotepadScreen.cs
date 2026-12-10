using System.Text;
using UnityEngine;

[DisallowMultipleComponent]
public class RedroomNotepadScreen : MonoBehaviour
{
    [Header("Journal Notes")]
    [Tooltip("The EvidenceNotes TextMeshPro UI text on the journal's left page.")]
    [SerializeField] private TMPro.TextMeshProUGUI _notesText;
    [SerializeField] private string _emptyNotesText = "No evidence notes yet.";

    [Header("Journal Photo")]
    [SerializeField] private UnityEngine.UI.RawImage _photoImage;
    [Tooltip("Maximum photo size on the right page. The image keeps its original aspect ratio.")]
    [SerializeField] private Vector2 _photoMaxSize = new Vector2(380f, 250f);

    [Header("Finish Investigation (City Journal Only)")]
    [SerializeField] private UnityEngine.UI.Button _finishedInvestigatingButton;
    [SerializeField] private string _investigationSceneName = "TheCity";
    [SerializeField] private string _officeSceneName = "The Office at the Paper";
    [SerializeField] private string _jonFlag = "talked_to_jon";
    [SerializeField] private string _joaquinFlag = "talked_to_joaquin";
    [SerializeField] private string _photoFlag = "photo_car_taken";
    [SerializeField] private string _returnedFlag = "returned_to_office";

    private bool _returningToOffice;
    private RedroomGameState _gameState;
    private readonly StringBuilder _notesBuilder = new StringBuilder();

    private void OnEnable()
    {
        ConnectToGameState();
        Refresh();
    }

    private void Start()
    {
        // Start runs after scene Awake methods, including GameState initialization.
        ConnectToGameState();
        Refresh();

        if (_gameState == null)
        {
            Debug.LogWarning(
                "Notepad could not connect to GameState. Start your playtest from StartScreen.",
                this);
        }

        if (_notesText == null)
        {
            Debug.LogWarning("Assign EvidenceNotes to the notepad's Notes Text field.", this);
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

    private void RefreshPhoto()
    {
        if (_photoImage == null)
        {
            return;
        }

        RedroomPhotoEvidence evidence = RedroomPhotoEvidence.Instance;
        Texture2D photo = evidence == null ? null : evidence.Photo;
        _photoImage.texture = photo;
        _photoImage.gameObject.SetActive(photo != null);
        if (photo == null)
        {
            return;
        }

        float scale = Mathf.Min(_photoMaxSize.x / photo.width,
            _photoMaxSize.y / photo.height);
        RectTransform rect = _photoImage.rectTransform;
        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, photo.width * scale);
        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, photo.height * scale);
    }

    private bool CanFinishInvestigation()
    {
        RedroomPhotoEvidence evidence = RedroomPhotoEvidence.Instance;
        return !_returningToOffice && gameObject.scene.name == _investigationSceneName &&
            _gameState != null && !_gameState.HasFlag(_returnedFlag) &&
            _gameState.HasFlag(_jonFlag) && _gameState.HasFlag(_joaquinFlag) &&
            _gameState.HasFlag(_photoFlag) && evidence != null && evidence.HasPhoto;
    }

    private void RefreshFinishedButton()
    {
        if (_finishedInvestigatingButton == null)
        {
            return;
        }
        bool ready = CanFinishInvestigation();
        _finishedInvestigatingButton.gameObject.SetActive(ready);
        _finishedInvestigatingButton.interactable = ready;
    }

    public void FinishInvestigating()
    {
        if (!CanFinishInvestigation())
        {
            return;
        }
        if (string.IsNullOrWhiteSpace(_officeSceneName) ||
            !Application.CanStreamedLevelBeLoaded(_officeSceneName))
        {
            Debug.LogError("The office scene is unavailable. Check Office Scene Name and the Build Profiles Scene List.", this);
            return;
        }

        _returningToOffice = true;
        _gameState.SetFlag(_returnedFlag);
        RefreshFinishedButton();
        // Keep the journal open and gameplay paused during the transition.
        if (SceneFade.Instance != null)
        {
            SceneFade.Instance.GoToScene(_officeSceneName);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(_officeSceneName);
        }
    }

    private void Refresh()
    {
        RefreshPhoto();
        RefreshFinishedButton();
        if (_notesText == null)
        {
            return;
        }

        _notesBuilder.Clear();
        if (_gameState != null)
        {
            foreach (string note in _gameState.Notes)
            {
                if (string.IsNullOrWhiteSpace(note))
                {
                    continue;
                }

                if (_notesBuilder.Length > 0)
                {
                    _notesBuilder.Append("\n\n");
                }

                _notesBuilder.Append(note);
            }
        }

        _notesText.text = _notesBuilder.Length == 0
            ? _emptyNotesText
            : _notesBuilder.ToString();
    }
}
