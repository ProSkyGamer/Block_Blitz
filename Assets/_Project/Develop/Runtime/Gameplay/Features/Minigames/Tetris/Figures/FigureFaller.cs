#region

using System;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.Timers;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris.Figures
{
    public class FigureFaller : IDisposable
    {
        private readonly TetrisBoard _board;
        private readonly TetrisSettings _settings;
        private readonly Timer _stepTimer;
        private readonly Timer _lockTimer;
        private readonly ReactiveEvent _landed = new();

        private readonly IDisposable _stepSubscription;

        public IReadonlyEvent Landed => _landed;

        public FigureFaller(TetrisBoard board, TetrisSettings settings)
        {
            _board = board;
            _settings = settings;
            _stepTimer = new Timer(settings.StepDelay);
            _lockTimer = new Timer(settings.LockDelay);
            _stepSubscription = _stepTimer.Finished.Subscribe(OnStepTimerFinished);
        }

        public void Restart()
        {
            _stepTimer.Start();
            _lockTimer.Start();
        }

        public void Tick(float deltaTime)
        {
            _lockTimer.Tick(deltaTime);

            if (_settings.IsFallingDown)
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

            if (_settings.IsHasLockDelay == false || _lockTimer.IsFinished)
                _landed.Invoke();
        }

        public void Dispose()
        {
            _stepSubscription?.Dispose();
        }
    }
}