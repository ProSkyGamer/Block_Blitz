using Runtime.Utilities.Timers;
using Runtime.Utility.Conditions;

namespace Runtime.Gameplay.Features.Minigames.Board.Results
{
    public class TimerEndedCondition : ReactiveCompositeCondition<int>
    {
        public TimerEndedCondition(IReadonlyTimer timer)
            : base(new FuncCondition(() => timer.IsFinished), timer.SecondsLeft, 0)
        {
        }
    }
}
