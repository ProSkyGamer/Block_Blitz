#region

using System;
using Runtime.Configs.Gameplay;
using Runtime.Configs.Gameplay.Conditions;
using Runtime.Gameplay.Features.Grid;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Features.Minigames.Board;
using Runtime.Gameplay.Features.Minigames.Board.Figures;
using Runtime.Gameplay.Features.Tiles;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.UI.Gameplay.Conditions;
using Runtime.UI.Gameplay.Controls;
using Runtime.UI.Gameplay.Screen;
using Runtime.UI.Gameplay.Tiles;
using Runtime.Utility.Conditions;

#endregion

namespace Runtime.UI.Gameplay
{
    public class GameplayPresentersFactory
    {
        private readonly TilesGrid _grid;
        private readonly GridConfig _gridConfig;
        private readonly FigureBoard _board;
        private readonly BoardController _controller;
        private readonly BoardScoreSystem _scoreSystem;
        private readonly FigureSpawner _spawner;
        private readonly MinigameBase _minigame;
        private readonly TileSpritesConfig _sprites;

        public GameplayPresentersFactory(
            TilesGrid grid,
            GridConfig gridConfig,
            FigureBoard board,
            BoardController controller,
            FigureSpawner spawner,
            MinigameBase minigame,
            TileSpritesConfig sprites,
            BoardScoreSystem scoreSystem = null)
        {
            _grid = grid;
            _gridConfig = gridConfig;
            _board = board;
            _controller = controller;
            _scoreSystem = scoreSystem;
            _spawner = spawner;
            _minigame = minigame;
            _sprites = sprites;
        }

        public IPresenter CreateWinConditionPresenter(ConditionRowView view, WinConditionConfig config, IReactiveCondition<int> condition)
        {
            string label = config switch
            {
                RequiredTilesWinConditionConfig => "Required tiles",
                ScoreAchievedWinConditionConfig => "Score",
                LinesClearedWinConditionConfig => "Clear rows",
                TimerEndedWinConditionConfig => "Survive",
                _ => throw new NotSupportedException($"Unsupported win condition {config.GetType().Name}")
            };

            return new ConditionPresenter(view, condition, label, ConditionRowState.Succeeded,
                config is TimerEndedWinConditionConfig);
        }

        public IPresenter CreateLossConditionPresenter(ConditionRowView view, LossConditionConfig config, IReactiveCondition<int> condition)
        {
            string label = config switch
            {
                ForbiddenTilesLossConditionConfig => "Forbidden tiles",
                TimerEndedLossConditionConfig => "Time limit",
                _ => throw new NotSupportedException($"Unsupported loss condition {config.GetType().Name}")
            };

            return new ConditionPresenter(view, condition, label, ConditionRowState.Failed,
                config is TimerEndedLossConditionConfig);
        }

        public TileCountPresenter CreateTileCountPresenter(IconTextView view, bool required)
        {
            return new TileCountPresenter(view, _board, required);
        }

        public DoubleTextPresenter<int> CreateScorePresenter(DoubleTextView view)
        {
            return new ScorePresenter(view, _scoreSystem.Score);
        }

        public GridDisplayPresenter<ITile> CreateBoardPresenter(GridDisplayView view)
        {
            return new GridDisplayPresenter<ITile>(view, _grid, _board.TilesChanged, _sprites.GetSprite);
        }

        public TilesPresenter CreateTilesPresenter(GridDisplayView view, bool required, bool forbidden)
        {
            return new TilesPresenter(view, _gridConfig, required, forbidden);
        }

        public TimerPresenter CreateTimerPresenter(TimerView view)
        {
            return new TimerPresenter(view, _minigame.GameTimer, _minigame.Started);
        }

        public NextFigurePresenter CreateNextFigurePresenter(GridView view)
        {
            return new NextFigurePresenter(view, _spawner, _sprites);
        }

        public TetrisControlsPresenter CreateControlsPresenter(TetrisControlsView view)
        {
            return new TetrisControlsPresenter(view, _controller);
        }
    }
}
