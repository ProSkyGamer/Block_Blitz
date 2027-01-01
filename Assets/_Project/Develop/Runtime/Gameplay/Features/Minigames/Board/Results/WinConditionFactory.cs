using System;
using Runtime.Configs.Gameplay.Conditions;
using Runtime.Utilities.Timers;
using Runtime.Utility.Conditions;
using Zenject;

namespace Runtime.Gameplay.Features.Minigames.Board.Results
{
    public class WinConditionFactory : IFactory<WinConditionConfig, IReactiveCondition<int>>
    {
        private readonly FigureBoard _board;
        private readonly Timer _timer;
        private readonly BoardScoreSystem _scoring;

        public WinConditionFactory(FigureBoard board, Timer timer, BoardScoreSystem scoring = null)
        {
            _board = board;
            _timer = timer;
            _scoring = scoring;
        }

        public IReactiveCondition<int> Create(WinConditionConfig config)
        {
            switch (config)
            {
                case RequiredTilesWinConditionConfig:
                    return new ReactiveCompositeCondition<int>(
                        new FuncCondition(() => _board.TotalRequiredTiles > 0 && _board.UnfilledRequiredTiles == 0),
                        _board.FilledRequiredTileCount, _board.TotalRequiredTiles, _board.TilesChanged);

                case ScoreAchievedWinConditionConfig score:
                    if (_scoring == null)
                        throw new InvalidOperationException("A score condition requires an active score system.");

                    return new ReactiveCompositeCondition<int>(
                        new FuncCondition(() => _scoring.Score.Value >= score.TargetScore),
                        _scoring.Score, score.TargetScore);

                case LinesClearedWinConditionConfig lines:
                    return new ReactiveCompositeCondition<int>(
                        new FuncCondition(() => _board.ClearedLines >= lines.TargetRows),
                        _board.ClearedLineCount, lines.TargetRows);

                case TimerEndedWinConditionConfig:
                    return new TimerEndedCondition(_timer);

                default:
                    throw new NotSupportedException($"Unsupported win condition {config.GetType().Name}");
            }
        }
    }
}
