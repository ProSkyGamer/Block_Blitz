using UnityEngine;

namespace Runtime.Gameplay.Features.Minigames.Tetris.Rules
{
    [CreateAssetMenu(fileName = "ShrinkOnColorMatchRuleConfig", menuName = "Configs/Gameplay/Tetris/Rules/Shrink On Color Match")]
    public sealed class ShrinkOnColorMatchRuleConfig : BoardRuleConfig
    {
        [Min(1)] public int TargetBlockCount = 1;
    }
}
