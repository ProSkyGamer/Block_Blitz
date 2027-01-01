using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Grid;
using Runtime.Gameplay.Features.Minigames.Board;
using Runtime.Gameplay.Features.Minigames.Board.Figures;
using Runtime.Gameplay.Features.Minigames.Board.Results;
using Runtime.Gameplay.Features.Minigames.Board.Rules;
using Runtime.Gameplay.Features.Minigames.Tetrika;
using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using Runtime.Gameplay.Features.Minigames.Tetris.Rules;
using Runtime.Utilities.Timers;
using Zenject;

namespace Runtime.Gameplay.Features.Minigames
{
    public class MinigameFactory : IFactory<GameType, MinigameBase>
    {
        private readonly DiContainer _container;

        public MinigameFactory(DiContainer container)
        {
            _container = container;
        }

        public void InstallBindings(MinigameConfig config)
        {
            _container.BindInstance(config);
            switch (config)
            {
                case TetrisConfig tetris:
                    InstallTetris(tetris);
                    break;
                case TetrikaConfig tetrika:
                    InstallTetrika(tetrika);
                    break;
                default:
                    throw new NotSupportedException($"Unsupported minigame config {config.GetType().Name}");
            }
        }

        public MinigameBase Create(GameType gameType)
        {
            return _container.ResolveId<MinigameBase>(gameType);
        }

        private void InstallTetris(TetrisConfig config)
        {
            TetrisSettingsConfig settings = config.Settings;
            Timer timer = new(settings.MaxGameTime, settings.IsEndlessTime);
            List<IBoardRule> rules = settings.BoardRules.Count == 0
                ? new List<IBoardRule>()
                : new BoardRuleFactory().CreateRules(settings, config.FiguresConfig, timer);

            _container.BindInstance(config);
            _container.BindInstance(settings);
            _container.Bind<IFigureProvider>().To<RandomFigureProvider>().AsSingle();

            if (settings.IsFallingDown)
            {
                float? lockDelay = settings.IsHasLockDelay ? settings.LockDelay : null;
                _container.BindInterfacesAndSelfTo<FigureFaller>()
                    .FromMethod(context => new FigureFaller(context.Container.Resolve<FigureBoard>(), settings.StepDelay, lockDelay))
                    .AsSingle();
            }

            InstallBoard(config, settings, timer, rules, rules.Any(rule => rule is ShrinkOnColorMatchRule));
        }

        private void InstallTetrika(TetrikaConfig config)
        {
            TetrikaSettingsConfig settings = config.Settings;
            Timer timer = new(settings.MaxGameTime, settings.IsEndlessTime);
            List<IBoardRule> rules = new()
            {
                config.GameType == GameType.TetrikaShrink
                    ? new ShrinkOnColorMatchRule(1, settleAfterShrink: true)
                    : new TetrikaMergeRule(config.FiguresConfig)
            };

            _container.BindInstance(config);
            _container.BindInstance(settings);
            _container.Bind<IFigureProvider>().To<TetrikaFigureProvider>().AsSingle().WithArguments(config.GameType);
            InstallBoard(config, settings, timer, rules, canCombine: true);
        }

        private void InstallBoard(
            BoardConfig config,
            BoardSettingsConfig settings,
            Timer timer,
            List<IBoardRule> rules,
            bool canCombine)
        {
            _container.Bind<MinigameBase>().WithId(config.GameType).To<BoardMinigame>().AsSingle();
            _container.BindInstance(config.GridConfig);
            _container.BindInstance(config.FiguresConfig);
            _container.BindInstance(settings);
            _container.BindInstance(timer);
            _container.BindInstance(rules);
            _container.Bind<TilesGrid>().AsSingle();
            _container.Bind<FigureBoard>().AsSingle();
            _container.Bind<FigureSpawner>().AsSingle();
            _container.BindInterfacesAndSelfTo<BoardController>().AsSingle();
            bool hasRewards = settings.Scoring.HasRewards(settings, canCombine);
            ActiveBoardConditions conditions = new(config, settings, hasRewards);
            _container.BindInstance(conditions);
            _container.Bind<BoardConditionSet>().FromMethod(_ => CreateConditions(conditions)).AsSingle();
            _container.Bind<IDisposable>().To<BoardConditionSet>().FromResolve();
            _container.Bind<IGameResult>().FromResolveGetter<BoardConditionSet>(set => set.CreateResult()).AsSingle();

            if (settings.IsShowingGhost)
                _container.BindInterfacesAndSelfTo<GhostFigure>().AsSingle().NonLazy();

            if (hasRewards)
            {
                _container.BindInstance(settings.Scoring);
                _container.BindInterfacesAndSelfTo<BoardScoreSystem>().AsSingle();
            }
        }

        private BoardConditionSet CreateConditions(ActiveBoardConditions conditions)
        {
            WinConditionFactory wins = conditions.WinConditions.Count > 0
                ? _container.Instantiate<WinConditionFactory>() : null;
            LossConditionFactory losses = conditions.LossConditions.Count > 0
                ? _container.Instantiate<LossConditionFactory>() : null;
            return new BoardConditionSet(conditions, wins, losses);
        }
    }
}
