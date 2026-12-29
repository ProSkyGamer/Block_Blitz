using System.Collections.Generic;
using Runtime.Configs.Gameplay.Rules;
using UnityEngine;
using UnityEngine.Serialization;

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "TetrisSettingsConfig", menuName = "Configs/Gameplay/Tetris/Settings")]
    public class TetrisSettingsConfig : BoardSettingsConfig
    {
        [SerializeField, FormerlySerializedAs("IsDeletingLines"), FormerlySerializedAs("<IsDeletingLines>k__BackingField")]
        private bool _isDeletingLines = true;

        [field: SerializeField, FormerlySerializedAs("IsFallingDown")]
        public bool IsFallingDown { get; private set; } = true;

        [SerializeField, Min(0.01f), FormerlySerializedAs("StepDelay")] private float _stepDelay = 1f;

        [field: SerializeField, FormerlySerializedAs("IsHasLockDelay")]
        public bool IsHasLockDelay { get; private set; } = true;

        [SerializeField, Min(0f), FormerlySerializedAs("LockDelay")] private float _lockDelay = 0.5f;
        [SerializeField, FormerlySerializedAs("BoardRules")] private List<BoardRuleConfig> _boardRules = new();

        public override bool DropOnly => false;
        public override bool IsDeletingLines => _isDeletingLines;
        public float StepDelay => _stepDelay;
        public float LockDelay => _lockDelay;
        public IReadOnlyList<BoardRuleConfig> BoardRules => _boardRules.AsReadOnly();
    }
}
