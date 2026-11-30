using UnityEngine;
using Zenject;
using System.Linq;

[CreateAssetMenu(fileName = "NewPickItemsQuestStep", menuName = "SO/Quests/Quest Steps/Pick Items Quest Step")]
public class PickItemsQuestStep : RequireTargetsQuestStep<DroppedItem>
{
    private InventoryManager _inventoryManager;

    [Inject]
    private void Construct(InventoryManager inventoryManager)
    {
        _inventoryManager = inventoryManager;
    }

    public override void Start()
    {
        foreach (DroppedItem target in Targets)
        {
            if (target.IsPicked)
            {
                continue;
            }
            target.IsActive = true;
            target.OnPicked += OnPicked;
            HintService.Mark(target);
        }
    }

    private void OnPicked(object sender, ItemCountPair e)
    {
        if (sender is not DroppedItem target)
        {
            return;
        }

        HintService.Unmark(target);
        target.OnPicked -= OnPicked;

        if (Targets.All(x => x.IsPicked))
        {
            Finish();
        }
    }

    protected override void HandleSkip()
    {
        foreach (DroppedItem target in Targets)
        {
            if (!target.IsPicked)
            {
                target.MarkPickedUp(true);
            }
        }
    }

    protected override void HandleFinish()
    {
        foreach (DroppedItem target in Targets)
        {
            HintService.Unmark(target);
            target.OnPicked -= OnPicked;
        }
    }
}
