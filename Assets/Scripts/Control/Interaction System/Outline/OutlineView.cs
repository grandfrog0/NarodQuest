using System;
using System.Collections;
using UnityEngine;
using Zenject;

public class OutlineView : MonoBehaviour, IPoolable<OutlineData, Transform, IMemoryPool>, IDisposable
{
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _outlineRenderer;
    [SerializeField] private Transform _arrowOffset;
    [SerializeField] private SpriteRenderer _arrowRenderer;

    private IMemoryPool _pool;

    private OutlineData _data;

    public OutlineState State
    {
        get => _state;
        set
        {
            _state = value;

            if (_isAnimationPlaying)
            {
                return;
            }

            switch (_state)
            {
                case OutlineState.Disposed:
                    Dispose();
                    break;

                case OutlineState.Highlighted:
                    SetDynamic(false);
                    break;

                case OutlineState.Selected:
                    SetDynamic(true);
                    break;
            }
        }
    }
    private OutlineState _state;

    private bool _isDynamic;

    public bool IsForced => _isForced;
    private bool _isForced;

    private Transform _parent;
    [SerializeField] private bool _isAnimationPlaying = false;

    private Coroutine _triggerRoutine;

    private void Initialize(OutlineData data, Transform parent)
    {
        _data = data;

        _outlineRenderer.sprite = _data.OutlineSprite;
        _outlineRenderer.color = _data.OutlineSelectedColor;
        _outlineRenderer.sortingOrder = _data.SortingOrder;
        _arrowRenderer.sprite = _data.ArrowSprite;
        _arrowRenderer.color = _data.ArrowSelectedColor;

        _arrowOffset.localPosition = _data.ArrowOffset;

        transform.SetParent(parent);
        transform.localPosition = _data.OutlineOffset;
        transform.localScale = _data.OutlineSize;

        _isForced = false;
        _isAnimationPlaying = false;
    }

    public void Interact()
    {
        Debug.Log($"[{GetInstanceID()}] Try interact: {_isAnimationPlaying}, state: {State}", this);

        if (_isAnimationPlaying)
        {
            OnAnimationFinished();
        }

        SetDynamic(true);

        _parent = transform.parent;
        transform.SetParent(null);

        _isAnimationPlaying = true;
        Debug.Log($"[{GetInstanceID()}] start animation 'Trigger'. Waiting to the end (event in animation)", this);
        PlayTrigger();
    }

    public void SetForced(bool value)
    {
        _isForced = value;
        Refresh();
    }

    public void OnAnimationFinished()
    {
        Debug.Log($"[{GetInstanceID()}] ANIMATION FINISHED. IS PLAYING: {_isAnimationPlaying}", this);

        if (!_isAnimationPlaying)
        {
            return;
        }

        _isAnimationPlaying = false;

        if (_parent != null)
        {
            Debug.Log("Animation Finished 1");
            transform.SetParent(_parent);
            transform.localPosition = _data.OutlineOffset;
            PlayDefault();
        }

        Debug.Log($"[{GetInstanceID()}] Обновляем состояние до " + State, this);
        State = State;
    }

    public void Dispose()
    {
        Debug.LogWarning($"[{GetInstanceID()}] Try to dispose. {_isAnimationPlaying}", this);
        if (_isAnimationPlaying)
        {
            _parent = null;
            State = OutlineState.Disposed;
        }
        else
        {
            //Destroy(gameObject);
            _pool.Despawn(this);
        }
    }

    private void SetDynamic(bool value)
    {
        _isDynamic = value;
        Refresh();
    }

    private void Refresh()
    {
        _arrowRenderer.gameObject.SetActive(_isForced || _isDynamic);

        if (_isForced)
        {
            _outlineRenderer.color = _isDynamic ? _data.OutlineForcedColor : _data.OutlineHighlightedForcedColor;
            _arrowRenderer.color = _isDynamic ? _data.ArrowForcedColor : _data.ArrowHighlightedForcedColor;
        }
        else
        {
            _outlineRenderer.color = _isDynamic ? _data.OutlineSelectedColor : _data.OutlineHighlightedColor;
            _arrowRenderer.color = _isDynamic ? _data.ArrowSelectedColor : _data.ArrowHighlightedColor;
        }
    }

    private void PlayTrigger()
    {
        if (_triggerRoutine != null)
        {
            StopCoroutine(_triggerRoutine);
            OnAnimationFinished();
        }

        _triggerRoutine = StartCoroutine(TriggerAnimationRoutine());
    }

    private void PlayDefault()
    {
        if (_triggerRoutine != null)
        {
            StopCoroutine(_triggerRoutine);
            OnAnimationFinished();

            _triggerRoutine = null;
        }

        _animator.Play("pulse");
    }

    private IEnumerator TriggerAnimationRoutine()
    {
        _animator.Play("trigger");

        yield return new WaitForSeconds(0.4f);

        OnAnimationFinished();

        _triggerRoutine = null;
    }

    public void OnSpawned(OutlineData data, Transform parent, IMemoryPool pool)
    {
        _pool = pool;

        gameObject.SetActive(true);
        Initialize(data, parent);

        Debug.Log($"[{GetInstanceID()}] Spawned.", this);
    }

    public void OnDespawned()
    {
        _data = null;
        transform.parent = null;

        gameObject.SetActive(false);

        Debug.Log($"[{GetInstanceID()}] Despawned.", this);
    }

    public class Factory : PlaceholderFactory<OutlineData, Transform, OutlineView> { }
}
