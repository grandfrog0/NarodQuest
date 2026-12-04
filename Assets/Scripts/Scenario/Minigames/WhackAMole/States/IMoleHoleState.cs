using System.Collections;
using UnityEngine;

public interface IMoleHoleState
{
    void Start(IMoleHole moleHole);
    void Finish();
    void HandleAttack(IAttackItem weapon);
}
