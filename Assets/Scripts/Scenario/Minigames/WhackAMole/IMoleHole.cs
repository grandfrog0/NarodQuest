using System;
using System.Collections;
using UnityEngine;

public interface IMoleHole
{
    event EventHandler OnWhacked;

    IMoleHoleState HoleState { get; }
    IMoleHoleState MoleState { get; }
    IMoleHoleState CoveredState { get; }
    IMoleHoleState WhackedState { get; }

    void SetState(IMoleHoleState state);
    void HandleAttack(IAttackItem weapon);
    void ResetHole();
    void ShowMole();
    void HideMole();
    void Cover();
    void Uncover();
    void Whack();

    Coroutine StartCoroutine(IEnumerator enumerator);
    void StopCoroutine(Coroutine coroutine);
}