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
        [SerializeField] private Image _cellPrefab;
        [SerializeField] private TileBackground _background = new();

        private Image[] _cells;
        private Vector2Int _size;

        public void Build(Vector2Int size)
        {
            if (_cells != null)
                foreach (Image cell in _cells)
                {
                    Destroy(cell.gameObject);
                }

            _size = size;
            _cells = new Image[size.x * size.y];

            _layout.startCorner = GridLayoutGroup.Corner.LowerLeft;
            _layout.startAxis = GridLayoutGroup.Axis.Horizontal;
            _layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _layout.constraintCount = size.x;
            _background.Build(_cellPrefab, _cells.Length, size.x);

            for (int i = 0; i < _cells.Length; i++)
            {
                _cells[i] = Instantiate(_cellPrefab, _layout.transform);
                _cells[i].enabled = false;
            }
        }

        public void SetCell(Vector2Int position, Sprite sprite)
        {
            if (position.x < 0 || position.y < 0 || position.x >= _size.x || position.y >= _size.y)
                return;

            Image cell = _cells[position.y * _size.x + position.x];
            cell.sprite = sprite;
            cell.enabled = sprite != null;
        }
    }
}
