#region

using System.Collections.Generic;
using System.Linq;
using Runtime.Configs.Gameplay;
using Runtime.Configs.Gameplay.Rules;
using Runtime.Gameplay.Features.Minigames.Board;
using Runtime.Gameplay.Features.Minigames.Board.Rules;
using Runtime.Gameplay.Features.Tiles;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris.Rules
{
    public class RandomStartingRowsRule : IGameStartRule
    {
        private readonly RandomStartingRowsRuleConfig _settings;
        private readonly FiguresConfig _figures;

        public RandomStartingRowsRule(RandomStartingRowsRuleConfig settings, FiguresConfig figures)
        {
            _settings = settings;
            _figures = figures;
        }

        public void OnGameStart(FigureBoard board)
        {
            TileColor[] colors = _figures.Figures.Select(figure => figure.Color)
                .Where(color => color != TileColor.None && color != TileColor.Ghost)
                .Distinct()
                .ToArray();

            if (colors.Length == 0)
                return;

            int height = Mathf.Clamp(_settings.BottomRowCount, 0, board.Size.y);
            List<Vector2Int> available = new();

            for (int y = 0; y < height; y++)
            for (int x = 0; x < board.Size.x; x++)
            {
                Vector2Int cell = new(x, y);
                ITile tile = board.GetTile(cell);

                if (tile.IsBlocked == false && tile.IsOccupied == false)
                    available.Add(cell);
            }

            int count = Mathf.Min(available.Count, _settings.TotalBlocks);

            for (int i = 0; i < count; i++)
            {
                int index = Random.Range(0, available.Count);
                Vector2Int cell = available[index];
                available[index] = available[available.Count - 1];
                available.RemoveAt(available.Count - 1);
                board.SetTileColor(cell, colors[Random.Range(0, colors.Length)]);
            }
        }
    }
}