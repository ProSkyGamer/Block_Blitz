using UnityEngine;
using UnityEngine.Serialization;

namespace Runtime.Configs.Gameplay.Rules
{
    [CreateAssetMenu(fileName = "LineTimeBonusRuleConfig", menuName = "Configs/Gameplay/Tetris/Rules/Line Time Bonus")]
    public class LineTimeBonusRuleConfig : BoardRuleConfig
    {
        [field: SerializeField, Min(0), FormerlySerializedAs("SecondsPerLine")] public int SecondsPerLine { get; private set; } = 2;
    }
}
