#region

using Runtime.Configs.Gameplay.Rules;
using Runtime.Gameplay.Features.Minigames.Board;
using Runtime.Gameplay.Features.Minigames.Board.Rules;
using Runtime.Utilities.Timers;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris.Rules
{
    public class LineTimeBonusRule : ILinesClearedRule
    {
        private readonly Timer _timer;
        private readonly LineTimeBonusRuleConfig _settings;

        public LineTimeBonusRule(Timer timer, LineTimeBonusRuleConfig settings)
        {
            _timer = timer;
            _settings = settings;
        }

        public void OnLinesCleared(FigureBoard board, int count)
        {
            _timer.AddTime((float)_settings.SecondsPerLine * count);
        }
    }
}