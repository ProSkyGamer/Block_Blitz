#region

using System;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.UI.CommonView
{
    [Serializable]
    public class TileBackground
    {
        [SerializeField] private GridLayoutGroup _grid;
        [SerializeField] private Sprite _sprite;

        public void Build(TileView prefab, int count, int columns = 0)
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

            Transform parent = _grid.transform;
            int used = 0;

            for (int i = 0; i < parent.childCount; i++)
            {
                if (parent.GetChild(i).TryGetComponent(out TileView tile) == false)
                    continue;

                tile.gameObject.SetActive(used < count);

                if (used >= count)
                    continue;

                tile.SetSprite(_sprite);
                used++;
            }

            for (; used < count; used++)
                Object.Instantiate(prefab, parent).SetSprite(_sprite);
        }
    }
}