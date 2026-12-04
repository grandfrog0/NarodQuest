using NUnit.Framework.Constraints;
using System;
using UnityEngine;
using UnityEngine.Events;

public class BringableObjectController : MonoBehaviour
{
    public event Action OnCurrentChanged;
    public bool HasObject => Current != null;
    [SerializeField] private Vector2 _offset = Vector2.down;
    [SerializeField] private float _radius = 0.5f;
    [SerializeField] private LayerMask _obstacleMask;
    private PlayerMovementController _movementController;
    private ILocationRelative _locationRelativePlayer;
    private Vector2 _lastAxis;
    private PlayerBringable _current;

    [SerializeField] private LayerMask _itemSurfaceMask;

    public PlayerBringable Current
    {
        get => _current;
        private set
        {
            _current = value;
            OnCurrentChanged?.Invoke();
        }
    }

    public void Initialize()
    {
        _movementController = GetComponent<PlayerMovementController>();
        _locationRelativePlayer = GetComponent<ILocationRelative>();
    }

    public ItemSurface GetSurface(Vector3 position)
    {
        RaycastHit2D hit = Physics2D.Raycast(position, Vector2.zero, 1f, _itemSurfaceMask);
        return hit.collider?.GetComponent<ItemSurface>();
    }

    public bool IsCorrectPlace(Vector3 position)
    {
        if (GetSurface(position) != null)
        {
            return true;
        }

        RaycastHit2D hit = Physics2D.Raycast(position, Vector2.zero, 1f, _obstacleMask);
        return hit.collider == null;
    }

    public bool SwitchBring(PlayerBringable bringable, Vector3 point)
    {
        if (Current != bringable)
        {
            Bring(bringable);
            return true;
        }
        else
        {
            TryDetach(point);
            return false;
        }
    }

    public void Bring(PlayerBringable bringable)
    {
        TryDetach();

        Current = bringable;

        Current.Drag(transform, _locationRelativePlayer);
        OnMoveAxisChanged(_movementController.Axis);
        _movementController.OnMoveAxisChanged.AddListener(OnMoveAxisChanged);
    }

    public bool TryDetach(Vector3 point = default, bool savePosition = false)
    {
        if (Current == null || !IsCorrectPlace(point))
        {
            return false;
        }

        if (savePosition)
        {
            point = (Vector2)transform.position + _offset/* + Current.GetOffset(_lastAxis)*/ + _lastAxis * _radius;
        }
        Current.Drop(point);
        _movementController.OnMoveAxisChanged.RemoveListener(OnMoveAxisChanged);

        Current = null;

        return true;
    }

    private void OnMoveAxisChanged(Vector2 axis)
    {
        if (!Current)
        {
            return;
        }

        Current.transform.localPosition = _offset + Current.GetOffset(axis) + axis * _radius;
        Current.Renderer.SortingOrder = axis == Vector2.down ? 1 : 0;

        _lastAxis = axis;
    }

    private void OnDestroy()
    {
        TryDetach();
    }
}
