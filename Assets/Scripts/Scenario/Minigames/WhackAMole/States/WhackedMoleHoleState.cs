public class WhackedMoleHoleState : IMoleHoleState
{
    public void Start(IMoleHole moleHole)
    {
        moleHole.Whack();
    }

    public void Finish()
    {
        return;
    }

    public void HandleAttack(IDurable weapon)
    {
        return;
    }
}