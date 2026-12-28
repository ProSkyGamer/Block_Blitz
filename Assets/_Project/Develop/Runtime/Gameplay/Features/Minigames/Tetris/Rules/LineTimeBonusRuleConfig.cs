using UnityEngine;

namespace Runtime.Gameplay.Features.Minigames.Tetris.Rules
{
    [CreateAssetMenu(fileName = "LineTimeBonusRuleConfig", menuName = "Configs/Gameplay/Tetris/Rules/Line Time Bonus")]
    public sealed class LineTimeBonusRuleConfig : BoardRuleConfig
    {
        [Min(0)] public int SecondsPerLine = 2;
    }
}
