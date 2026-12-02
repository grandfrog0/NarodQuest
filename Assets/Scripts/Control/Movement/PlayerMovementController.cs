using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

public class PlayerMovementController : MonoBehaviour
{
    public UnityEvent<Vector2> OnMoveAxisChanged { get; } = new();

    [SerializeField] private PlayerConfig config;
    [SerializeField] private Animator _animator;

    private Rigidbody2D _rigidbody;
    private BringableObjectController _bringableController;

    private HashSet<Blocker> _movementBlockers = new();
    public bool CanMove => _movementBlockers.Count == 0;

    public float Speed => config.Speed * (_bringableController.HasObject ? config.WeightKoefficient : 1f);

    public Vector2 Axis
    {
        get => _axis;
        set
        {
            _axis = value;
            OnMoveAxisChanged.Invoke(_axis);
        }
    }
    private Vector2 _axis;

    [Inject]
    private void Construct(BringableObjectController bringableController)
    {
        _bringableController = bringableController;
    }

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        Axis = Vector2.down;

        OnMoveAxisChanged.AddListener(axis =>
        {
            _animator.SetFloat("MoveX", axis.x);
            _animator.SetFloat("MoveY", axis.y);
        });
    }

    public void AddBlocker(Blocker movementBlocker)
    {
        _movementBlockers.Add(movementBlocker);
    }

    public void RemoveBlocker(Blocker movementBlocker)
    {
        _movementBlockers.Remove(movementBlocker);
    }

    public void Move(Vector2 direction)
    {
        if (!CanMove && direction != Vector2.zero)
        {
            return;
        }

        Vector2 totalMovement = direction.normalized * Speed * Time.fixedDeltaTime;
        Vector2 totalPosition = totalMovement + _rigidbody.position;
        _rigidbody.MovePosition(totalPosition);

        Vector2 axis;

        if (totalMovement != Vector2.zero)
        {
            axis = Mathf.Abs(totalMovement.x) > Mathf.Abs(totalMovement.y) ? Vector2.right * Mathf.Sign(totalMovement.x) : Vector2.up * Mathf.Sign(totalMovement.y);
            _animator.SetBool("IsRunning", true);
        }
        else
        {
            axis = Vector2.zero;
            _animator.SetBool("IsRunning", false);
        }

        if (Axis != axis && axis != Vector2.zero)
        {
            Axis = axis;
        }

        _animator.SetFloat("SpeedMultiplier", Speed / config.Speed);
    }
}
