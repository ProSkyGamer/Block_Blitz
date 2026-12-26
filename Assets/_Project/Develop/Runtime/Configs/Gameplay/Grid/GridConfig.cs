#region

using UnityEngine;

#endregion

[CreateAssetMenu(fileName = "NewGridConfig", menuName = "Configs/Gameplay/Grid/GridConfig", order = 0)]
public class GridConfig : ScriptableObject
{
    [field: SerializeField] public Vector2Int GridSize { get; private set; }
}