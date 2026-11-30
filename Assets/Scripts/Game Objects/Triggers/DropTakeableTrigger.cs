using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;

public class DropTakeableTrigger : MonoBehaviour, IOutlineContainer
{
    public UnityEvent OnTrigger => _onTrigger;

    public OutlineConfig Outline => null;

    [SerializeField] private UnityEvent _onTrigger = new();

    [SerializeField] string _targetTag = "Interactable";
    private PlayerBringable _target;

    private bool _isTriggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(_targetTag) && collision.TryGetComponent(out _target))
        {
            _target.OnDrop += OnTargetDrop;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag(_targetTag))
        {
            Debug.Log(collision);
            if (collision.TryGetComponent(out _target))
            {
                if (_target.IsDropped)
                {
                    OnTargetDrop(null);
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (_target != null && collision.gameObject == _target.gameObject)
        {
            _target.OnDrop -= OnTargetDrop;
            _target = null;
            _isTriggered = false;
        }
    }

    private void OnTargetDrop(PlayerBringable _)
    {
        if (_isTriggered)
        {
            return;
        }

        OnTrigger.Invoke();
        _isTriggered = true;
    }
}
