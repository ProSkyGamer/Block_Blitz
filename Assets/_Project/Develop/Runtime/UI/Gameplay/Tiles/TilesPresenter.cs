using Runtime.Configs.Gameplay;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using UnityEngine;

namespace Runtime.UI.Gameplay.Tiles
{
    public class TilesPresenter : IPresenter
    {
        private readonly GridDisplayView _view;
        private readonly GridConfig _grid;
        private readonly bool _required;
        private readonly bool _forbidden;

        public TilesPresenter(GridDisplayView view, GridConfig grid, bool required, bool forbidden)
        {
            _view = view;
            _grid = grid;
            _required = required;
            _forbidden = forbidden;
        }

        public void Initialize()
        {
            if (_required)
            {
                foreach (Vector2Int position in _grid.RequiredTiles)
                    _view.GetCell(position)?.ShowObjective(required: true);
            }

            if (_forbidden)
            {
                foreach (Vector2Int position in _grid.ForbiddenTiles)
                    _view.GetCell(position)?.ShowObjective(required: false);
            }
        }

        public void Dispose() { }
    }
}
