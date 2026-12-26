#region

using System;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris
{
    [Serializable]
    public class TetrisSettings
    {
        [Header("Minigame")] public float MaxGameTime = 60f;
        public bool IsEndlessTime;

        [Header("Board")] public FigureData[] Figures;
        public Vector2Int SpawnPosition = new(4, 18);
        public bool IsDeletingLines = true;
        public bool IsShowingGhost = true;

        [Header("Figure")] public bool IsFallingDown = true;
        public float StepDelay = 1f;
        public bool IsHasLockDelay = true;
        public float LockDelay = 0.5f;
    }
}