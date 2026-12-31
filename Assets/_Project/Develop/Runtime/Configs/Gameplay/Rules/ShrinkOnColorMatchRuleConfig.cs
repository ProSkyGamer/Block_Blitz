using UnityEngine;

namespace Runtime.Configs.Gameplay.Rules
{
    [CreateAssetMenu(fileName = "ShrinkOnColorMatchRuleConfig", menuName = "Configs/Gameplay/Tetris/Rules/Shrink On Color Match")]
    public class ShrinkOnColorMatchRuleConfig : BoardRuleConfig
    {
        [field: SerializeField, Min(1)] public int TargetBlockCount { get; private set; } = 1;
    }
}
