using UnityEngine;

namespace Runtime.Configs.Gameplay.Conditions
{
    [CreateAssetMenu(fileName = "LinesClearedWinConditionConfig", menuName = "Configs/Gameplay/Conditions/Win/Lines Cleared")]
    public class LinesClearedWinConditionConfig : WinConditionConfig
    {
        [field: SerializeField, Min(1)] public int TargetRows { get; private set; } = 1;
    }
}
