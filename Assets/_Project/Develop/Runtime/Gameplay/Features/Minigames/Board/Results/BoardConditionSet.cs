using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Configs.Gameplay.Conditions;
using Runtime.Utility.Conditions;

namespace Runtime.Gameplay.Features.Minigames.Board.Results
{
    public class BoardConditionSet : IDisposable
    {
        public IReadOnlyList<(WinConditionConfig Config, IReactiveCondition<int> Condition)> WinConditions { get; }
        public IReadOnlyList<(LossConditionConfig Config, IReactiveCondition<int> Condition)> LossConditions { get; }

        public BoardConditionSet(ActiveBoardConditions active, WinConditionFactory wins, LossConditionFactory losses)
        {
            WinConditions = active.WinConditions.Count == 0
                ? Array.Empty<(WinConditionConfig, IReactiveCondition<int>)>()
                : active.WinConditions.Select(config => (config, wins.Create(config))).ToArray();
            LossConditions = active.LossConditions.Count == 0
                ? Array.Empty<(LossConditionConfig, IReactiveCondition<int>)>()
                : active.LossConditions.Select(config => (config, losses.Create(config))).ToArray();
        }

        public BoardResult CreateResult()
        {
            return new BoardResult(
                WinConditions.Select(entry => entry.Condition).ToArray(),
                LossConditions.Select(entry => entry.Condition).ToArray());
        }

        public void Dispose()
        {
            foreach (var win in WinConditions)
                win.Condition.Dispose();

            foreach (var loss in LossConditions)
                loss.Condition.Dispose();
        }
    }
}
