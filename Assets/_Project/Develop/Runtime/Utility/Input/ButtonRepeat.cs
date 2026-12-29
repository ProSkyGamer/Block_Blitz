using System;
using Runtime.Configs.Gameplay;

namespace Runtime.Utility.Input
{
    public struct ButtonRepeat
    {
        private double? _nextRepeat;

        public bool Poll(GameplayInputConfig.Binding binding, bool pressed, bool held, double now)
        {
            if (held == false || binding.EnableRepeat == false)
            {
                _nextRepeat = null;
                return pressed; // A quick tap can start and end in the same frame.
            }

            if (pressed)
            {
                _nextRepeat = now + Math.Max(0.000001, binding.InitialDelay);
                return true;
            }

            if (_nextRepeat.HasValue == false || now < _nextRepeat.Value)
                return false;

            // Keep the cadence across frames without replaying missed actions after a hitch.
            double interval = Math.Max(0.01, binding.RepeatInterval);
            double overdue = now - _nextRepeat.Value;
            _nextRepeat = now + interval - overdue % interval;
            return true;
        }
    }
}
