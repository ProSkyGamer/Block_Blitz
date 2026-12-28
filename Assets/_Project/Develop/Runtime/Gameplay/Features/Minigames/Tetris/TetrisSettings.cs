#region

using System.Collections.Generic;
using Runtime.Gameplay.Features.Minigames.Tetris.Rules;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris
{
    [CreateAssetMenu(fileName = "TetrisSettings", menuName = "Configs/Gameplay/Tetris/Settings")]
    public class TetrisSettings : ScriptableObject
    {
        [Header("Minigame")] public bool IsEndlessTime;
        [Min(0.01f)] public float MaxGameTime = 60f;

        [Header("Board")] public Vector2Int SpawnPosition = new(4, 18);
        public bool IsDeletingLines = true;
        public bool IsShowingGhost = true;

        [Header("Figure")] public bool IsFallingDown = true;
        [Min(0.01f)] public float StepDelay = 1f;
        public bool IsHasLockDelay = true;
        [Min(0f)] public float LockDelay = 0.5f;

        public List<BoardRuleConfig> BoardRules = new();
        public TetrisScoring Scoring = new();
    }
}
