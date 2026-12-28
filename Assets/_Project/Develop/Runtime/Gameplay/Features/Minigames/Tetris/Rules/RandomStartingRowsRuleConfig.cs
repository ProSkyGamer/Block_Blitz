using UnityEngine;

namespace Runtime.Gameplay.Features.Minigames.Tetris.Rules
{
    [CreateAssetMenu(fileName = "RandomStartingRowsRuleConfig", menuName = "Configs/Gameplay/Tetris/Rules/Random Starting Rows")]
    public sealed class RandomStartingRowsRuleConfig : BoardRuleConfig
    {
        [Min(0)] public int TotalBlocks = 8;
        [Min(1)] public int BottomRowCount = 4;
    }
}
