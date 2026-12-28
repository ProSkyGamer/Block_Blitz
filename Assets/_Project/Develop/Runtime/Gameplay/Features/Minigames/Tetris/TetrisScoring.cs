using System;
using UnityEngine;

namespace Runtime.Gameplay.Features.Minigames.Tetris
{
    [Serializable]
    public sealed class TetrisScoring
    {
        [Serializable]
        public sealed class Reward
        {
            public bool Enabled;
            [Min(0)] public int Points;

            public Reward(bool enabled, int points)
            {
                Enabled = enabled;
                Points = points;
            }
        }

        public Reward FigureLanding = new(true, 10);
        public Reward RowClear = new(true, 100);
        public Reward FigureCombine = new(true, 50);
        public Reward SoftDrop = new(false, 1);
        public Reward HardDrop = new(false, 2);
        public Reward MultiRowBonus = new(false, 100);
    }
}
