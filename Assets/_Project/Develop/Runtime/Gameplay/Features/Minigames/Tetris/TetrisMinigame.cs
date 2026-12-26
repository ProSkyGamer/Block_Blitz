#region

using Runtime.Gameplay.Features.Minigames.Tetris.Results;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris
{
    public class TetrisMinigame : MinigameBase
    {
        private readonly TetrisBoard _board;
        private readonly TetrisController _controller;
        private readonly ITetrisResult _result;

        public TetrisMinigame(
            TetrisBoard board,
            TetrisController controller,
            ITetrisResult result,
            TetrisSettings settings)
            : base(settings.MaxGameTime, settings.IsEndlessTime)
        {
            _board = board;
            _controller = controller;
            _result = result;

            _controller.FigureSettled.Subscribe(() => Apply(_result.CheckAfterFigure(_board)));
            _controller.SpawnBlocked.Subscribe(() => Apply(_result.CheckOnSpawnBlocked(_board)));
        }

        protected override void OnStart()
        {
            _controller.Start();
        }

        protected override void OnTick(float deltaTime)
        {
            _controller.Tick(deltaTime);
        }

        protected override void OnEnd()
        {
            _controller.Stop();
        }

        protected override bool HasWon()
        {
            return _result.IsWinOnTimeOut(_board);
        }

        private void Apply(GameOverReason? reason)
        {
            if (reason.HasValue)
                EndGame(reason.Value);
        }
    }
}