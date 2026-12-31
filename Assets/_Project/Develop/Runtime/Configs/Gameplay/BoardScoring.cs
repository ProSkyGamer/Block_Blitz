using System;
using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    [Serializable]
    public class BoardScoring
    {
        [Serializable]
        public class Reward
        {
            [field: SerializeField] public bool Enabled { get; private set; }
            [field: SerializeField, Min(0)] public int Points { get; private set; }

            public bool IsActive => Enabled && Points > 0;

            public Reward(bool enabled, int points)
            {
                Enabled = enabled;
                Points = points;
            }
        }

        [field: SerializeField] public Reward FigureLanding { get; private set; } = new(true, 10);
        [field: SerializeField] public Reward RowClear { get; private set; } = new(true, 100);
        [field: SerializeField] public Reward FigureCombine { get; private set; } = new(true, 50);
        [field: SerializeField] public Reward SoftDrop { get; private set; } = new(false, 1);
        [field: SerializeField] public Reward HardDrop { get; private set; } = new(false, 2);
        [field: SerializeField] public Reward MultiRowBonus { get; private set; } = new(false, 100);

        public bool HasRewards(BoardSettingsConfig settings, bool canCombine)
        {
            return FigureLanding.IsActive || HardDrop.IsActive ||
                   (canCombine && FigureCombine.IsActive) ||
                   (settings.DropOnly == false && SoftDrop.IsActive) ||
                   (settings.IsDeletingLines && (RowClear.IsActive || MultiRowBonus.IsActive));
        }
    }
}
