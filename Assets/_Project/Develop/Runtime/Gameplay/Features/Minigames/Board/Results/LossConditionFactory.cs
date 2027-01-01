using System;
using Runtime.Configs.Gameplay.Conditions;
using Runtime.Utilities.Timers;
using Runtime.Utility.Conditions;
using Zenject;

namespace Runtime.Gameplay.Features.Minigames.Board.Results
{
    public class LossConditionFactory : IFactory<LossConditionConfig, IReactiveCondition<int>>
    {
        private readonly FigureBoard _board;
        private readonly Timer _timer;

        public LossConditionFactory(FigureBoard board, Timer timer)
        {
            _board = board;
            _timer = timer;
        }

        public IReactiveCondition<int> Create(LossConditionConfig config)
        {
            return config switch
            {
                ForbiddenTilesLossConditionConfig forbidden =>
                    new ReactiveCompositeCondition<int>(
                        new FuncCondition(() => _board.FilledForbiddenTiles > forbidden.ForbiddenLimit),
                        _board.FilledForbiddenTileCount, forbidden.ForbiddenLimit + 1, _board.TilesChanged),
                TimerEndedLossConditionConfig =>
                    new TimerEndedCondition(_timer),
                _ => throw new NotSupportedException($"Unsupported loss condition {config.GetType().Name}")
            };
        }
    }
}
