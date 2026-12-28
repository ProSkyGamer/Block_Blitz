#region

using System;
using Runtime.Gameplay.Features.Minigames.Tetris.Results;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.Timers;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris
{
    public class TetrisMinigame : MinigameBase
    {
        private readonly TetrisBoard _board;
        private readonly TetrisController _controller;
        private readonly ITetrisResult _result;
        private readonly IDisposable _figureSettledSubscription;
        private readonly IDisposable _spawnBlockedSubscription;

        public IReadonlyVariable<long> Score { get; }

        public TetrisMinigame(
            TetrisBoard board,
            TetrisController controller,
            TetrisScoreSystem scoreSystem,
            ITetrisResult result,
            Timer timer)
            : base(timer)
        {
            _board = board;
            _controller = controller;
            Score = scoreSystem.Score;
            _result = result;

            _figureSettledSubscription = _controller.FigureSettled.Subscribe(() => Apply(_result.CheckAfterFigure(_board)));
            _spawnBlockedSubscription = _controller.SpawnBlocked.Subscribe(() => Apply(_result.CheckOnSpawnBlocked(_board)));
        }

        public override void Dispose()
        {
            _figureSettledSubscription?.Dispose();
            _spawnBlockedSubscription?.Dispose();
            base.Dispose();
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
