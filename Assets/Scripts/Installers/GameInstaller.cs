#region

using Zenject;

#endregion

public class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        var gameInputActions = new GameInputActions();
        gameInputActions.Enable();
        Container.Bind<GameInputActions>().FromInstance(gameInputActions).AsSingle();

        Container.BindInterfacesAndSelfTo<KeyboardInput>().AsSingle();
        Container.BindInterfacesAndSelfTo<SwipeInput>().AsSingle();
    }
}