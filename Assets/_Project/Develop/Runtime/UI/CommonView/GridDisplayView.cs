#region

using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.CommonView
{
    public class GridDisplayView : MonoBehaviour, IView
    {
        [SerializeField] private GridLayoutGroup _layout;
        [SerializeField] private TileView _cellPrefab;
        [SerializeField] private TileBackground _background = new();

        private TileView[] _cells;
        private Vector2Int _size;

        public void Build(Vector2Int size)
        {
            if (_cells != null)
                foreach (TileView cell in _cells)
                {
                    Destroy(cell.gameObject);
                }

            _size = size;
            _cells = new TileView[size.x * size.y];

            _layout.startCorner = GridLayoutGroup.Corner.LowerLeft;
            _layout.startAxis = GridLayoutGroup.Axis.Horizontal;
            _layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _layout.constraintCount = size.x;
            _background.Build(_cellPrefab, _cells.Length, size.x);

            for (int i = 0; i < _cells.Length; i++)
            {
                _cells[i] = Instantiate(_cellPrefab, _layout.transform);
                _cells[i].SetSprite(null);
            }
        }

        public TileView GetCell(Vector2Int position)
        {
            if (_cells == null || position.x < 0 || position.y < 0 || position.x >= _size.x || position.y >= _size.y)
                return null;

            return _cells[position.y * _size.x + position.x];
        }

        public void SetCell(Vector2Int position, Sprite sprite)
        {
            GetCell(position)?.SetSprite(sprite);
        }
    }
}
