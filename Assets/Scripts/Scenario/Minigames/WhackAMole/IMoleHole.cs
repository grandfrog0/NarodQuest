using System;
using System.Collections;
using UnityEngine;

public interface IMoleHole
{
    event EventHandler OnWhacked;
    event EventHandler OnCovered;

    IMoleHoleState HoleState { get; }
    IMoleHoleState MoleState { get; }
    IMoleHoleState CoveredState { get; }
    IMoleHoleState WhackedState { get; }

    void SetState(IMoleHoleState state);
    void HandleAttack(IDurable weapon);
    void ShowMole();
    void HideMole();
    void Cover();
    void Whack();

    Coroutine StartCoroutine(IEnumerator enumerator);
    void StopCoroutine(Coroutine coroutine);
}