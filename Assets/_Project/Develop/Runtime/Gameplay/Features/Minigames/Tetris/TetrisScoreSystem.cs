using System;
using Runtime.Utilities.Reactive;

namespace Runtime.Gameplay.Features.Minigames.Tetris
{
    public sealed class TetrisScoreSystem : IDisposable
    {
        private readonly TetrisScoring _rewards;
        private readonly ReactiveVariable<long> _score = new();
        private readonly IDisposable[] _subscriptions;

        public IReadonlyVariable<long> Score => _score;

        public TetrisScoreSystem(TetrisController controller, TetrisScoring rewards)
        {
            _rewards = rewards;
            _subscriptions = new[]
            {
                controller.Started.Subscribe(() => _score.Value = 0),
                controller.SoftDropped.Subscribe(() => _score.Value += Points(_rewards.SoftDrop)),
                controller.HardDropped.Subscribe(distance => _score.Value += Points(_rewards.HardDrop, distance)),
                controller.FigureLocked.Subscribe(OnFigureLocked),
                controller.FiguresMerged.Subscribe(count => _score.Value += Points(_rewards.FigureCombine, count)),
                controller.LinesCleared.Subscribe(OnLinesCleared)
            };
        }

        public void Dispose()
        {
            foreach (IDisposable subscription in _subscriptions)
                subscription.Dispose();
        }

        private void OnFigureLocked(int originalSize, int lockedSize)
        {
            bool combined = lockedSize < originalSize;
            _score.Value += Points(_rewards.FigureLanding) + (combined ? Points(_rewards.FigureCombine) : 0);
        }

        private void OnLinesCleared(int count)
        {
            _score.Value += Points(_rewards.RowClear, count) + (count > 1 ? Points(_rewards.MultiRowBonus) : 0);
        }

        private static long Points(TetrisScoring.Reward reward, int count = 1) =>
            reward.Enabled && reward.Points > 0 && count > 0 ? (long)reward.Points * count : 0;
    }
}
