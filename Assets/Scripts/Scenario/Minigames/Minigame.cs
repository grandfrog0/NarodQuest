using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Minigame : MonoBehaviour, IMinigame, IDescriptable
{
    public event Action OnCompleted;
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

    public abstract void StartMinigame();
    public abstract void Dispose();
    protected void Complete()
    {
        OnCompleted?.Invoke();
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
}