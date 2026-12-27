using System;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.CommonView
{
    [Serializable]
    public class TileBackground
    {
        [SerializeField] private GridLayoutGroup _grid;
        [SerializeField] private Sprite _sprite;

        public void Build(Image prefab, int count, int columns = 0)
        {
            if (_grid == null || _sprite == null)
                return;

            if (columns > 0)
            {
                _grid.startCorner = GridLayoutGroup.Corner.LowerLeft;
                _grid.startAxis = GridLayoutGroup.Axis.Horizontal;
                _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                _grid.constraintCount = columns;
            }

            // Reuse background images already placed in the scene or created by a previous build.
            Transform parent = _grid.transform;
            int used = 0;
            for (int i = 0; i < parent.childCount; i++)
            {
                if (!parent.GetChild(i).TryGetComponent(out Image tile))
                    continue;

                tile.gameObject.SetActive(used < count);
                if (used >= count)
                    continue;

                SetBackground(tile);
                used++;
            }

            for (; used < count; used++)
                SetBackground(UnityEngine.Object.Instantiate(prefab, parent));
        }

        private void SetBackground(Image tile)
        {
            tile.sprite = _sprite;
            tile.raycastTarget = false;
            tile.enabled = true;
        }
    }
}
