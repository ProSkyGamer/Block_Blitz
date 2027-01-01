#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Grid;
using Runtime.Gameplay.Features.Minigames.Board.Figures;
using Runtime.Gameplay.Features.Tiles;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Board
{
    public class FigureBoard
    {
        private readonly ReactiveEvent _tilesChanged = new();
        private readonly ReactiveEvent _figureChanged = new();

        private readonly TilesGrid _grid;
        private readonly GridConfig _gridConfig;
        private readonly WallKickTable _wallKicks = new();
        private readonly ReactiveVariable<int> _clearedLines = new();
        private readonly ReactiveVariable<int> _filledRequiredTiles = new();
        private readonly ReactiveVariable<int> _filledForbiddenTiles = new();

        public IReadonlyEvent TilesChanged => _tilesChanged;
        public IReadonlyEvent FigureChanged => _figureChanged;

        public Vector2Int Size => _grid.Size;
        public Figure ActiveFigure { get; private set; }

        public IReadonlyVariable<int> ClearedLineCount => _clearedLines;
        public IReadonlyVariable<int> FilledRequiredTileCount => _filledRequiredTiles;
        public IReadonlyVariable<int> FilledForbiddenTileCount => _filledForbiddenTiles;

        public int ClearedLines => _clearedLines.Value;

        public int TotalRequiredTiles => _gridConfig.RequiredTiles.Count;
        public int FilledRequiredTiles => _filledRequiredTiles.Value;
        public int UnfilledRequiredTiles => TotalRequiredTiles - FilledRequiredTiles;

        public int TotalForbiddenTiles => _gridConfig.ForbiddenTiles.Count;
        public int FilledForbiddenTiles => _filledForbiddenTiles.Value;
        public int UnfilledForbiddenTiles => TotalForbiddenTiles - FilledForbiddenTiles;

        public FigureBoard(TilesGrid grid, GridConfig gridConfig)
        {
            _grid = grid;
            _gridConfig = gridConfig;
            UpdateTileCounts();
        }

        public void Reset()
        {
            ActiveFigure = null;
            _clearedLines.Value = 0;
            _grid.ResetGrid();
            NotifyFigureChanged();
        }

        public ITile GetTile(Vector2Int position)
        {
            return _grid[position];
        }

        public void SetTileColor(Vector2Int position, TileColor color)
        {
            bool occupied = GetTile(position)?.IsOccupied == true;
            _grid.SetColor(position, color);
            if (occupied != (GetTile(position)?.IsOccupied == true))
                UpdateTileCounts();
        }

        public void NotifyTilesChanged()
        {
            UpdateTileCounts();
            _tilesChanged.Invoke();
        }

        public bool TryBlockCell(Vector2Int position)
        {
            ITile tile = _grid[position];

            if (tile == null || tile.IsOccupied || tile.IsBlocked)
                return false;

            _grid.SetColor(position, TileColor.None);
            _grid.SetBlocked(position, true);
            NotifyFigureChanged();

            return true;
        }

        public bool IsValidPosition(IReadOnlyList<Vector2Int> cells, Vector2Int position)
        {
            for (int i = 0; i < cells.Count; i++)
            {
                Vector2Int target = cells[i] + position;
                ITile tile = _grid[target];

                if (tile == null || tile.IsBlocked)
                    return false;

                if (tile.IsOccupied && IsCellOccupiedByActiveFigure(target) == false)
                    return false;
            }

            return true;
        }

        public bool TryAddFigure(FigureData data, Vector2Int position)
        {
            if (ActiveFigure != null)
                return false;

            if (IsValidPosition(data.FigureCells, position) == false)
                return false;

            ActiveFigure = new Figure(data, position);
            SetFigureTilesColor(ActiveFigure, data.Color);
            NotifyFigureChanged();

            return true;
        }

        public bool TryMove(Vector2Int delta)
        {
            if (ActiveFigure == null)
                return false;

            Vector2Int position = ActiveFigure.Position + delta;

            if (IsValidPosition(ActiveFigure.Cells, position) == false)
                return false;

            ChangeFigure(ActiveFigure, () => ActiveFigure.Position = position);

            return true;
        }

        // direction: 1 is clockwise, -1 is counterclockwise
        public bool TryRotate(int direction, bool allowVerticalKicks = true)
        {
            if (ActiveFigure == null)
                return false;

            direction = direction > 0 ? 1 : -1;

            Vector2Int[] cells = ActiveFigure.GetRotatedCells(direction);
            Vector2Int[,] kicks = _wallKicks.GetOffsets(ActiveFigure.Data.FigureType);

            int row = direction > 0
                ? ActiveFigure.RotationIndex * 2
                : (ActiveFigure.RotationIndex * 2 + 7) % 8;

            for (int i = 0; i < kicks.GetLength(1); i++)
            {
                if (allowVerticalKicks == false && kicks[row, i].y != 0)
                    continue;

                Vector2Int position = ActiveFigure.Position + kicks[row, i];

                if (IsValidPosition(cells, position) == false)
                    continue;

                ChangeFigure(ActiveFigure,
                    () =>
                    {
                        ActiveFigure.Position = position;
                        ActiveFigure.ApplyRotation(cells, direction);
                    });

                return true;
            }

            return false;
        }

        public bool TryTransformFigure(FigureData shape)
        {
            if (ActiveFigure == null)
                return false;

            Vector2Int[] offsets = { Vector2Int.zero, Vector2Int.left, Vector2Int.right, Vector2Int.up };

            foreach (Vector2Int offset in offsets)
            {
                Vector2Int position = ActiveFigure.Position + offset;

                if (TryTransformFigure(shape, position))
                    return true;
            }

            return false;
        }

        public bool TryTransformFigure(FigureData shape, Vector2Int position)
        {
            if (ActiveFigure == null || IsValidPosition(shape.FigureCells, position) == false)
                return false;

            ChangeFigure(ActiveFigure, () =>
            {
                ActiveFigure.ChangeShape(shape);
                ActiveFigure.Position = position;
            });

            return true;
        }

        public Vector2Int GetDropPosition()
        {
            if (ActiveFigure == null)
                throw new InvalidOperationException("There is no active figure");

            Vector2Int position = ActiveFigure.Position;

            while (IsValidPosition(ActiveFigure.Cells, position + Vector2Int.down))
                position += Vector2Int.down;

            return position;
        }

        public void DropFigure()
        {
            if (ActiveFigure == null)
                return;

            Vector2Int position = GetDropPosition();

            ChangeFigure(ActiveFigure,
                () => ActiveFigure.Position = position);
        }

        public bool TryLockFigure(out Figure lockedFigure)
        {
            lockedFigure = null;

            if (ActiveFigure == null)
                return false;

            lockedFigure = ActiveFigure;
            ActiveFigure = null;
            NotifyFigureChanged();

            return true;
        }

        public void ClearFullLines(out int clearedCount)
        {
            clearedCount = 0;
            int y = 0;

            while (y < Size.y)
                if (IsLineFull(y))
                {
                    ClearLine(y);
                    clearedCount++;
                }
                else
                {
                    y++;
                }

            _clearedLines.Value += clearedCount;
            NotifyTilesChanged();
        }

        public bool IsCellFilled(Vector2Int position)
        {
            return GetTile(position)?.IsOccupied == true && IsCellOccupiedByActiveFigure(position) == false;
        }

        public bool IsCellOccupiedByActiveFigure(Vector2Int position)
        {
            return ActiveFigure != null &&
                   ActiveFigure.Cells.Any(cell => cell + ActiveFigure.Position == position);
        }

        private void UpdateTileCounts()
        {
            _filledRequiredTiles.Value = CountFilledTiles(_gridConfig.RequiredTiles);
            _filledForbiddenTiles.Value = CountFilledTiles(_gridConfig.ForbiddenTiles);
        }

        private int CountFilledTiles(IReadOnlyList<Vector2Int> positions)
        {
            int filled = 0;
            for (int i = 0; i < positions.Count; i++)
            {
                if (IsCellFilled(positions[i]))
                    filled++;
            }

            return filled;
        }

        private void ChangeFigure(Figure figure, Action callback)
        {
            SetFigureTilesColor(figure, TileColor.None);
            callback.Invoke();
            SetFigureTilesColor(figure, figure.Data.Color);
            NotifyFigureChanged();
        }

        private void SetFigureTilesColor(Figure figure, TileColor color)
        {
            foreach (Vector2Int cell in figure.Cells)
            {
                _grid.SetColor(cell + ActiveFigure.Position, color);
            }
        }

        private void NotifyFigureChanged()
        {
            _figureChanged.Invoke();
            NotifyTilesChanged();
        }

        private bool IsLineFull(int y)
        {
            for (int x = 0; x < Size.x; x++)
                if (_grid[new Vector2Int(x, y)].IsOccupied == false)
                    return false;

            return true;
        }

        private void ClearLine(int row)
        {
            for (int x = 0; x < Size.x; x++)
            {
                int target = row;

                for (int y = row + 1; y < Size.y; y++)
                {
                    ITile source = _grid[new Vector2Int(x, y)];

                    if (source.IsBlocked)
                        continue;

                    while (_grid[new Vector2Int(x, target)].IsBlocked)
                        target++;

                    _grid.SetColor(new Vector2Int(x, target), source.Color.Value);
                    target++;
                }

                for (; target < Size.y; target++)
                    _grid.SetColor(new Vector2Int(x, target), TileColor.None);
            }
        }
    }
}
