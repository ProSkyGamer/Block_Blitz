using UnityEngine;

namespace Runtime.Configs.Gameplay.Conditions
{
    [CreateAssetMenu(fileName = "ForbiddenTilesLossConditionConfig", menuName = "Configs/Gameplay/Conditions/Loss/Forbidden Tiles")]
    public class ForbiddenTilesLossConditionConfig : LossConditionConfig
    {
        [field: SerializeField, Min(0)] public int ForbiddenLimit { get; private set; }
    }
}
