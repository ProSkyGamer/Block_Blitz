#region

using System.Collections.Generic;
using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Minigames.Board.Figures;
using Runtime.Gameplay.Features.Tiles;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Board.Rules
{
    public class ShrinkOnColorMatchRule : IFigureLandedRule, ILandingPreviewRule
    {
        private readonly Vector2Int[] _directions =
            { Vector2Int.down, Vector2Int.left, Vector2Int.right, Vector2Int.up };

        private readonly int _targetBlockCount;
        private readonly bool _settleAfterShrink;

        public ShrinkOnColorMatchRule(int targetBlockCount, bool settleAfterShrink = false)
        {
            _targetBlockCount = Mathf.Max(1, targetBlockCount);
            _settleAfterShrink = settleAfterShrink;
        }

        public bool OnFigureLanded(FigureBoard board)
        {
            Figure figure = board.ActiveFigure;

            if (figure == null)
                return false;

            (Vector2Int Position, Vector2Int[] Cells) landing = PreviewLanding(board, figure.Position, figure.Cells);

            if (landing.Cells.Length < figure.Cells.Length)
            {
                Vector2Int size = landing.Cells.Length == 1 ? Vector2Int.one : figure.Data.GridSize;
                FigureData shape = new(figure.Data.FigureType, figure.Data.Color, size, landing.Cells);
                board.TryTransformFigure(shape, landing.Position);
            }

            return false;
        }

        public (Vector2Int Position, Vector2Int[] Cells) PreviewLanding(
            FigureBoard board, Vector2Int position, Vector2Int[] cells)
        {
            if (cells.Length <= _targetBlockCount)
                return (position, cells);

            TileColor color = board.ActiveFigure.Data.Color;
            Vector2Int? lowest = null;

            // Direction order breaks ties between contacts on the same row.
            foreach (Vector2Int direction in _directions)
            foreach (Vector2Int offset in cells)
            {
                if (lowest.HasValue && offset.y >= lowest.Value.y)
                    continue;

                Vector2Int contact = position + offset;
                Vector2Int neighbor = contact + direction;
                ITile tile = board.GetTile(neighbor);

                if (tile == null || tile.IsOccupied == false || tile.Color.Value != color ||
                    board.IsCellOccupiedByActiveFigure(neighbor))
                    continue;

                lowest = offset;
            }

            if (lowest.HasValue == false)
                return (position, cells);

            Vector2Int landing = position + lowest.Value;
            Vector2Int[] kept = KeepContactCells(cells, lowest.Value, _targetBlockCount);

            if (_settleAfterShrink)
            {
                while (board.IsValidPosition(kept, landing + Vector2Int.down))
                    landing += Vector2Int.down;
            }

            return (landing, kept);
        }

        private Vector2Int[] KeepContactCells(Vector2Int[] cells, Vector2Int contact, int count)
        {
            if (count == 1)
                return new[] { Vector2Int.zero };

            HashSet<Vector2Int> remaining = new(cells);
            remaining.Remove(contact);
            List<Vector2Int> kept = new(count) { contact };

            for (int i = 0; kept.Count < count && remaining.Count > 0; i++)
            {
                if (i == kept.Count)
                {
                    Vector2Int nearest = NearestCell(remaining, contact);
                    remaining.Remove(nearest);
                    kept.Add(nearest);
                }

                foreach (Vector2Int direction in _directions)
                {
                    if (kept.Count == count)
                        break;

                    Vector2Int neighbor = kept[i] + direction;

                    if (remaining.Remove(neighbor))
                        kept.Add(neighbor);
                }
            }

            for (int i = 0; i < kept.Count; i++)
                kept[i] -= contact;

            return kept.ToArray();
        }

        private Vector2Int NearestCell(HashSet<Vector2Int> cells, Vector2Int contact)
        {
            Vector2Int nearest = default;
            int distance = int.MaxValue;

            foreach (Vector2Int cell in cells)
            {
                int candidate = (cell - contact).sqrMagnitude;

                if (candidate >= distance)
                    continue;

                nearest = cell;
                distance = candidate;
            }

            return nearest;
        }
    }
}