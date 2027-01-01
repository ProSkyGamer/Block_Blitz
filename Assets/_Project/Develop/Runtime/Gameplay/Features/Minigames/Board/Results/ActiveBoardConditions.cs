using System.Collections.Generic;
using System.Linq;
using Runtime.Configs.Gameplay;
using Runtime.Configs.Gameplay.Conditions;

namespace Runtime.Gameplay.Features.Minigames.Board.Results
{
    public class ActiveBoardConditions
    {
        public IReadOnlyList<WinConditionConfig> WinConditions { get; }
        public IReadOnlyList<LossConditionConfig> LossConditions { get; }

        public ActiveBoardConditions(BoardConfig config, BoardSettingsConfig settings, bool hasRewards)
        {
            GridConfig grid = config.GridConfig;
            LossConditions = config.LossConditions.Where(loss => loss != null && (loss switch
            {
                TimerEndedLossConditionConfig => settings.IsEndlessTime == false,
                ForbiddenTilesLossConditionConfig forbidden => grid.ForbiddenTiles.Count > forbidden.ForbiddenLimit,
                _ => true
            })).ToArray();

            bool losesOnTimeout = LossConditions.Any(loss => loss is TimerEndedLossConditionConfig);
            WinConditions = config.WinConditions.Where(win => win != null && (win switch
            {
                TimerEndedWinConditionConfig => settings.IsEndlessTime == false && losesOnTimeout == false,
                RequiredTilesWinConditionConfig => grid.RequiredTiles.Count > 0,
                LinesClearedWinConditionConfig => settings.IsDeletingLines,
                ScoreAchievedWinConditionConfig => hasRewards,
                _ => true
            })).ToArray();
        }
    }
}
