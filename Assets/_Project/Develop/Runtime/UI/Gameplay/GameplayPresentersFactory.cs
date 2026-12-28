using Runtime.Gameplay.Features.Grid;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Features.Minigames.Tetris;
using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using Runtime.Gameplay.Features.Tiles;
using Runtime.UI.CommonView;

namespace Runtime.UI.Gameplay
{
    public class GameplayPresentersFactory
    {
        private readonly TilesGrid _grid;
        private readonly TetrisBoard _board;
        private readonly TetrisController _controller;
        private readonly TetrisScoreSystem _scoreSystem;
        private readonly FigureSpawner _spawner;
        private readonly MinigameBase _minigame;
        private readonly TileSpritesConfig _sprites;

        public GameplayPresentersFactory(
            TilesGrid grid,
            TetrisBoard board,
            TetrisController controller,
            TetrisScoreSystem scoreSystem,
            FigureSpawner spawner,
            MinigameBase minigame,
            TileSpritesConfig sprites)
        {
            _grid = grid;
            _board = board;
            _controller = controller;
            _scoreSystem = scoreSystem;
            _spawner = spawner;
            _minigame = minigame;
            _sprites = sprites;
        }

        public DoubleTextPresenter<long> CreateScorePresenter(DoubleTextView view)
        {
            return new DoubleTextPresenter<long>(view, _scoreSystem.Score, "SCORE");
        }

        public GridDisplayPresenter<ITile> CreateBoardPresenter(GridDisplayView view)
        {
            return new GridDisplayPresenter<ITile>(view, _grid, _board.TilesChanged, _sprites.GetSprite);
        }

        public TimerPresenter CreateTimerPresenter(TimerView view)
        {
            return new TimerPresenter(view, _minigame.Timer, _minigame.Started);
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
