using UnityEngine;

namespace Runtime.Configs.Gameplay.Conditions
{
    [CreateAssetMenu(fileName = "ScoreAchievedWinConditionConfig", menuName = "Configs/Gameplay/Conditions/Win/Score Achieved")]
    public class ScoreAchievedWinConditionConfig : WinConditionConfig
    {
        [field: SerializeField, Min(1)] public int TargetScore { get; private set; } = 500;
    }
}
