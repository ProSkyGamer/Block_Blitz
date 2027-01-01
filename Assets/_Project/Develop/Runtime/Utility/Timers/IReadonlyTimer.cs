#region

using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Utilities.Timers
{
    public interface IReadonlyTimer
    {
        public float Duration { get; }
        public float TimeLeft { get; }
        public float Elapsed { get; }
        public bool IsRunning { get; }
        public bool IsFinished { get; }
        public bool IsEndless { get; }
        public IReadonlyVariable<int> SecondsLeft { get; }

        public IReadonlyEvent<int> SecondPassed { get; }
        public IReadonlyEvent Finished { get; }
    }
}
