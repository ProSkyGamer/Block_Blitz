using System;
using System.Collections.Generic;
using Runtime.Utilities.Timers;

namespace Runtime.Gameplay.Features.Minigames.Tetris.Rules
{
    public static class BoardRuleFactory
    {
        public static List<IBoardRule> CreateRules(
            TetrisSettings settings, TetrisFiguresConfig figures, Timer timer)
        {
            List<IBoardRule> rules = new();
            HashSet<BoardRuleConfig> seen = new();
            foreach (BoardRuleConfig config in settings.BoardRules)
            {
                if (config == null || !seen.Add(config))
                    continue;

                rules.Add(config switch
                {
                    RandomStartingRowsRuleConfig rows => new RandomStartingRowsRule(rows, figures),
                    ShrinkOnColorMatchRuleConfig shrink => new ShrinkOnColorMatchRule(shrink),
                    LineTimeBonusRuleConfig bonus => new LineTimeBonusRule(timer, bonus),
                    _ => throw new NotSupportedException($"Unsupported board rule config: {config.GetType().Name}")
                });
            }

            return rules;
        }
    }
}
