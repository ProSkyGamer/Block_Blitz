#region

using System;
using Runtime.Gameplay.Features.Minigames.Board.Results;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.Timers;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Board
{
    public class BoardMinigame : MinigameBase
    {
        private readonly FigureBoard _board;
        private readonly BoardController _controller;
        private readonly IGameResult _result;

        private readonly IDisposable _figureSettledSubscription;
        private readonly IDisposable _spawnBlockedSubscription;
        private readonly IDisposable _softDropSubscription;

        public IReadonlyVariable<int> Score { get; }

        public BoardMinigame(
            FigureBoard board,
            BoardController controller,
            IGameResult result,
            Timer gameTimer,
            BoardScoreSystem scoreSystem = null)
            : base(gameTimer)
        {
            _board = board;
            _controller = controller;
            Score = scoreSystem?.Score;
            _result = result;

            _figureSettledSubscription = _controller.FigureSettled.Subscribe(OnFigureSettled);
            _spawnBlockedSubscription = _controller.SpawnBlocked.Subscribe(OnSpawnBlocked);

            if (scoreSystem != null && controller.DropOnly == false)
                _softDropSubscription = _controller.SoftDropped.Subscribe(OnSoftDropped);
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

        private void OnSoftDropped()
        {
            if (_result.HasReachedTarget())
                EndGame(GameOverReason.Win);
        }

        private void OnFigureSettled()
        {
            EndIfFinished(_result.CheckAfterFigure(_board));
        }

        private void OnSpawnBlocked()
        {
            EndIfFinished(_result.CheckOnSpawnBlocked(_board));
        }

        private void EndIfFinished(GameOverReason? reason)
        {
            if (reason.HasValue)
                EndGame(reason.Value);
        }

        public override void Dispose()
        {
            _figureSettledSubscription?.Dispose();
            _spawnBlockedSubscription?.Dispose();
            _softDropSubscription?.Dispose();

            base.Dispose();
        }
    }
}