using System.Collections;
using UnityEngine;

public class HoleMoleHoleState : IMoleHoleState
{
    private IMoleHole _moleHole;
    private Coroutine _showMoleRoutine;

    private MoleHoleConfig _config;

    public HoleMoleHoleState(MoleHoleConfig config)
    {
        _config = config;
    }

    public void Start(IMoleHole moleHole)
    {
        _moleHole = moleHole;
        _showMoleRoutine = _moleHole.StartCoroutine(ShowMoleRoutine());
    }

    public void Finish()
    {
        if (_showMoleRoutine != null)
        {
            _moleHole.StopCoroutine(_showMoleRoutine);
            _showMoleRoutine = null;
        }
    }

    public void HandleAttack(IAttackItem weapon)
    {
        return;
    }

    private IEnumerator ShowMoleRoutine()
    {
        float period = Random.Range(_config.HolePeriodRange.x, _config.HolePeriodRange.y);

        yield return new WaitForSeconds(period);

        if (Random.value <= _config.CoverProbability)
        {
            _moleHole.SetState(_moleHole.CoveredState);
        }
        else
        {
            _moleHole.SetState(_moleHole.MoleState);
        }
    }
}
