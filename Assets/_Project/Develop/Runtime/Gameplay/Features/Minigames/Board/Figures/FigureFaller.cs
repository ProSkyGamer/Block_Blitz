#region

using System;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.Timers;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Board.Figures
{
    public class FigureFaller : IDisposable
    {
        private readonly ReactiveEvent _landed = new();

        private readonly FigureBoard _board;
        private readonly Timer _stepTimer;
        private readonly Timer _lockTimer;

        private readonly IDisposable _stepTimerSubscription;

        public IReadonlyEvent Landed => _landed;

        public FigureFaller(FigureBoard board, float stepDelay, float? lockDelay)
        {
            _board = board;
            _stepTimer = new Timer(stepDelay);
            _lockTimer = lockDelay.HasValue ? new Timer(lockDelay.Value) : null;
            _stepTimerSubscription = _stepTimer.Finished.Subscribe(OnStepTimerFinished);
        }

        public void Restart()
        {
            _stepTimer.Start();
            _lockTimer?.Start();
        }

        public void Tick(float deltaTime)
        {
            _lockTimer?.Tick(deltaTime);
            _stepTimer.Tick(deltaTime);
        }

        private void OnStepTimerFinished()
        {
            Step();
        }

        public void Step()
        {
            _stepTimer.Start();

            if (_board.TryMove(Vector2Int.down))
                return;

            if (_lockTimer == null || _lockTimer.IsFinished)
                _landed.Invoke();
        }

        public void Dispose()
        {
            _stepTimerSubscription?.Dispose();
        }
    }
}