#region

using System;
using Runtime.Gameplay.Features.Grid;
using Runtime.UI.Core;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.UI.CommonView
{
    public class GridDisplayPresenter<TElement> : IPresenter
    {
        private readonly GridDisplayView _view;
        private readonly IReadonlyElementsGrid<TElement> _grid;
        private readonly IReadonlyEvent _changed;
        private readonly Func<TElement, Sprite> _getSprite;

        private IDisposable _subscription;

        public GridDisplayPresenter(
            GridDisplayView view,
            IReadonlyElementsGrid<TElement> grid,
            IReadonlyEvent changed,
            Func<TElement, Sprite> getSprite)
        {
            _view = view;
            _grid = grid;
            _changed = changed;
            _getSprite = getSprite;
        }

        public void Initialize()
        {
            _view.Build(_grid.Size);
            _subscription = _changed.Subscribe(OnGridChanged);
            Redraw();
        }

        private void OnGridChanged()
        {
            Redraw();
        }

        private void Redraw()
        {
            for (int x = 0; x < _grid.Size.x; x++)
            for (int y = 0; y < _grid.Size.y; y++)
            {
                Vector2Int position = new(x, y);
                _view.SetCell(position, _getSprite(_grid.GetElement(position)));
            }
        }

        public void Dispose()
        {
            _subscription?.Dispose();
        }
    }
}
