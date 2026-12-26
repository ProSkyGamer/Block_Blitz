#region

using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Grid
{
    public interface IReadonlyElementsGrid<out TElement>
    {
        public Vector2Int Size { get; }

        public TElement GetElement(Vector2Int position);
    }
}