#region

using UnityEngine;

#endregion

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "NewGridConfig", menuName = "Configs/Gameplay/Grid/GridConfig", order = 0)]
    public class GridConfig : ScriptableObject
    {
        [field: SerializeField] public Vector2Int GridSize { get; private set; }
    }
}
