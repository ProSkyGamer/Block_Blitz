#region

using System;
using System.Linq;
using Runtime.Configs.Gameplay.Conditions;
using Runtime.Gameplay.Features.Minigames.Board.Results;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.Timers;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Board
{
    public class BoardMinigame : MinigameBase
    {
        private readonly BoardController _controller;

        private readonly IDisposable _figureSettledSubscription;
        private readonly IDisposable _spawnBlockedSubscription;
        private readonly IDisposable _softDropSubscription;

        public IReadonlyVariable<int> Score { get; }

        public BoardMinigame(
            ActiveBoardConditions conditions,
            BoardController controller,
            IGameResult result,
            Timer gameTimer,
            BoardScoreSystem scoreSystem = null)
            : base(gameTimer, result)
        {
            _controller = controller;
            Score = scoreSystem?.Score;

            _figureSettledSubscription = _controller.FigureSettled.Subscribe(CheckConditions);
            _spawnBlockedSubscription = _controller.SpawnBlocked.Subscribe(OnSpawnBlocked);

            if (scoreSystem != null && controller.DropOnly == false &&
                conditions.WinConditions.Any(condition => condition is ScoreAchievedWinConditionConfig))
                _softDropSubscription = _controller.SoftDropped.Subscribe(CheckConditions);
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

        private void OnSpawnBlocked()
        {
            EndGame(GameOverReason.Failed);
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
