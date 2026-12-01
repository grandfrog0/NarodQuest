public class CoveredMoleHoleState : IMoleHoleState
{
    private IMoleHole _moleHole;

    public void Start(IMoleHole moleHole)
    {
        _moleHole = moleHole;
        _moleHole.Cover();
    }

    public void Finish()
    {
        return;
    }

    public void HandleAttack(IDurable weapon)
    {
        weapon.Reduce(1);
    }
}