using UnityEngine;
using Zenject;

public class ClaimRewardInstaller : MonoInstaller
{
    [SerializeField] private ClaimItemView _claimItemView;

    public override void InstallBindings()
    {
        Container.BindInstance(_claimItemView);
    }
}