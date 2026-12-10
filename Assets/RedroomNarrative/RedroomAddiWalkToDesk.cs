using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(UnityEngine.AI.NavMeshAgent), typeof(Animator))]
public class RedroomAddiWalkToDesk : MonoBehaviour
{
    [Header("Destination")]
    [SerializeField] private Transform _deskDestination;
    [Tooltip("Maximum distance to search for the nearby walking map.")]
    [SerializeField, Min(0.05f)] private float _navMeshSearchDistance = 0.5f;
    [SerializeField, Min(0.01f)] private float _arrivalTolerance = 0.1f;
    [SerializeField, Min(1f)] private float _pathCalculationTimeout = 10f;

    [Header("Story Flags")]
    [SerializeField] private string _startFlag = "met_addi";
    [SerializeField] private string _arrivalFlag = "addi_at_desk";

    [Header("Animation")]
    [SerializeField] private string _speedParameter = "Speed";

    private UnityEngine.AI.NavMeshAgent _agent;
    private Animator _animator;
    private RedroomGameState _state;
    private int _speedParameterId;
    private Vector3 _destination;
    private bool _walking;
    private bool _arrived;
    private bool _failed;
    private float _pathRequestedAt;

    private void Awake()
    {
        _agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        _animator = GetComponent<Animator>();
        _speedParameterId = Animator.StringToHash(_speedParameter);
    }

    private void OnEnable()
    {
        ConnectToState();
    }

    private void Start()
    {
        if (_deskDestination == null || string.IsNullOrWhiteSpace(_startFlag) ||
            string.IsNullOrWhiteSpace(_arrivalFlag))
        {
            Fail("Assign Addi's desk destination and both story flags.");
            return;
        }

        bool hasSpeedParameter = false;
        foreach (AnimatorControllerParameter parameter in _animator.parameters)
        {
            if (parameter.nameHash == _speedParameterId && parameter.type == AnimatorControllerParameterType.Float)
                hasSpeedParameter = true;
        }
        if (!hasSpeedParameter)
        {
            Fail("Assign RedroomAddiLocomotion to Addi's Animator. It needs a float Speed parameter.");
            return;
        }

        ConnectToState();
        if (_state == null)
        {
            Fail("Addi's movement needs GameState. Start the game from StartScreen.");
            return;
        }
        HandleStateChanged();
    }

    private void OnDisable()
    {
        if (_state != null) _state.Changed -= HandleStateChanged;
        _state = null;
        _walking = false;
        if (_agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh)
            _agent.ResetPath();
        if (_animator != null && _animator.runtimeAnimatorController != null)
            _animator.SetFloat(_speedParameterId, 0f);
    }

    private void Update()
    {
        if (!_walking) return;
        if (!_agent.isActiveAndEnabled || !_agent.isOnNavMesh)
        {
            Fail("Addi left the walking map or her NavMesh Agent was disabled.");
            return;
        }

        _animator.SetFloat(_speedParameterId, _agent.velocity.magnitude);
        if (_agent.pathPending)
        {
            if (Time.time - _pathRequestedAt > _pathCalculationTimeout)
                Fail("Addi's path calculation did not complete. Check the baked NavMesh.");
            return;
        }

        if (_agent.pathStatus != UnityEngine.AI.NavMeshPathStatus.PathComplete)
        {
            Fail("Addi cannot reach the desk on a complete path. Check the destination and rebake if geometry changed.");
            return;
        }

        Vector3 delta = _agent.nextPosition - _destination;
        delta.y = 0f;
        float distance = _agent.stoppingDistance + _arrivalTolerance;
        if (_agent.remainingDistance <= distance && delta.sqrMagnitude <= distance * distance)
        {
            _walking = false;
            _arrived = true;
            _agent.ResetPath();
            _agent.isStopped = true;
            _animator.SetFloat(_speedParameterId, 0f);
            _state.SetFlag(_arrivalFlag);
        }
    }

    private void ConnectToState()
    {
        if (_state != null) return;
        _state = RedroomGameState.Instance;
        if (_state != null) _state.Changed += HandleStateChanged;
    }

    private void HandleStateChanged()
    {
        if (_failed || _state == null || _deskDestination == null || _walking || _arrived) return;
        if (!_state.HasFlag(_startFlag)) return;

        var filter = new UnityEngine.AI.NavMeshQueryFilter
        {
            agentTypeID = _agent.agentTypeID,
            areaMask = _agent.areaMask
        };
        UnityEngine.AI.NavMeshHit target;
        if (!UnityEngine.AI.NavMesh.SamplePosition(_deskDestination.position, out target, _navMeshSearchDistance, filter))
        {
            Fail("Addi's desk destination is not near her baked NavMesh.");
            return;
        }
        _destination = target.position;

        // On a later office visit, keep her at the desk instead of repeating the walk.
        if (_state.HasFlag(_arrivalFlag))
        {
            if (!_agent.Warp(_destination))
            {
                Fail("Could not restore Addi to her desk on the walking map.");
                return;
            }
            _arrived = true;
            _agent.isStopped = true;
            _animator.SetFloat(_speedParameterId, 0f);
            return;
        }

        if (!_agent.isActiveAndEnabled || !_agent.isOnNavMesh)
        {
            Fail("Addi's NavMesh Agent must be enabled and placed on the baked walking map.");
            return;
        }
        var path = new UnityEngine.AI.NavMeshPath();
        if (!_agent.CalculatePath(_destination, path) || path.status != UnityEngine.AI.NavMeshPathStatus.PathComplete)
        {
            Fail("There is no complete route from Addi to the desk destination.");
            return;
        }
        _agent.isStopped = false;
        if (!_agent.SetPath(path))
        {
            Fail("Addi's NavMesh Agent could not accept the desk route.");
            return;
        }
        _pathRequestedAt = Time.time;
        _walking = true;
    }

    private void Fail(string message)
    {
        _failed = true;
        _walking = false;
        if (_agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh)
        {
            _agent.ResetPath();
            _agent.isStopped = true;
        }
        Debug.LogError(message, this);
    }
}
