#region

using System;
using System.Collections.Generic;
using Runtime.Configs.Gameplay;
using Runtime.Configs.Gameplay.Rules;
using Runtime.Gameplay.Features.Minigames.Board.Rules;
using Runtime.Utilities.Timers;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris.Rules
{
    public class BoardRuleFactory
    {
        public List<IBoardRule> CreateRules(
            TetrisSettingsConfig settings, FiguresConfig figures, Timer timer)
        {
            List<IBoardRule> rules = new();
            HashSet<BoardRuleConfig> seen = new();

            foreach (BoardRuleConfig config in settings.BoardRules)
            {
                if (config == null || seen.Add(config) == false)
                    continue;

                if (config is LineTimeBonusRuleConfig bonusConfig &&
                    (settings.IsDeletingLines == false || timer.IsEndless || bonusConfig.SecondsPerLine <= 0))
                    continue;

                if (config is RandomStartingRowsRuleConfig rowsConfig &&
                    (rowsConfig.TotalBlocks <= 0 || rowsConfig.BottomRowCount <= 0))
                    continue;

                rules.Add(config switch
                {
                    RandomStartingRowsRuleConfig rows => new RandomStartingRowsRule(rows, figures),
                    ShrinkOnColorMatchRuleConfig shrink => new ShrinkOnColorMatchRule(shrink.TargetBlockCount),
                    LineTimeBonusRuleConfig bonus => new LineTimeBonusRule(timer, bonus),
                    var _ => throw new NotSupportedException($"Unsupported board rule config: {config.GetType().Name}")
                });
            }

            return rules;
        }
    }
}