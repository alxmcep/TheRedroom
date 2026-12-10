using UnityEngine;

public class OfficeDoor : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Transform _interactionPoint;
    [SerializeField] private float _interactionDistance = 2f;
    [SerializeField] private GameObject _prompt;
    [SerializeField] private bool _isExitDoor;

    [Header("Opening Door")]
    [SerializeField] private Transform _doorPivot;
    [SerializeField] private float _openAngle = 90f;
    [SerializeField] private float _openingSpeed = 120f;

    private Quaternion _openRotation;
    private bool _isOpen;

    public bool IsExitDoor => _isExitDoor;
    public bool CanInteract => _isExitDoor || !_isOpen;

    private void Awake()
    {
        SetPromptVisible(false);

        if (_doorPivot != null)
        {
            _openRotation =
                _doorPivot.localRotation *
                Quaternion.Euler(0f, _openAngle, 0f);
        }
    }

    private void Update()
    {
        if (!_isOpen || _doorPivot == null)
        {
            return;
        }

        _doorPivot.localRotation = Quaternion.RotateTowards(
            _doorPivot.localRotation,
            _openRotation,
            _openingSpeed * Time.deltaTime);
    }

    public float DistanceFrom(Vector3 playerPosition)
    {
        Transform point = _interactionPoint != null
            ? _interactionPoint
            : transform;

        return Vector3.Distance(playerPosition, point.position);
    }

    public bool IsInRange(Vector3 playerPosition)
    {
        return CanInteract &&
               DistanceFrom(playerPosition) <= _interactionDistance;
    }

    public void SetPromptVisible(bool visible)
    {
        if (_prompt != null)
        {
            _prompt.SetActive(visible);
        }
    }

    public void Open()
    {
        if (_isExitDoor || _isOpen || _doorPivot == null)
        {
            return;
        }

        _isOpen = true;
        SetPromptVisible(false);
    }
}