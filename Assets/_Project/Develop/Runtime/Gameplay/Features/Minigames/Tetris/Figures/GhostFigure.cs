#region

using System;
using System.Collections.Generic;
using Runtime.Gameplay.Features.Tiles;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris.Figures
{
    public class GhostFigure : IDisposable
    {
        private readonly TetrisBoard _board;
        private readonly TetrisSettings _settings;
        private readonly List<Vector2Int> _ghostCells = new();
        private readonly IDisposable _figureChangedSubscription;

        public GhostFigure(TetrisBoard board, TetrisSettings settings)
        {
            _board = board;
            _settings = settings;
            _figureChangedSubscription = _board.FigureChanged.Subscribe(Refresh);
        }

        public void Dispose()
        {
            _figureChangedSubscription?.Dispose();
        }

        private void Refresh()
        {
            ClearGhostTiles();

            if (_settings.IsShowingGhost == false || _board.ActiveFigure == null)
                return;

            Vector2Int position = _board.GetDropPosition();

            foreach (Vector2Int cell in _board.ActiveFigure.Cells)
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
    }
}
