using System;
using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Infrastructure;
using Runtime.UI;
using Runtime.UI.Core;
using Runtime.UI.Gameplay;
using Runtime.UI.Gameplay.Popups;
using Runtime.UI.Gameplay.Screen;
using Runtime.Utility.ConfigManagement;
using Runtime.Utility.Input;
using Zenject;

namespace Runtime.Gameplay.Installers
{
    public class GameplaySceneInstaller : MonoInstaller
    {
        [Inject] private ConfigProviderService _configs;
        [InjectOptional] private GameplaySceneArgs _args;

        public override void InstallBindings()
        {
            if (_args == null)
            {
                _args = new GameplaySceneArgs();
                Container.BindInstance(_args);
            }

            GameType gameType = _args.GameType;
            Container.BindInstance(_configs.GetConfig<GameplayInputConfig>());
            Container.Bind<IInput>().To<KeyboardMouseInput>().AsSingle();

            MinigameConfig config = _configs.GetConfig<AllMinigamesConfig>().GetMinigameConfigBy(gameType);
            MinigameFactory minigameFactory = new(Container);
            minigameFactory.InstallBindings(config);
            Container.BindInstance(minigameFactory);
            Container.Bind<MinigameBase>().FromResolveGetter<MinigameFactory>(
                factory => factory.Create(gameType)).AsCached();
            Container.Bind<IDisposable>().To<MinigameBase>().FromResolve();

            InstallUI();
        }

        private void InstallUI()
        {
            Container.BindInstance(_configs.GetConfig<TileSpritesConfig>());
            Container.Bind<GameplayUIRoot>()
                .FromComponentInNewPrefabResource("UI/Gameplay/GameplayUIRoot")
                .AsSingle();
            Container.Bind<GameplayScreenView>()
                .FromComponentInNewPrefabResource("UI/Gameplay/GameplayScreenView")
                .UnderTransform(context => context.Container.Resolve<GameplayUIRoot>().HUDLayer)
                .AsSingle().NonLazy();

            Container.Bind<ViewFactory>().AsSingle();
            Container.Bind<ProjectPresentersFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameplayPopupService>().AsSingle();
            Container.Bind<GameplayPresentersFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameplayScreenPresenter>().AsSingle();
        }
    }
}
