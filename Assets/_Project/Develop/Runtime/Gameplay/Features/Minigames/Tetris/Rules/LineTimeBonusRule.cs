using Runtime.Utilities.Timers;

namespace Runtime.Gameplay.Features.Minigames.Tetris.Rules
{
    public sealed class LineTimeBonusRule : ILinesClearedRule
    {
        private readonly Timer _timer;
        private readonly LineTimeBonusRuleConfig _settings;

        public LineTimeBonusRule(Timer timer, LineTimeBonusRuleConfig settings)
        {
            _timer = timer;
            _settings = settings;
        }

        public void OnLinesCleared(TetrisBoard board, int count)
        {
            _timer.AddTime((float)_settings.SecondsPerLine * count);
        }
    }
}
