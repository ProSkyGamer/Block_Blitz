using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Runtime.Configs.Gameplay
{
    [Serializable]
    public class BoardScoring
    {
        [Serializable]
        public class Reward
        {
            [field: SerializeField, FormerlySerializedAs("Enabled")] public bool Enabled { get; private set; }
            [field: SerializeField, Min(0), FormerlySerializedAs("Points")] public int Points { get; private set; }

            public bool IsActive => Enabled && Points > 0;

            public Reward(bool enabled, int points)
            {
                Enabled = enabled;
                Points = points;
            }
        }

        [field: SerializeField, FormerlySerializedAs("FigureLanding")] public Reward FigureLanding { get; private set; } = new(true, 10);
        [field: SerializeField, FormerlySerializedAs("RowClear")] public Reward RowClear { get; private set; } = new(true, 100);
        [field: SerializeField, FormerlySerializedAs("FigureCombine")] public Reward FigureCombine { get; private set; } = new(true, 50);
        [field: SerializeField, FormerlySerializedAs("SoftDrop")] public Reward SoftDrop { get; private set; } = new(false, 1);
        [field: SerializeField, FormerlySerializedAs("HardDrop")] public Reward HardDrop { get; private set; } = new(false, 2);
        [field: SerializeField, FormerlySerializedAs("MultiRowBonus")] public Reward MultiRowBonus { get; private set; } = new(false, 100);

        public bool HasRewards(BoardSettingsConfig settings, bool canCombine)
        {
            return FigureLanding.IsActive || HardDrop.IsActive ||
                   (canCombine && FigureCombine.IsActive) ||
                   (settings.DropOnly == false && SoftDrop.IsActive) ||
                   (settings.IsDeletingLines && (RowClear.IsActive || MultiRowBonus.IsActive));
        }
    }
}
