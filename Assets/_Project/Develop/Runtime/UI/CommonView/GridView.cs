#region

using UnityEngine;

#endregion

namespace Runtime.UI.CommonView
{
    public class GridView : GridDisplayView
    {
        [field: SerializeField] public Vector2Int Size { get; private set; } = new(4, 4);
    }
}