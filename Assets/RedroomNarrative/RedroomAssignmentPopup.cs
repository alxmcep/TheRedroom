using UnityEngine;

[DisallowMultipleComponent]
public class RedroomAssignmentPopup : MonoBehaviour
{
    [Header("Existing HUD")]
    [SerializeField] private GameplayHUDController _hudController;
    [SerializeField] private GameObject _popupPanel;
    [Tooltip("The popup's zero-based position in GameplayHUDController's Screens list.")]
    [SerializeField] private int _screenIndex = 4;

    [Header("Assignment")]
    [SerializeField] private string _citySceneName = "TheCity";
    [SerializeField] private string _requiredFlag = "met_boss";
    [SerializeField] private string _acceptedFlag = "assignment_accepted";

    private bool _accepting;

    public void ShowPopup()
    {
        RedroomGameState state = RedroomGameState.Instance;
        if (_hudController == null || _popupPanel == null)
        {
            Debug.LogError("Assign the HUD Controller and Popup Panel on the assignment popup controller.", this);
            return;
        }

        if (state == null || !state.HasFlag(_requiredFlag) ||
            state.HasFlag(_acceptedFlag) || _accepting)
        {
            return;
        }

        if (!_popupPanel.activeInHierarchy)
        {
            _hudController.OpenScreen(_screenIndex);
        }
    }

    public void AcceptAssignment()
    {
        RedroomGameState state = RedroomGameState.Instance;
        if (_accepting || state == null || _popupPanel == null ||
            !_popupPanel.activeInHierarchy || !state.HasFlag(_requiredFlag) ||
            state.HasFlag(_acceptedFlag))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_citySceneName) ||
            !Application.CanStreamedLevelBeLoaded(_citySceneName))
        {
            Debug.LogError("The assignment's city scene is not available. Check its name and the Build Profiles Scene List.", this);
            return;
        }

        _accepting = true;
        state.SetFlag(_acceptedFlag);

        // Leave gameplay paused behind the popup during the transition.
        // The new scene's player and HUD handle their own initialization.
        if (SceneFade.Instance != null)
        {
            SceneFade.Instance.GoToScene(_citySceneName);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(_citySceneName);
        }
    }
}
