#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Gameplay.Features.Minigames.Board.Rules;
using Runtime.Gameplay.Features.Tiles;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Board.Figures
{
    public class GhostFigure : IDisposable
    {
        private readonly FigureBoard _board;
        private readonly ILandingPreviewRule[] _previewRules;
        private readonly List<Vector2Int> _ghostCells = new();
        private readonly IDisposable _figureChangedSubscription;

        public GhostFigure(FigureBoard board, List<IBoardRule> rules)
        {
            _board = board;
            _previewRules = rules.OfType<ILandingPreviewRule>().ToArray();
            _figureChangedSubscription = _board.FigureChanged.Subscribe(OnFigureChanged);
        }

        private void OnFigureChanged()
        {
            ClearGhostTiles();

            if (_board.ActiveFigure == null)
                return;

            Vector2Int position = _board.GetDropPosition();

            if (position == _board.ActiveFigure.Position)
                return;

            Vector2Int[] cells = _board.ActiveFigure.Cells;

            foreach (ILandingPreviewRule rule in _previewRules)
            {
                (position, cells) = rule.PreviewLanding(_board, position, cells);
            }

            foreach (Vector2Int cell in cells)
            {
                Vector2Int target = position + cell;

                if (_board.GetTile(target).Color.Value != TileColor.None)
                    continue;

                _board.SetTileColor(target, TileColor.Ghost);
                _ghostCells.Add(target);
            }
        }

        private void ClearGhostTiles()
        {
            foreach (Vector2Int cell in _ghostCells)
            {
                if (_board.GetTile(cell).Color.Value == TileColor.Ghost)
                    _board.SetTileColor(cell, TileColor.None);
            }

            _ghostCells.Clear();
        }

        public void Dispose()
        {
            _figureChangedSubscription?.Dispose();
        }
    }
}