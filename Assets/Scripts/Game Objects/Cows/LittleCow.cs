using UnityEngine;

[RequireComponent(typeof(CowData), typeof(PlayerBringable))]
public class LittleCow : MonoBehaviour
{
    private CowData _cowData;
    private PlayerBringable _playerBringable;
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _cowData = GetComponent<CowData>();
        _playerBringable = GetComponent<PlayerBringable>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        _playerBringable.OnDrag += OnDrag;
        _playerBringable.OnDrop += OnDrop;
        _playerBringable.OnSurfaceChanged += OnSurfaceChanged;
    }

    private void OnSurfaceChanged(ItemSurface obj)
    {
        _cowData.IsActive = _playerBringable.Surface == null;
    }

    private void OnDisable()
    {
        _playerBringable.OnDrag -= OnDrag;
        _playerBringable.OnDrop -= OnDrop;
        _playerBringable.OnSurfaceChanged -= OnSurfaceChanged;
    }

    private void OnDrop(PlayerBringable obj)
    {
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
    }

    private void OnDrag(PlayerBringable obj)
    {
        _cowData.IsActive = false;
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;

        _rigidbody.linearVelocity = Vector2.zero;
        _cowData.Model.localRotation = Quaternion.identity;
        _cowData.Model.localScale = _cowData.Scale;
    }
}