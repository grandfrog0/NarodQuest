using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Minigame : MonoBehaviour, IMinigame, IDescriptable
{
    public event Action OnCompleted;
    public event Action OnReloaded;
    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            if (_isCompleted != value)
            {
                _isCompleted = value;
                OnCompleted?.Invoke();
            }
        }
    }
    private bool _isCompleted;
    public int Id => this.GetId();

    [SerializeField] private PlayerTranslator _enter;
    [SerializeField] private PlayerTranslator _exit;

    public bool TryStart()
    {
        if (IsCompleted)
        {
            return false;
        }
        HandleStart();
        return true;
    }
    protected abstract void HandleStart();
    protected abstract void HandleDispose();
    public void Dispose()
    {
        HandleDispose();
    }

    protected void Complete()
    {
        OnCompleted?.Invoke();
    }

    protected void Reload()
    {
        Dispose();
        OnReloaded?.Invoke();
    }

    public virtual List<string> GetTags()
    {
        return new List<string>
        {
            IsCompleted ? "1" : "0"
        };
    }

    public virtual void ApplyTags(List<string> tags)
    {
        IsCompleted = tags[0] == "1";
    }

    protected virtual void OnDestroy()
    {
        HandleDispose();
    }
}