using System;
using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Grid;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Features.Minigames.Tetris;
using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using Runtime.Gameplay.Features.Minigames.Tetris.Results;
using Runtime.Gameplay.Infrastructure;
using Runtime.UI.Gameplay;
using Runtime.Utility.ConfigManagement;
using Zenject;

namespace Runtime.Gameplay.Installers
{
    public sealed class GameplaySceneInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInstance(new GameplaySceneArgs(GameType.Tetris)).IfNotBound();
            Container.Bind<MinigameConfig>().FromMethod(context =>
            {
                GameType gameType = context.Container.Resolve<GameplaySceneArgs>().GameType;
                return context.Container.Resolve<ConfigProviderService>()
                    .GetConfig<AllMinigamesConfigs>().GetMinigameConfigBy(gameType);
            }).AsSingle();
            Container.Bind<MinigameFactory>().AsSingle();
            Container.Bind<MinigameBase>().FromMethod(context =>
            {
                MinigameConfig config = context.Container.Resolve<MinigameConfig>();
                return context.Container.Resolve<MinigameFactory>().Create(config.GameType);
            }).AsSingle();
            Container.Bind<IDisposable>().To<MinigameBase>().FromResolve();

            InstallTetrisDependencies();
            InstallUI();
        }

        private void InstallTetrisDependencies()
        {
            Container.Bind<TetrisConfig>().FromResolveGetter<MinigameConfig>(config => (TetrisConfig)config);
            Container.Bind<GridConfig>().FromResolveGetter<TetrisConfig>(config => config.GridConfig);
            Container.Bind<TetrisSettings>().FromResolveGetter<TetrisConfig>(config => config.Settings);
            Container.Bind<TetrisFiguresConfig>().FromResolveGetter<TetrisConfig>(config => config.FiguresConfig);
            Container.Bind<TilesGrid>().AsSingle();
            Container.Bind<TetrisBoard>().AsSingle();
            Container.Bind<IFigureProvider>().To<RandomFigureProvider>().AsSingle();
            Container.Bind<FigureSpawner>().AsSingle();
            Container.BindInterfacesAndSelfTo<FigureFaller>().AsSingle();
            Container.BindInterfacesAndSelfTo<GhostFigure>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<TetrisController>().AsSingle();
            Container.Bind<ITetrisResult>().To<TetrisResult>().AsSingle();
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
