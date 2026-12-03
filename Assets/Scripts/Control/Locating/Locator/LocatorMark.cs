using UnityEngine;
using Zenject;

public class LocatorMark : MonoBehaviour
{
    [SerializeField] private GameObject _graphics;
    [SerializeField] private float _offset;
    private RectTransform _rect;
    private Transform _target;
    private bool _isTargetOnScreen;
    private bool _lookInsideScreen;

    float _halfWidth;
    float _halfHeight;

    public Transform Target
    {
        get => _target;
        set
        {
            gameObject.SetActive(true);

            _target = value;
            _locationRelativeTarget = _target.GetComponent<ILocationRelative>();
        }
    }
    private ILocationRelative _locationRelativeTarget;
    private LocatorPositionCalculator _locatorPositionCalculator;

    public void Initialize(LocatorPositionCalculator locatorPositionCalculator)
    {
        _locatorPositionCalculator = locatorPositionCalculator;

        _rect = GetComponent<RectTransform>();
        _halfWidth = Screen.width / 2 - _offset;
        _halfHeight = Screen.height / 2 - _offset;
    }

    public void Handle(float deltaTime)
    {
        if (_target == null)
        {
            return;
        }

        Vector3 targetWorldPosition = _locatorPositionCalculator.Calculate(_target.position, _locationRelativeTarget?.Location);
        Vector3 targetPosition = Camera.main.WorldToScreenPoint(targetWorldPosition);
        
        // Если позиция поменялась, значит указывает в другую локацию.
        // Тогда нужно указывать на вход в локацию, даже если он на экране.
        bool lookInsideScreen = targetWorldPosition != _target.position;

        bool isOnScreen = IsOnScreen(targetPosition);

        if (isOnScreen != _isTargetOnScreen || _lookInsideScreen != lookInsideScreen)
        {
            _isTargetOnScreen = isOnScreen;
            _lookInsideScreen = lookInsideScreen;
            _graphics.gameObject.SetActive(lookInsideScreen || !isOnScreen);
        }

        targetPosition = Normalize(targetPosition);

        if (!isOnScreen)
        {
            targetPosition = Clamp(targetPosition);
            _rect.anchoredPosition = Vector2.Lerp(_rect.anchoredPosition, targetPosition, deltaTime * 5);
            _rect.up = Vector2.Lerp(_rect.up, -targetPosition, deltaTime * 3);
        }
        else if (lookInsideScreen)
        {
            _rect.up = Vector2.Lerp(_rect.up, -targetPosition, deltaTime * 3);
            _rect.anchoredPosition = Vector2.Lerp(_rect.anchoredPosition, targetPosition + _rect.up * _offset, deltaTime * 5);
        }
    }

    private bool IsOnScreen(Vector3 position)
    {
        return position.x >= 0 && position.x < Screen.width && position.y >= 0 && position.y < Screen.height;
    }

    private Vector3 Normalize(Vector3 position)
    {
        position.x -= _halfWidth + 150;
        position.y -= _halfHeight;
        return position;
    }

    private Vector2 Clamp(Vector2 position)
    {
        float multiplier = Mathf.Min(Mathf.Abs(_halfHeight / position.y), Mathf.Abs(_halfWidth / position.x));
        float magnitude = position.magnitude * multiplier;

        return Vector2.ClampMagnitude(position, magnitude);
    }

    public void Clear()
    {
        _target = null;
        _locationRelativeTarget = null;

        gameObject.SetActive(false);
    }
}
