
using System;

public interface IMinigame
{
    event Action OnCompleted;
    bool TryStart();
    void Dispose();
}
