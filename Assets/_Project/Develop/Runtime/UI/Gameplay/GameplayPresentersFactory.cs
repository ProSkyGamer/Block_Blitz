#region

using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Grid;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Features.Minigames.Board;
using Runtime.Gameplay.Features.Minigames.Board.Figures;
using Runtime.Gameplay.Features.Tiles;
using Runtime.UI.CommonView;

#endregion

namespace Runtime.UI.Gameplay
{
    public class GameplayPresentersFactory
    {
        private readonly TilesGrid _grid;
        private readonly FigureBoard _board;
        private readonly BoardController _controller;
        private readonly BoardScoreSystem _scoreSystem;
        private readonly BoardSettingsConfig _settings;
        private readonly FigureSpawner _spawner;
        private readonly MinigameBase _minigame;
        private readonly TileSpritesConfig _sprites;

        public GameplayPresentersFactory(
            TilesGrid grid,
            FigureBoard board,
            BoardController controller,
            FigureSpawner spawner,
            MinigameBase minigame,
            TileSpritesConfig sprites,
            BoardSettingsConfig settings,
            BoardScoreSystem scoreSystem = null)
        {
            _grid = grid;
            _board = board;
            _controller = controller;
            _scoreSystem = scoreSystem;
            _settings = settings;
            _spawner = spawner;
            _minigame = minigame;
            _sprites = sprites;
        }

        public bool HasScore => _scoreSystem != null;
        public bool HasCountdown => _minigame.GameTimer.IsEndless == false;

        public DoubleTextPresenter<int> CreateScorePresenter(DoubleTextView view)
        {
            return new ScorePresenter(view, _scoreSystem.Score, _settings.TargetScore);
        }

        public GridDisplayPresenter<ITile> CreateBoardPresenter(GridDisplayView view)
        {
            return new GridDisplayPresenter<ITile>(view, _grid, _board.TilesChanged, _sprites.GetSprite);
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