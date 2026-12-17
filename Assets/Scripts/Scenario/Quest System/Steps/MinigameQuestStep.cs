using UnityEngine;

[CreateAssetMenu(fileName = "NewMinigameQuestStep", menuName = "SO/Quests/Quest Steps/Minigame Quest Step")]
public class MinigameQuestStep : RequireTargetQuestStep<Minigame>
{
    // TODO: если пройдено - засчитать
    // TODO: показать подсказку ко входу игры

    private MinigameTransitionController _minigameTransitionController;

    public override void Start()
    {
        if (Target.IsCompleted)
        {
            Finish();
        }

        _minigameTransitionController = Target.GetComponent<MinigameTransitionController>();

        if (_minigameTransitionController != null)
        {
            _minigameTransitionController.OnCompleted += OnMinigameCompleted;
        }
        else
        {
            Target.OnCompleted += OnMinigameCompleted;
        }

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
        if (_minigameTransitionController != null)
        {
            _minigameTransitionController.OnCompleted -= OnMinigameCompleted;
        }
        else
        {
            Target.OnCompleted -= OnMinigameCompleted;
        }

        HintService.Unmark(Target.gameObject);
    }
}