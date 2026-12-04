using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using Zenject;

/// <summary>
/// Объект, контролирующий поведение PlayerBringable
/// </summary>
[RequireComponent(typeof(PlayerBringable))]
public class TakeableObject : InteractableObject, IDescriptable
{
    public PlayerBringable Bringable => _bringable;
    public override bool IsActive
    { 
        get => _bringable.IsActive; 
        set
        {
            _bringable.IsActive = value;
            base.IsActive = value;
        }
    }
    public int Id => this.GetId();

    private PlayerBringable _bringable;
    private BringableObjectController _bringableController;
    private LocationsContainer _locationsContainer;

    [Inject]
    private void Construct(BringableObjectController bringableController, LocationsContainer locationsContainer)
    {
        _bringableController = bringableController;
        _locationsContainer = locationsContainer;
    }

    protected override void HandleInteraction(InteractionData data)
    {
        bool isBrought = _bringableController.SwitchBring(_bringable, data.Point);
        IsActive = !isBrought;
    }

    private void Awake()
    {
        _bringable = GetComponent<PlayerBringable>();
    }

    public List<string> GetTags()
    {
        List<string> result = new List<string>();

        if (_bringableController.Current != Bringable)
        {
            result.Add(transform.position.x.ToString("0.##"));
            result.Add(transform.position.y.ToString("0.##"));

            if (!string.IsNullOrEmpty(Bringable.Location?.Id))
            {
                result.Add(Bringable.Location?.Id);
            }
        }

        return result;
    }

    public void ApplyTags(List<string> tags)
    {
        int count = tags.Count;
        if (count >= 2)
        {
            transform.position = new Vector3(float.Parse(tags[0]), float.Parse(tags[1]));
        }

        if (count >= 3)
        {
            Bringable.Initialize(_locationsContainer.GetById(tags[2]), _bringableController);
        }
        else
        {
            Bringable.Initialize(default, _bringableController);
        }
    }
}
