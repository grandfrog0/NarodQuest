using UnityEngine;

[CreateAssetMenu(fileName = "NewMinigameQuestStep", menuName = "SO/Quests/Quest Steps/Minigame Quest Step")]
public class MinigameQuestStep : RequireTargetQuestStep<Minigame>
{
    // TODO: если пройдено - засчитать
    // TODO: показать подсказку ко входу игры

    public override void Start()
    {
        if (Target.IsCompleted)
        {
            Finish();
        }

        Target.OnCompleted += OnMinigameCompleted;
        HintService.Mark(Target.gameObject);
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
        HintService.Unmark(Target.gameObject);
    }
}