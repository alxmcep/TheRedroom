using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class RedroomDeskTrigger : MonoBehaviour
{
    [Header("Player")]
    [Tooltip("Assign the existing Player object's CharacterController.")]
    [SerializeField] private CharacterController _player;

    [Header("Story Flags")]
    [SerializeField] private string _requiredFlag = "met_addi";
    [SerializeField] private string _completionFlag = "reached_desk";

    [Header("After Reaching the Desk")]
    [SerializeField] private UnityEngine.Events.UnityEvent _onDeskReached = new UnityEngine.Events.UnityEvent();

    private void Reset()
    {
        ConfigureTrigger();
    }

    private void Awake()
    {
        ConfigureTrigger();
        if (_player == null || string.IsNullOrWhiteSpace(_completionFlag))
        {
            Debug.LogError("Assign the player and a completion flag on RedroomDeskTrigger.", this);
            enabled = false;
        }
    }

    private void ConfigureTrigger()
    {
        // These components belong only to this new, dedicated trigger object.
        BoxCollider box = GetComponent<BoxCollider>();
        box.isTrigger = true;
        Rigidbody body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.isKinematic = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryComplete(other);
    }

    private void OnTriggerStay(Collider other)
    {
        // Also handles a player already inside when the welcome finishes.
        TryComplete(other);
    }

    private void TryComplete(Collider other)
    {
        if (!isActiveAndEnabled || other != _player)
        {
            return;
        }

        RedroomGameState state = RedroomGameState.Instance;
        if (state == null || state.HasFlag(_completionFlag))
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(_requiredFlag) && !state.HasFlag(_requiredFlag))
        {
            return;
        }

        state.SetFlag(_completionFlag);
        _onDeskReached.Invoke();
    }
}
