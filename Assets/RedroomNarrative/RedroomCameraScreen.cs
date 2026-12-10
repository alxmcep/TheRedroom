using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class RedroomCameraScreen : MonoBehaviour
{
    [Header("Existing Scene References")]
    [SerializeField] private Camera _playerCamera;
    [SerializeField] private Canvas _hudCanvas;
    [SerializeField] private TMPro.TextMeshProUGUI _statusText;

    [Header("Crash Photo Targets")]
    [Tooltip("Only these scene objects, or colliders on their children, count as crash evidence.")]
    [SerializeField] private Transform[] _crashTargets;
    [SerializeField] private float _photoRange = 30f;
    [SerializeField] private string _requiredFlag = "assignment_accepted";

    private UnityEngine.InputSystem.InputAction _takePhotoAction;
    private Coroutine _captureRoutine;
    private bool _capturing;
    private bool _hudHidden;
    private bool _previousHudEnabled;

    private void Awake()
    {
        _takePhotoAction = new UnityEngine.InputSystem.InputAction(
            name: "TakeEvidencePhoto",
            type: UnityEngine.InputSystem.InputActionType.Button,
            binding: "<Keyboard>/enter");
        UnityEngine.InputSystem.InputActionSetupExtensions.AddBinding(
            _takePhotoAction, "<Keyboard>/numpadEnter");
    }

    private void OnEnable()
    {
        _takePhotoAction.performed += OnTakePhoto;
        _takePhotoAction.Enable();
        SetStatus("CAMERA — Press Enter to take a photo");
        // Enter is the shutter, not a Submit click on a previously selected UI button.
        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private void OnDisable()
    {
        _takePhotoAction.performed -= OnTakePhoto;
        _takePhotoAction.Disable();
        if (_captureRoutine != null)
        {
            StopCoroutine(_captureRoutine);
            _captureRoutine = null;
        }
        RestoreHud();
        _capturing = false;
    }

    private void OnDestroy()
    {
        _takePhotoAction.Dispose();
    }

    private void OnTakePhoto(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (_capturing)
        {
            return;
        }
        if (_playerCamera == null || _hudCanvas == null)
        {
            SetStatus("Camera is not connected yet.");
            Debug.LogError("Assign Player Camera and HUD Canvas on RedroomCameraScreen.", this);
            return;
        }

        RedroomGameState state = RedroomGameState.Instance;
        RedroomPhotoEvidence evidence = RedroomPhotoEvidence.Instance;
        if (state == null || evidence == null)
        {
            SetStatus("Start the game from StartScreen to collect evidence.");
            return;
        }
        if (!state.HasFlag(_requiredFlag))
        {
            SetStatus("Accept an assignment before collecting photo evidence.");
            return;
        }
        if (!IsAimingAtCrash())
        {
            SetStatus("Not evidence — photo not saved.");
            return;
        }
        if (evidence.HasPhoto)
        {
            SetStatus("The crash photo is already in your notepad.");
            return;
        }

        _capturing = true;
        _captureRoutine = StartCoroutine(CaptureCrashPhoto(evidence));
    }

    private bool IsAimingAtCrash()
    {
        Ray ray = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, _photoRange,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return false;
        }
        if (_crashTargets == null)
        {
            return false;
        }
        foreach (Transform target in _crashTargets)
        {
            if (target != null && target.gameObject.activeInHierarchy &&
                hit.collider.transform.IsChildOf(target))
            {
                return true;
            }
        }
        return false;
    }

    private IEnumerator CaptureCrashPhoto(RedroomPhotoEvidence evidence)
    {
        _previousHudEnabled = _hudCanvas.enabled;
        _hudHidden = true;
        _hudCanvas.enabled = false;
        try
        {
            // Capture a rendered frame after hiding the HUD, including the viewfinder.
            yield return new WaitForEndOfFrame();
            Texture2D photo = ScreenCapture.CaptureScreenshotAsTexture();
            if (photo == null)
            {
                SetStatus("Photo capture failed. Please try again.");
            }
            else if (evidence != null && evidence.TryStorePhoto(photo))
            {
                photo.name = "Assignment 1 — Crash evidence";
                SetStatus("Crash photo saved to your notepad.");
            }
            else
            {
                Destroy(photo);
                SetStatus("Photo could not be saved.");
            }
        }
        finally
        {
            RestoreHud();
            _capturing = false;
            _captureRoutine = null;
        }
    }

    private void RestoreHud()
    {
        if (_hudHidden && _hudCanvas != null)
        {
            _hudCanvas.enabled = _previousHudEnabled;
        }
        _hudHidden = false;
    }

    private void SetStatus(string message)
    {
        if (_statusText != null)
        {
            _statusText.text = message;
        }
    }
}
