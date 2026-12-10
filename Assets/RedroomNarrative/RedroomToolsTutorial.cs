using UnityEngine;

[DisallowMultipleComponent]
public class RedroomToolsTutorial : MonoBehaviour
{
    [Header("Existing Scene References")]
    [SerializeField] private RedroomDialogueController _dialogueController;
    [SerializeField] private InputManager _playerInput;
    [SerializeField] private Sprite _addiPortrait;
    [SerializeField] private RectTransform _arrow;

    [Header("HUD Icon Rect Transforms")]
    [SerializeField] private RectTransform _cameraIcon;
    [SerializeField] private RectTransform _notepadIcon;
    [SerializeField] private RectTransform _phoneIcon;

    [Header("Existing HUD Screens")]
    [SerializeField] private GameObject _cameraScreen;
    [SerializeField] private GameObject _notepadScreen;
    [SerializeField] private GameObject _phoneScreen;

    [Header("Addi's Tutorial Dialogue")]
    [SerializeField] private string _speakerName = "Addison Mata";
    [SerializeField, TextArea(2, 5)] private string _cameraExplanation =
        "This is your camera. Use it to photograph evidence at an assignment. Open the camera using the highlighted icon, then close it to continue.";
    [SerializeField, TextArea(2, 5)] private string _notepadExplanation =
        "Your notepad keeps the evidence notes you collect and the photos you take. Open it using the highlighted icon, then close it to continue.";
    [SerializeField, TextArea(2, 5)] private string _phoneExplanation =
        "Your phone shows your contacts and conversations. You can find me there, along with our relationship meter. Open it using the highlighted icon, then close it to continue.";
    [SerializeField, TextArea(2, 5)] private string _bossMessage =
        "You're ready, Matteo! Cole Bowles, our boss, wants to meet you. Head to his office.";

    [Header("Story Flags")]
    [SerializeField] private string _requiredFlag = "desk_explained";
    [SerializeField] private string _completionFlag = "tools_tutorial_complete";

    [Header("Pointer Placement")]
    [Tooltip("Gap between the pointer's right edge and the highlighted icon.")]
    [SerializeField] private float _arrowGap = 12f;

    private RedroomGameState _gameState;
    private int _step;
    private bool _running;
    private bool _needsExplanation;
    private bool _waitingForScreen;
    private bool _screenWasOpened;

    private void Awake()
    {
        if (_arrow != null)
        {
            foreach (UnityEngine.UI.Graphic graphic in
                _arrow.GetComponentsInChildren<UnityEngine.UI.Graphic>(true))
            {
                graphic.raycastTarget = false;
            }
            _arrow.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        ConnectToGameState();
    }

    private void Start()
    {
        ConnectToGameState();
        if (_gameState == null)
        {
            Debug.LogWarning("Tools tutorial needs GameState. Start from StartScreen.", this);
        }
    }

    private void OnDisable()
    {
        if (_gameState != null)
        {
            _gameState.Changed -= RefreshStory;
        }
        _gameState = null;
        if (_arrow != null)
        {
            _arrow.gameObject.SetActive(false);
        }
    }

    private void ConnectToGameState()
    {
        RedroomGameState state = RedroomGameState.Instance;
        if (_gameState != state)
        {
            if (_gameState != null)
            {
                _gameState.Changed -= RefreshStory;
            }
            _gameState = state;
            if (_gameState != null)
            {
                _gameState.Changed += RefreshStory;
            }
        }
        RefreshStory();
    }

    private void RefreshStory()
    {
        if (_gameState == null)
        {
            return;
        }
        if (_gameState.HasFlag(_completionFlag))
        {
            _running = false;
            if (_arrow != null)
            {
                _arrow.gameObject.SetActive(false);
            }
            return;
        }
        if (!_running && _gameState.HasFlag(_requiredFlag))
        {
            if (_dialogueController == null || _playerInput == null ||
                _addiPortrait == null || _arrow == null ||
                _cameraIcon == null || _notepadIcon == null || _phoneIcon == null ||
                _cameraScreen == null || _notepadScreen == null || _phoneScreen == null)
            {
                Debug.LogError("Assign all scene references on RedroomToolsTutorial.", this);
                return;
            }
            _step = 0;
            _running = true;
            _needsExplanation = true;
            _waitingForScreen = false;
            _screenWasOpened = false;
        }
    }

    private void LateUpdate()
    {
        if (!_running || _gameState == null)
        {
            return;
        }

        if (_needsExplanation)
        {
            // Wait for dialogue, HUD screens, and other popups to release input.
            if (_dialogueController.IsShowing || !_playerInput.enabled)
            {
                return;
            }
            _arrow.gameObject.SetActive(false);
            if (_step == 3)
            {
                if (_dialogueController.TryStartDialogue(_speakerName, _addiPortrait,
                    new[] { _bossMessage }, _completionFlag))
                {
                    _needsExplanation = false;
                }
            }
            else
            {
                string explanation = _step == 0 ? _cameraExplanation :
                    _step == 1 ? _notepadExplanation : _phoneExplanation;
                if (_dialogueController.TryStartDialogue(_speakerName, _addiPortrait,
                    new[] { explanation }, "", BeginToolPreview))
                {
                    _needsExplanation = false;
                }
            }
            return;
        }

        if (!_waitingForScreen)
        {
            return;
        }

        GameObject screen = _step == 0 ? _cameraScreen :
            _step == 1 ? _notepadScreen : _phoneScreen;
        bool isOpen = screen.activeInHierarchy;
        _arrow.gameObject.SetActive(!isOpen && !_dialogueController.IsShowing);
        if (isOpen)
        {
            _screenWasOpened = true;
        }
        else if (_screenWasOpened)
        {
            _step++;
            _waitingForScreen = false;
            _screenWasOpened = false;
            _needsExplanation = true;
            _arrow.gameObject.SetActive(false);
            return;
        }

        RectTransform icon = _step == 0 ? _cameraIcon :
            _step == 1 ? _notepadIcon : _phoneIcon;
        Vector3 target = icon.TransformPoint(
            new Vector3(icon.rect.xMin - _arrowGap, icon.rect.center.y, 0f));
        Vector3 localTarget = _arrow.parent.InverseTransformPoint(target);
        localTarget.x -= _arrow.rect.xMax * _arrow.localScale.x;
        localTarget.y -= _arrow.rect.center.y * _arrow.localScale.y;
        _arrow.localPosition = localTarget;
    }

    private void BeginToolPreview()
    {
        if (!isActiveAndEnabled || !_running)
        {
            return;
        }
        _waitingForScreen = true;
        _screenWasOpened = false;
    }
}
