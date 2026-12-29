#region

using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Tiles;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Grid
{
    public class TilesGrid : ElementsGrid<Tile>
    {
        public ITile this[Vector2Int position] => GetTile(position);

        public TilesGrid(GridConfig config) : base(config.GridSize)
        {
        }

        public bool IsTileExists(Vector2Int position)
        {
            return Contains(position);
        }

        public ITile GetTile(Vector2Int position)
        {
            return TryGetElement(position, out Tile tile) ? tile : null;
        }

        public void SetColor(Vector2Int position, TileColor color)
        {
            if (TryGetElement(position, out Tile tile))
                tile.SetColor(color);
        }

        public void SetBlocked(Vector2Int position, bool isBlocked)
        {
            if (TryGetElement(position, out Tile tile))
                tile.SetBlocked(isBlocked);
        }

        protected override Tile CreateElement(Vector2Int position)
        {
            return new Tile();
        }
    }
}