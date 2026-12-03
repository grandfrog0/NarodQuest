using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JoystickController : MonoBehaviour, IJoystickInput, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public event Action OnDragStart;
    public event Action OnPerformed;
    public event Action OnClick;
    public event Action OnCancelled;
    public event Action<Vector2> OnDragging;

    [SerializeField] bool xInverse;
    [SerializeField] float maxDistance;
    [SerializeField] float _cancelDistance = 50f;

    [SerializeField] private RectTransform _background;
    [SerializeField] private RectTransform _handle;

    [SerializeField] private Image _handleImage;
    [SerializeField] private Color _untouchedHandleColor;
    [SerializeField] private Color _touchedHandleColor;

    private Vector2 _startPosition;
    private float _widthAnchor;

    private bool _isCancelled;
    private bool _isDragging;

    public Vector2 Movement { get; private set; }
    private bool IsDragging
    {
        get => _isDragging;
        set
        {
            if (_isDragging == value)
            {
                return;
            }

            _isDragging = value;

            if (_isDragging)
            {
                _handleImage.color = _touchedHandleColor;
                OnDragStart?.Invoke();
            }
            else
            {
                _handleImage.color = _untouchedHandleColor;
            }
        }
    }

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        _startPosition = GetComponent<RectTransform>().anchoredPosition;
        _widthAnchor = xInverse ? Screen.width : 0f;
        _handleImage.color = _untouchedHandleColor;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 targetPosition = eventData.position;

        // инверсия в зависимости от якорей джойстика
        targetPosition.x -= _widthAnchor;

        Vector2 direction = targetPosition - _startPosition;
        direction.Normalize();

        float distance = Vector2.Distance(_startPosition, targetPosition);
        float clampedDistance = Mathf.Clamp(distance, 0f, maxDistance);

        if (clampedDistance < _cancelDistance)
        {
            clampedDistance = 0f;

            if (!_isCancelled)
            {
                _isCancelled = true;
                IsDragging = false;
                OnCancelled?.Invoke();
            }
        }
        else
        {
            if (_isCancelled)
            {
                _isCancelled = false;
            }

            IsDragging = true;
        }

        Movement = direction * clampedDistance / maxDistance;
        _handle.anchoredPosition = direction * clampedDistance;

        //if (_background.sizeDelta.x / 2 < clampedDistance)
        //{
        //    _background.
        //}

        if (!_isCancelled)
        {
            OnDragging?.Invoke(Movement);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_isCancelled)
        {
            OnPerformed?.Invoke();
        }
        Clear();
    }

    private void Clear()
    {
        _handle.anchoredPosition = Vector2.zero;
        Movement = Vector2.zero;
        _isCancelled = false;
        IsDragging = false;
    }

    public void SetActive(bool value)
    {
        if (value)
        {
            gameObject.SetActive(true);
        }
        else
        {
            Clear();
            gameObject.SetActive(false);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_isCancelled && _handle.anchoredPosition.magnitude < _cancelDistance)
        {
            OnClick?.Invoke();
        }
    }
}
