using System.Collections.Generic;
using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using Runtime.Gameplay.Features.Tiles;
using UnityEngine;

namespace Runtime.Gameplay.Features.Minigames.Tetris.Rules
{
    public sealed class ShrinkOnColorMatchRule : IFigureLandedRule, ILandingPreviewRule
    {
        private static readonly Vector2Int[] Directions =
            { Vector2Int.down, Vector2Int.left, Vector2Int.right, Vector2Int.up };

        private readonly ShrinkOnColorMatchRuleConfig _settings;

        public ShrinkOnColorMatchRule(ShrinkOnColorMatchRuleConfig settings)
        {
            _settings = settings;
        }

        public bool OnFigureLanded(TetrisBoard board)
        {
            Figure figure = board.ActiveFigure;
            if (figure == null)
                return false;

            var landing = PreviewLanding(board, figure.Position, figure.Cells);
            if (landing.Cells.Length < figure.Cells.Length)
            {
                board.TryTransformFigure(new FigureData
                {
                    FigureType = figure.Data.FigureType,
                    Color = figure.Data.Color,
                    GridSize = landing.Cells.Length == 1 ? Vector2Int.one : figure.Data.GridSize,
                    FigureCells = landing.Cells
                }, landing.Position);
            }

            // Lock at the contact point, even when the contact is on the side.
            return false;
        }

        public (Vector2Int Position, Vector2Int[] Cells) PreviewLanding(
            TetrisBoard board, Vector2Int position, Vector2Int[] cells)
        {
            int count = Mathf.Max(1, _settings.TargetBlockCount);
            if (cells.Length <= count)
                return (position, cells);

            TileColor color = board.ActiveFigure.Data.Color;
            Vector2Int? lowest = null;
            // Direction order breaks ties between contacts on the same row.
            foreach (Vector2Int direction in Directions)
            foreach (Vector2Int offset in cells)
            {
                if (lowest.HasValue && offset.y >= lowest.Value.y)
                    continue;

                Vector2Int contact = position + offset;
                Vector2Int neighbor = contact + direction;
                ITile tile = board.GetTile(neighbor);
                if (tile == null || !tile.IsOccupied || tile.Color.Value != color ||
                    board.IsCellOccupiedByActiveFigure(neighbor))
                    continue;

                lowest = offset;
            }

            if (!lowest.HasValue)
                return (position, cells);

            return (position + lowest.Value, KeepContactCells(cells, lowest.Value, count));
        }

        private static Vector2Int[] KeepContactCells(Vector2Int[] cells, Vector2Int contact, int count)
        {
            if (count == 1)
                return new[] { Vector2Int.zero };

            // Grow from the contact in breadth-first order, using only the landed shape.
            HashSet<Vector2Int> remaining = new(cells);
            remaining.Remove(contact);
            List<Vector2Int> kept = new(count) { contact };
            for (int i = 0; kept.Count < count && remaining.Count > 0; i++)
            {
                // Custom shapes can contain disconnected islands.
                if (i == kept.Count)
                {
                    Vector2Int nearest = NearestCell(remaining, contact);
                    remaining.Remove(nearest);
                    kept.Add(nearest);
                }

                foreach (Vector2Int direction in Directions)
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

        private static Vector2Int NearestCell(HashSet<Vector2Int> cells, Vector2Int contact)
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
