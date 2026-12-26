#region

using Runtime.Utilities.Reactive;
using Runtime.Utilities.Timers;

#endregion

namespace Runtime.Gameplay.Features.Minigames
{
    public abstract class MinigameBase
    {
        private readonly Timer _timer;

        private readonly ReactiveEvent _started = new();
        private readonly ReactiveEvent<GameOverReason, int> _finished = new();

        public IReadonlyEvent Started => _started;
        public IReadonlyEvent<GameOverReason, int> Finished => _finished;
        public IReadonlyTimer Timer => _timer;
        public bool IsRunning { get; private set; }

        protected MinigameBase(float maxGameTime, bool isEndlessTime)
        {
            _timer = new Timer(maxGameTime, isEndlessTime);
            _timer.Finished.Subscribe(OnTimeOut);
        }

        public void StartGame()
        {
            _timer.Start();
            IsRunning = true;

            _started.Invoke();
            OnStart();
        }

        public void Tick(float deltaTime)
        {
            if (IsRunning == false)
                return;

            _timer.Tick(deltaTime);

            if (IsRunning)
                OnTick(deltaTime);
        }

        protected void EndGame(GameOverReason reason)
        {
            if (IsRunning == false)
                return;

            IsRunning = false;
            _timer.Stop();
            OnEnd();
            _finished.Invoke(reason, (int)_timer.Elapsed);
        }

        private void OnTimeOut()
        {
            EndGame(HasWon() ? GameOverReason.Win : GameOverReason.TimeOut);
        }

        protected abstract void OnStart();
        protected abstract void OnTick(float deltaTime);
        protected abstract void OnEnd();

        protected abstract bool HasWon();
    }
}