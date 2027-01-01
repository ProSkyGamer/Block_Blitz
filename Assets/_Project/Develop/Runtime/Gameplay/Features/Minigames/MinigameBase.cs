#region

using System;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.Timers;

#endregion

namespace Runtime.Gameplay.Features.Minigames
{
    public abstract class MinigameBase : IDisposable
    {
        private readonly ReactiveEvent _started = new();
        private readonly ReactiveEvent<GameOverReason, int> _finished = new();

        private readonly Timer _gameTimer;
        private readonly IGameResult _result;
        private readonly IDisposable _timeoutSubscription;

        public IReadonlyEvent Started => _started;
        public IReadonlyEvent<GameOverReason, int> Finished => _finished;
        public IReadonlyTimer GameTimer => _gameTimer;
        public bool IsRunning { get; private set; }

        protected MinigameBase(Timer gameTimer, IGameResult result)
        {
            _gameTimer = gameTimer;
            _result = result;
            if (_gameTimer.IsEndless == false)
                _timeoutSubscription = _gameTimer.Finished.Subscribe(OnTimeOut);
        }

        public void StartGame()
        {
            _gameTimer.Start();
            IsRunning = true;

            _started.Invoke();
            OnStart();
            CheckConditions();
        }

        public void Tick(float deltaTime)
        {
            if (IsRunning == false)
                return;

            _gameTimer.Tick(deltaTime);

            if (IsRunning)
                OnTick(deltaTime);
        }

        protected void EndGame(GameOverReason reason)
        {
            if (IsRunning == false)
                return;

            IsRunning = false;
            _gameTimer.Stop();
            OnEnd();
            _finished.Invoke(reason, (int)_gameTimer.Elapsed);
        }

        protected void CheckConditions()
        {
            CheckConditions(GameOverReason.Failed);
        }

        private void CheckConditions(GameOverReason lossReason)
        {
            if (IsRunning == false)
                return;

            if (_result.IsLost())
                EndGame(lossReason);
            else if (_result.IsWon())
                EndGame(GameOverReason.Win);
        }

        private void OnTimeOut()
        {
            CheckConditions(GameOverReason.TimeOut);
        }

        protected abstract void OnStart();
        protected abstract void OnTick(float deltaTime);
        protected abstract void OnEnd();

        public virtual void Dispose()
        {
            _timeoutSubscription?.Dispose();
        }
    }
}
