using System;
using System.Collections.Generic;
using Runtime.Gameplay.Features.Minigames.Tetris;
using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using Runtime.Gameplay.Features.Minigames.Tetris.Rules;
using Runtime.Gameplay.Features.Tiles;
using UnityEngine;

namespace Runtime.Gameplay.Features.Minigames.Tetrika
{
    public sealed class TetrikaMergeRule : IGameStartRule, IFigureMergeRule, ILandingPreviewRule
    {
        private static readonly Vector2Int[] Directions =
            { Vector2Int.down, Vector2Int.left, Vector2Int.right, Vector2Int.up };

        private readonly FigureData[] _tiers;
        private readonly bool _shrink;
        private readonly Dictionary<Vector2Int, Figure> _owners = new();
        private readonly List<Figure> _locked = new();
        private readonly List<Figure> _working = new();

        public TetrikaMergeRule(TetrisFiguresConfig config, GameType gameType)
        {
            _tiers = config.Figures;
            _shrink = gameType == GameType.TetrikaShrink;
        }

        public void OnGameStart(TetrisBoard board)
        {
            _owners.Clear();
            _locked.Clear();
            _working.Clear();
        }

        public (Vector2Int Position, Vector2Int[] Cells) PreviewLanding(
            TetrisBoard board, Vector2Int position, Vector2Int[] cells)
        {
            Figure projection = new(board.ActiveFigure.Data, position, cells);
            Resolve(board, projection, out Figure result);
            return result == null ? (position, Array.Empty<Vector2Int>()) : (result.Position, result.Cells);
        }

        public int Merge(TetrisBoard board, Figure figure)
        {
            int merges = Resolve(board, figure, out _);
            ClearVacatedCells(board, figure);
            foreach (Figure previous in _locked)
                ClearVacatedCells(board, previous);

            foreach (var pair in _owners)
                board.SetTileColor(pair.Key, pair.Value.Data.Color);

            _locked.Clear();
            _locked.AddRange(_working);
            return merges;
        }

        private void ClearVacatedCells(TetrisBoard board, Figure figure)
        {
            foreach (Vector2Int cell in figure.Cells)
            {
                Vector2Int target = figure.Position + cell;
                if (!_owners.ContainsKey(target))
                    board.SetTileColor(target, TileColor.None);
            }
        }

        // Simulate on a separate layout so a ghost preview never moves a locked figure.
        private int Resolve(TetrisBoard board, Figure incoming, out Figure result)
        {
            _working.Clear();
            _working.AddRange(_locked);
            _working.Add(incoming);
            _owners.Clear();
            foreach (Figure figure in _working)
                Occupy(figure);

            result = incoming;
            int merges = 0;
            while (true)
            {
                Settle(board, ref result);
                if (!TryMergePair(board, ref result))
                    return merges;

                merges++;
            }
        }

        private void Settle(TetrisBoard board, ref Figure result)
        {
            // Moving one support can release a piece checked earlier in the pass.
            bool moved;
            do
            {
                moved = false;
                for (int i = 0; i < _working.Count; i++)
                {
                    Figure figure = _working[i];
                    Vector2Int position = figure.Position;
                    while (CanMoveTo(board, figure, position + Vector2Int.down))
                        position += Vector2Int.down;

                    if (position == figure.Position)
                        continue;

                    Vacate(figure);
                    Figure fallen = new(figure.Data, position, figure.Cells);
                    _working[i] = fallen;
                    Occupy(fallen);
                    if (figure == result)
                        result = fallen;

                    moved = true;
                }
            } while (moved);
        }

        private bool CanMoveTo(TetrisBoard board, Figure figure, Vector2Int position)
        {
            foreach (Vector2Int cell in figure.Cells)
            {
                Vector2Int target = position + cell;
                ITile tile = board.GetTile(target);
                if (tile == null || tile.IsBlocked ||
                    (_owners.TryGetValue(target, out Figure owner) && owner != figure))
                    return false;
            }

            return true;
        }

        private void Occupy(Figure figure)
        {
            foreach (Vector2Int cell in figure.Cells)
                _owners.Add(figure.Position + cell, figure);
        }

