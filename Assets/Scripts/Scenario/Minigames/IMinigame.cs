
using System;

public interface IMinigame
{
    event Action OnCompleted;
    void StartMinigame();
    void Dispose();
}
