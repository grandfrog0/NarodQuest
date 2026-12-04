using System.Collections;
using UnityEngine;

public class CoveredMoleHoleState : IMoleHoleState
{
    private IMoleHole _moleHole;
    private Coroutine _coverRoutine;

    private MoleHoleConfig _config;

    public CoveredMoleHoleState(MoleHoleConfig config)
    {
        _config = config;
    }

    public void Start(IMoleHole moleHole)
    {
        _moleHole = moleHole;

        _moleHole.Cover();
        _coverRoutine = _moleHole.StartCoroutine(CoverRoutine());
    }

    public void Finish()
    {
        if (_coverRoutine != null)
        {
            _moleHole.StopCoroutine(_coverRoutine);
            _coverRoutine = null;
        }
    }

    public void HandleAttack(IAttackItem weapon)
    {
        if (weapon is IDurable durable)
        {
            durable.Reduce(1);
        }
    }

    private IEnumerator CoverRoutine()
    {
        float period = Random.Range(_config.CoveredPeriodRange.x, _config.CoveredPeriodRange.y);
        yield return new WaitForSeconds(period);

        if (Random.value < 0.5f)
        {
            _moleHole.SetState(_moleHole.HoleState);
        }
        else
        {
            _moleHole.SetState(_moleHole.MoleState);
        }
    }
}

