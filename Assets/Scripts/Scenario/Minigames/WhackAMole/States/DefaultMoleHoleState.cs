public class DefaultMoleHoleState : IMoleHoleState
{
    public void Start(IMoleHole moleHole)
    {
        moleHole.ResetHole();
    }

    public void Finish()
    {
        return;
    }

    public void HandleAttack(IAttackItem weapon)
    {
        return;
    }
}