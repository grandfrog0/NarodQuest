using System;
using UnityEngine;

/// <summary>
/// Объект, который можно тащить и ставить
/// </summary>
[RequireComponent(typeof(ItemRenderer))]
public class PlayerBringable : MonoBehaviour, ILocationRelative, IItem
{
    public event Action<PlayerBringable> OnDrag;
    public event Action<PlayerBringable> OnDrop;

    private Collider2D _collider;
    private Transform _defaultParent;

    [SerializeField] private bool _isActive = true;
    public bool IsActive
    {
        get => _isActive;
        set => _isActive = value;
    }

    public ItemRenderer Renderer
    {
        get
        {
            if (_renderer == null)
            {
                _renderer = GetComponent<ItemRenderer>();
            }
            return _renderer;
        }
    }

    public bool IsDropped => Parent == null;
    public ILocationRelative Parent { get; private set; }
    public Location Location => Parent != null ? Parent.Location : _ownLocation;

    public int Id => this.GetId();

    [SerializeField] private Location _ownLocation;

    private ItemRenderer _renderer;

    [SerializeField] private Vector2 _offsetHorizontal;
    [SerializeField] private Vector2 _offsetVertical;
    [SerializeField] private Vector2 _offset;
    public Vector2 GetOffset(Vector2 axis) => _offsetHorizontal * axis.x + _offsetVertical * axis.y + _offset;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        _defaultParent = transform.parent;
    }

    public void Initialize(Location location)
    {
        _ownLocation = location;
    }

    public void Drag(Transform currentParent, ILocationRelative parent)
    {
        transform.SetParent(currentParent);

        Parent = parent;
        _ownLocation = null;

        _collider.enabled = false;

        IsActive = false;
        OnDrag?.Invoke(this);
    }

    public void Drop(Vector3 dropPosition)
    {
        transform.SetParent(_defaultParent);

        _ownLocation = Parent.Location;
        Parent = null;

        _collider.enabled = true;
        transform.position = dropPosition;

        if (Renderer != null)
        {
            Renderer.SortingOrder = 0;
        }

        IsActive = true;
        OnDrop?.Invoke(this);
    }

    public void SetParent(Transform parent)
    {
        transform.SetParent(parent);
    }
}
