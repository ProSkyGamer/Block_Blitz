using System.Collections.Generic;
using Runtime.Configs.Gameplay.Rules;
using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "TetrisSettingsConfig", menuName = "Configs/Gameplay/Tetris/Settings")]
    public class TetrisSettingsConfig : BoardSettingsConfig
    {
        [SerializeField]
        private bool _isDeletingLines = true;

        [field: SerializeField]
        public bool IsFallingDown { get; private set; } = true;

        [SerializeField, Min(0.01f)] private float _stepDelay = 1f;

        [field: SerializeField]
        public bool IsHasLockDelay { get; private set; } = true;

        [SerializeField, Min(0f)] private float _lockDelay = 0.5f;
        [SerializeField] private List<BoardRuleConfig> _boardRules = new();

        public override bool DropOnly => false;
        public override bool IsDeletingLines => _isDeletingLines;
        public float StepDelay => _stepDelay;
        public float LockDelay => _lockDelay;
        public IReadOnlyList<BoardRuleConfig> BoardRules => _boardRules.AsReadOnly();
    }
}
