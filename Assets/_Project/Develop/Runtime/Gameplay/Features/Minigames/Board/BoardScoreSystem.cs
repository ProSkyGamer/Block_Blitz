using System;
using System.Collections.Generic;
using Runtime.Configs.Gameplay;
using Runtime.Utilities.Reactive;

namespace Runtime.Gameplay.Features.Minigames.Board
{
    public class BoardScoreSystem : IDisposable
    {
        private readonly BoardScoring _rewards;
        private readonly ReactiveVariable<int> _score = new();
        private readonly List<IDisposable> _subscriptions = new();

        public IReadonlyVariable<int> Score => _score;

        public BoardScoreSystem(BoardController controller, BoardScoring rewards)
        {
            _rewards = rewards;
            _subscriptions.Add(controller.Started.Subscribe(OnStarted));

            if (rewards.SoftDrop.IsActive && controller.DropOnly == false)
                _subscriptions.Add(controller.SoftDropped.Subscribe(OnSoftDropped));
            if (rewards.HardDrop.IsActive)
                _subscriptions.Add(controller.HardDropped.Subscribe(OnHardDropped));
            if (rewards.FigureLanding.IsActive || (controller.HasMergeRules == false && rewards.FigureCombine.IsActive))
                _subscriptions.Add(controller.FigureLocked.Subscribe(OnFigureLocked));
            if (rewards.FigureCombine.IsActive && controller.HasMergeRules)
                _subscriptions.Add(controller.FiguresMerged.Subscribe(OnFiguresMerged));
            if (controller.ClearsLines && (rewards.RowClear.IsActive || rewards.MultiRowBonus.IsActive))
                _subscriptions.Add(controller.LinesCleared.Subscribe(OnLinesCleared));
        }

        private void OnStarted()
        {
            _score.Value = 0;
        }

        private void OnSoftDropped()
        {
            AddPoints(Points(_rewards.SoftDrop));
        }

        private void OnHardDropped(int distance)
        {
            AddPoints(Points(_rewards.HardDrop, distance));
        }

        private void OnFiguresMerged(int count)
        {
            AddPoints(Points(_rewards.FigureCombine, count));
        }

        private void OnFigureLocked(int originalSize, int lockedSize)
        {
            int bonus = lockedSize < originalSize ? Points(_rewards.FigureCombine) : 0;
            AddPoints(Points(_rewards.FigureLanding), bonus);
        }

        private void OnLinesCleared(int count)
        {
            int bonus = count > 1 ? Points(_rewards.MultiRowBonus) : 0;
            AddPoints(Points(_rewards.RowClear, count), bonus);
        }

        private int Points(BoardScoring.Reward reward, int count = 1)
        {
            if (reward.IsActive == false || count <= 0)
                return 0;

            return count > int.MaxValue / reward.Points ? int.MaxValue : reward.Points * count;
        }

        private void AddPoints(int points, int bonus = 0)
        {
            int remaining = int.MaxValue - _score.Value;
            _score.Value = points >= remaining - bonus ? int.MaxValue : _score.Value + points + bonus;
        }

        public void Dispose()
        {
            foreach (IDisposable subscription in _subscriptions)
                subscription.Dispose();

            _subscriptions.Clear();
        }
    }
}
