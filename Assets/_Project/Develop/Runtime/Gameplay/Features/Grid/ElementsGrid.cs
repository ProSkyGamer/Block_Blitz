#region

using System.Collections.Generic;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Grid
{
    public abstract class ElementsGrid<TElement> : IReadonlyElementsGrid<TElement>
        where TElement : class, IGridElement
    {
        private readonly Dictionary<Vector2Int, TElement> _elements = new();

        public Vector2Int Size { get; }

        protected ElementsGrid(Vector2Int size)
        {
            Size = size;

            for (int x = 0; x < Size.x; x++)
            for (int y = 0; y < Size.y; y++)
            {
                Vector2Int position = new(x, y);
                _elements.Add(position, CreateElement(position));
            }
        }

        public bool Contains(Vector2Int position)
        {
            return _elements.ContainsKey(position);
        }

        public virtual void ResetGrid()
        {
            foreach (TElement element in _elements.Values)
            {
                element.Reset();
            }
        }

        public TElement GetElement(Vector2Int position)
        {
            return TryGetElement(position, out TElement element) ? element : null;
        }

        protected abstract TElement CreateElement(Vector2Int position);

        protected bool TryGetElement(Vector2Int position, out TElement element)
        {
            return _elements.TryGetValue(position, out element);
        }
    }
}