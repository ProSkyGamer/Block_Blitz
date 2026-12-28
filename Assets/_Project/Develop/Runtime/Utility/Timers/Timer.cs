#region

using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Utilities.Timers
{
    public class Timer : IReadonlyTimer
    {
        private readonly ReactiveEvent<int> _secondPassed = new();
        private readonly ReactiveEvent _finished = new();

        private readonly float _initialDuration;
        private int _previousSecond;

        public float Duration { get; private set; }
        public float TimeLeft => Duration - Elapsed;
        public float Elapsed { get; private set; }
        public bool IsEndless { get; }
        public bool IsRunning { get; private set; }
        public bool IsFinished => IsEndless == false && TimeLeft <= 0f;

        public IReadonlyEvent<int> SecondPassed => _secondPassed;
        public IReadonlyEvent Finished => _finished;

        public Timer(float duration, bool isEndless = false)
        {
            IsEndless = isEndless;
            _initialDuration = Duration = duration;
        }

        public void Start()
        {
            Duration = _initialDuration;
            Elapsed = 0f;
            _previousSecond = (int)System.Math.Ceiling(Duration);
            IsRunning = true;
        }

        public void Stop()
        {
            IsRunning = false;
        }

        public void AddTime(float seconds)
        {
            if (!IsRunning || IsEndless || seconds <= 0f)
                return;

            Duration += seconds;
            NotifySecondsChanged();
        }

        public void Tick(float deltaTime)
        {
            if (IsRunning == false)
                return;

            Elapsed += deltaTime;

            if (IsEndless)
                return;

            if (TimeLeft <= 0f)
            {
                Elapsed = Duration;
                IsRunning = false;
                _finished.Invoke();

                return;
            }

            NotifySecondsChanged();
        }

        private void NotifySecondsChanged()
        {
            int seconds = (int)System.Math.Ceiling(TimeLeft);
            if (_previousSecond != seconds)
            {
                _previousSecond = seconds;
                _secondPassed.Invoke(seconds);
            }
        }
    }
}
