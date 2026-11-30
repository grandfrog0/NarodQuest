using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "NewStartQuestReward", menuName = "SO/Quests/Rewards/Start Quest Reward")]
public class StartQuestReward : QuestReward
{
    [SerializeField] private QuestInfo _quest;
    private QuestLauncher _questLauncher;

    [Inject]
    private void Construct(QuestLauncher questLauncher)
    {
        _questLauncher = questLauncher;
    }

    public override void Receive()
    {
        _questLauncher.TryLaunch(_quest);
    }
}
