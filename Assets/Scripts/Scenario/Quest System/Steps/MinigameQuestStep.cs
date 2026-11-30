using UnityEngine;

[CreateAssetMenu(fileName = "NewMinigameQuestStep", menuName = "SO/Quests/Quest Steps/Minigame Quest Step")]
public class MinigameQuestStep : RequireTargetQuestStep<Minigame>
{
    public override void Start()
    {
        Target.OnCompleted += OnMinigameCompleted;
    }

    private void OnMinigameCompleted()
    {
        Finish();
    }

    protected override void HandleSkip()
    {

    }

    protected override void HandleFinish()
    {
        Target.OnCompleted -= OnMinigameCompleted;
    }
}