        private void Vacate(Figure figure)
        {
            foreach (Vector2Int cell in figure.Cells)
                _owners.Remove(figure.Position + cell);
        }

        private bool TryMergePair(TetrisBoard board, ref Figure result)
        {
            // Prefer the newly dropped or promoted piece, then check the rest of the stack.
            for (int i = _working.Count - 1; i >= 0; i--)
            {
                Figure current = _working[i];
                if (!TryMatch(current, out Figure matched, out Vector2Int contact))
                    continue;

                Vacate(current);
                Vacate(matched);
                Figure replacement = null;
                if (_shrink)
                {
                    FigureData single = new()
                    {
                        Color = current.Data.Color,
                        FigureType = FigureType.T,
                        FigureCells = new[] { Vector2Int.zero }
                    };
                    replacement = new Figure(single, contact);
                }
                else
                {
                    int next = Array.IndexOf(_tiers, current.Data) + 1;
                    if (next < _tiers.Length)
                    {
                        replacement = PlaceUpgrade(board, _tiers[next], contact)
                            ?? FitInsidePair(current, matched, _tiers[next], contact);
                        if (replacement == null)
                        {
                            Occupy(current);
                            Occupy(matched);
                            continue;
                        }
                    }
                }

                _working.RemoveAt(i);
                _working.Remove(matched);
                if (result == current || result == matched)
                    result = replacement;

                if (replacement != null)
                {
                    _working.Add(replacement);
                    Occupy(replacement);
                }

                return true;
            }

            return false;
        }

        private bool TryMatch(Figure current, out Figure matched, out Vector2Int contact)
        {
            matched = null;
            contact = default;
            foreach (Vector2Int cell in current.Cells)
            {
                Vector2Int target = current.Position + cell;
                if (matched != null && target.y >= contact.y)
                    continue;

                foreach (Vector2Int direction in Directions)
                {
                    if (!_owners.TryGetValue(target + direction, out Figure other) ||
                        other == current || other.Data.Color != current.Data.Color)
                        continue;

                    matched = other;
                    contact = target;
                    break;
                }
            }

            return matched != null;
        }

        // In a tight space keep the next tier's size and color inside the two old footprints.
        private static Figure FitInsidePair(Figure current, Figure matched, FigureData data, Vector2Int contact)
        {
            HashSet<Vector2Int> available = new();
            foreach (Vector2Int cell in current.Cells)
                available.Add(current.Position + cell - contact);
            foreach (Vector2Int cell in matched.Cells)
                available.Add(matched.Position + cell - contact);

            List<Vector2Int> cells = new() { Vector2Int.zero };
            available.Remove(Vector2Int.zero);
            for (int i = 0; i < cells.Count; i++)
            {
                foreach (Vector2Int direction in Directions)
                {
                    Vector2Int neighbor = cells[i] + direction;
                    if (!available.Remove(neighbor))
                        continue;

                    cells.Add(neighbor);
                    if (cells.Count == data.FigureCells.Length)
                        return new Figure(data, contact, cells.ToArray());
                }
            }

            return null;
        }

        private Figure PlaceUpgrade(TetrisBoard board, FigureData data, Vector2Int contact)
        {
            Figure candidate = new(data, contact);
            Figure best = null;
            int lowest = int.MaxValue;
            for (int rotation = 0; rotation < 4; rotation++)
            {
                foreach (Vector2Int anchor in candidate.Cells)
                {
                    Vector2Int origin = contact - anchor;
                    int bottom = int.MaxValue;
                    bool fits = true;
                    foreach (Vector2Int cell in candidate.Cells)
                    {
                        Vector2Int target = origin + cell;
                        ITile tile = board.GetTile(target);
                        if (tile == null || tile.IsBlocked ||
                            _owners.ContainsKey(target))
                        {
                            fits = false;
                            break;
                        }

                        bottom = Math.Min(bottom, target.y);
                    }

                    if (!fits || bottom >= lowest)
                        continue;

                    lowest = bottom;
                    best = new Figure(data, origin);
                    best.ApplyRotation(candidate.Cells, rotation);
                }

                candidate.ApplyRotation(candidate.GetRotatedCells(1), 1);
            }

            return best;
        }
    }
}
