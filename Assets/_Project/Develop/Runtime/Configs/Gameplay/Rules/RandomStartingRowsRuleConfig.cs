using UnityEngine;
using UnityEngine.Serialization;

namespace Runtime.Configs.Gameplay.Rules
{
    [CreateAssetMenu(fileName = "RandomStartingRowsRuleConfig", menuName = "Configs/Gameplay/Tetris/Rules/Random Starting Rows")]
    public class RandomStartingRowsRuleConfig : BoardRuleConfig
    {
        [field: SerializeField, Min(0), FormerlySerializedAs("TotalBlocks")] public int TotalBlocks { get; private set; } = 8;
        [field: SerializeField, Min(1), FormerlySerializedAs("BottomRowCount")] public int BottomRowCount { get; private set; } = 4;
    }
}
