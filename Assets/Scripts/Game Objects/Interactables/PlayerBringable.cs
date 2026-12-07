using System;
using UnityEngine;
using Zenject;

/// <summary>
/// Объект, который можно тащить и ставить
/// </summary>
[RequireComponent(typeof(ItemRenderer))]
public class PlayerBringable : MonoBehaviour, IInteractiveItem, ILocationRelative, IPlaceableItem, IAttackItem, INamed
{
    public event Action<PlayerBringable> OnDrag;
    public event Action<PlayerBringable> OnDrop;
    public event Action<ItemSurface> OnSurfaceChanged;

    private Collider2D _collider;
    private BringableObjectController _bringableController;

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

    public ItemSurface Surface { get; private set; }

    public bool IsDropped => Parent == null;
    public ILocationRelative Parent { get; private set; }
    public Location Location => Parent != null ? Parent.Location : _ownLocation;

    public int Id => this.GetId();

    [field: SerializeField] public string Name { get; private set; }

    [SerializeField] private Location _ownLocation;

    private ItemRenderer _renderer;

    [SerializeField] private Vector2 _offsetHorizontal;
    [SerializeField] private Vector2 _offsetVertical;
    [SerializeField] private Vector2 _offset;
    public Vector2 GetOffset(Vector2 axis) => _offsetHorizontal * axis.x + _offsetVertical * axis.y + _offset;

    [Inject]
    private void Construct(BringableObjectController bringableController)
    {
        _bringableController = bringableController;
    }

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    public void Initialize(Location location)
    {
        _ownLocation = location;
    }

    public bool CanInteract(InteractionData interactionData, InteractableObject interactableObject)
    {
        if (interactableObject is MoleHole)
        {
            return true;
        }

        return false;
    }

    public bool HandleInteraction(InteractionData interactionData, InteractableObject interactableObject)
    {
        if (CanInteract(interactionData, interactableObject))
        {
            interactableObject.Interact(interactionData);
            _bringableController.SwitchBring(this, interactableObject.transform.position);
            return true;
        }

        _bringableController.SwitchBring(this, interactionData.Point);
        return false;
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
        transform.SetParent(null);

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

    public void SetSurface(ItemSurface surface, Transform parent)
    {
        Surface = surface;
        transform.SetParent(parent);
        OnSurfaceChanged?.Invoke(Surface);
    }

    public void ResetSurface()
    {
        Surface = null;
        OnSurfaceChanged?.Invoke(Surface);
    }
}
