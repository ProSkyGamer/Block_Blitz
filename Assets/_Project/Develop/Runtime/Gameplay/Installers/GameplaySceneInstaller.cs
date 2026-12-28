using System;
using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Infrastructure;
using Runtime.UI.Gameplay;
using Runtime.Utility.ConfigManagement;
using Runtime.Utility.Input;
using Zenject;

namespace Runtime.Gameplay.Installers
{
    public sealed class GameplaySceneInstaller : MonoInstaller
    {
        [InjectOptional] private GameplaySceneArgs _args;

        public override void InstallBindings()
        {
            if (_args == null)
            {
                _args = new GameplaySceneArgs();
                Container.BindInstance(_args);
            }

            GameType gameType = _args.GameType;
            Container.Bind<GameplayInputConfig>().FromResolveGetter<ConfigProviderService>(
                provider => provider.GetConfig<GameplayInputConfig>());
            Container.Bind<IInput>().To<KeyboardMouseInput>().AsSingle();
            Container.Bind<MinigameConfig>().FromResolveGetter<ConfigProviderService>(
                provider => provider.GetConfig<AllMinigamesConfigs>().GetMinigameConfigBy(gameType)).AsCached();

            MinigameFactory.InstallBindings(Container, gameType);
            Container.Bind<MinigameFactory>().AsSingle();
            Container.Bind<MinigameBase>().FromResolveGetter<MinigameFactory>(
                factory => factory.Create(gameType)).AsCached();
            Container.Bind<IDisposable>().To<MinigameBase>().FromResolve();

            InstallUI();
        }

        private void InstallUI()
        {
            Container.Bind<TileSpritesConfig>().FromResolveGetter<ConfigProviderService>(
                provider => provider.GetConfig<TileSpritesConfig>());
            Container.Bind<GameplayUIRoot>()
                .FromComponentInNewPrefabResource("UI/Gameplay/GameplayUIRoot")
                .AsSingle();
            Container.Bind<GameplayScreenView>()
                .FromComponentInNewPrefabResource("UI/Gameplay/GameplayScreenView")
                .UnderTransform(context => context.Container.Resolve<GameplayUIRoot>().HUDLayer)
                .AsSingle().NonLazy();

            Container.Bind<GameplayPresentersFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameplayScreenPresenter>().AsSingle();
        }
    }
}
