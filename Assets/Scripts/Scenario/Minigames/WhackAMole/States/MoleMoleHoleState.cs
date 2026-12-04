using System.Collections;
using UnityEngine;

/// <summary>
/// Кротовуха
/// </summary>
public class MoleMoleHoleState : IMoleHoleState
{
    private IMoleHole _moleHole;
    private Coroutine _hideMoleRoutine;

    private MoleHoleConfig _config;

    public MoleMoleHoleState(MoleHoleConfig config)
    {
        _config = config;
    }

    public void Start(IMoleHole moleHole)
    {
        _moleHole = moleHole;
        _moleHole.ShowMole();

        _hideMoleRoutine = _moleHole.StartCoroutine(HideMoleRoutine());
    }

    public void Finish()
    {
        _moleHole.HideMole();

        if (_hideMoleRoutine != null)
        {
            _moleHole.StopCoroutine(_hideMoleRoutine);
            _hideMoleRoutine = null;
        }
    }

    public void HandleAttack(IAttackItem weapon)
    {
        _moleHole.SetState(_moleHole.WhackedState);
    }

    private IEnumerator HideMoleRoutine()
    {
        float period = Random.Range(_config.MolePeriodRange.x, _config.MolePeriodRange.y);

        yield return new WaitForSeconds(period);

        if (Random.value <= _config.CoverProbability)
        {
            _moleHole.SetState(_moleHole.CoveredState);
        }
        else
        {
            _moleHole.SetState(_moleHole.HoleState);
        }
    }
}