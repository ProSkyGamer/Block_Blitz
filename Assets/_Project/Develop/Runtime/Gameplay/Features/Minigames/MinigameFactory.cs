using System;
using System.Collections.Generic;
using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Grid;
using Runtime.Gameplay.Features.Minigames.Tetrika;
using Runtime.Gameplay.Features.Minigames.Tetris;
using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using Runtime.Gameplay.Features.Minigames.Tetris.Results;
using Runtime.Gameplay.Features.Minigames.Tetris.Rules;
using Runtime.Utilities.Timers;
using Zenject;

namespace Runtime.Gameplay.Features.Minigames
{
    public sealed class MinigameFactory : IFactory<GameType, MinigameBase>
    {
        private readonly DiContainer _container;

        public MinigameFactory(DiContainer container)
        {
            _container = container;
        }

        public static void InstallBindings(DiContainer container, GameType gameType)
        {
            switch (gameType)
            {
                case GameType.Tetris:
                case GameType.Tetrika:
                case GameType.TetrikaShrink:
                    InstallTetrisBindings(container, gameType);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(gameType), gameType, "Unsupported minigame");
            }
        }

        public MinigameBase Create(GameType gameType)
        {
            return _container.ResolveId<MinigameBase>(gameType);
        }

        private static void InstallTetrisBindings(DiContainer container, GameType gameType)
        {
            container.Bind<MinigameBase>().WithId(gameType).To<TetrisMinigame>().AsSingle();
            container.Bind<TetrisConfig>().FromResolveGetter<MinigameConfig>(config => (TetrisConfig)config);
            container.Bind<GridConfig>().FromResolveGetter<TetrisConfig>(config => config.GridConfig);
            container.Bind<TetrisSettings>().FromResolveGetter<TetrisConfig>(config => config.Settings);
            container.Bind<TetrisFiguresConfig>().FromResolveGetter<TetrisConfig>(config => config.FiguresConfig);
            container.Bind<TilesGrid>().AsSingle();
            container.Bind<TetrisBoard>().AsSingle();
            if (gameType == GameType.Tetris)
                container.Bind<IFigureProvider>().To<RandomFigureProvider>().AsSingle();
            else
                container.Bind<IFigureProvider>().To<TetrikaFigureProvider>().AsSingle().WithArguments(gameType);
            container.Bind<FigureSpawner>().AsSingle();
            container.BindInterfacesAndSelfTo<FigureFaller>().AsSingle();
            container.BindInterfacesAndSelfTo<GhostFigure>().AsSingle().NonLazy();
            container.BindInterfacesAndSelfTo<TetrisController>().AsSingle().WithArguments(gameType);
            container.Bind<TetrisScoring>().FromResolveGetter<TetrisSettings>(settings => settings.Scoring);
            container.BindInterfacesAndSelfTo<TetrisScoreSystem>().AsSingle();
            container.Bind<ITetrisResult>().To<TetrisResult>().AsSingle();
            container.Bind<Timer>().FromResolveGetter<TetrisSettings>(
                settings => new Timer(settings.MaxGameTime, settings.IsEndlessTime)).AsCached();
            if (gameType != GameType.Tetris)
            {
                container.Bind<List<IBoardRule>>().FromMethod(context => new List<IBoardRule>
                {
                    new TetrikaMergeRule(context.Container.Resolve<TetrisFiguresConfig>(), gameType)
                }).AsCached();
                return;
            }

            container.Bind<List<IBoardRule>>().FromMethod(context => BoardRuleFactory.CreateRules(
                context.Container.Resolve<TetrisSettings>(),
                context.Container.Resolve<TetrisFiguresConfig>(),
                context.Container.Resolve<Timer>())).AsCached();
        }
    }
}
