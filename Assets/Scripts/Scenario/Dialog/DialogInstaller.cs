using UnityEngine;
using Zenject;

public class DialogInstaller : MonoInstaller
{
    [SerializeField] private DialogManager _dialogManager;
    [SerializeField] private DialogWindowManager _dialogWindowManager;

    [SerializeField] private DialogsContainer _dialogsContainer;

    public override void InstallBindings()
    {
        Container.BindInstance(_dialogManager);
        Container.BindInstance(_dialogWindowManager);

        Container.BindInstance(_dialogsContainer);

        Container.BindInterfacesAndSelfTo<DialogMovementBlocker>().AsSingle().NonLazy();
    }
}