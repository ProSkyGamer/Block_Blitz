#region

using System.Collections.Generic;
using UnityEngine;

#endregion

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "NewGridConfig", menuName = "Configs/Gameplay/Grid/GridConfig", order = 0)]
    public class GridConfig : ScriptableObject
    {
        [field: SerializeField] public Vector2Int GridSize { get; private set; }

        [SerializeField] private List<Vector2Int> _requiredTiles = new();
        [SerializeField] private List<Vector2Int> _forbiddenTiles = new();

        public IReadOnlyList<Vector2Int> RequiredTiles => _requiredTiles;
        public IReadOnlyList<Vector2Int> ForbiddenTiles => _forbiddenTiles;
    }
}
