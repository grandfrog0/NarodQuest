using UnityEngine;
using Zenject;

public class SelectedItemViewer : MonoBehaviour
{
    private PlayerMovementController _movementController;
    private SpriteRenderer _renderer;

    [SerializeField] private Vector2 _offset;
    [SerializeField] private float _radius;

    [Inject]
    private void Construct(GameObject player)
    {
        _movementController = player.GetComponent<PlayerMovementController>();
    }

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }

    public void SetItem(Item item)
    {
        Clear();

        if (item == null)
        {
            return;
        }

        gameObject.SetActive(true);
        _renderer.sprite = item.Icon;

        _movementController.OnMoveAxisChanged.AddListener(OnMoveAxisChanged);
    }

    public void Clear()
    {
        _movementController.OnMoveAxisChanged.RemoveListener(OnMoveAxisChanged);
        gameObject.SetActive(false);
    }

    private void OnMoveAxisChanged(Vector2 axis)
    {
        transform.localPosition = _offset + axis * _radius;
        _renderer.sortingOrder   = axis == Vector2.down ? 2 : 1;
    }
}
