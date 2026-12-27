using System;
using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using Runtime.Gameplay.Features.Tiles;
using UnityEngine;

namespace Runtime.Gameplay.Features.Minigames.Tetris
{
    [Serializable]
    public class FigureData
    {
        public FigureType FigureType;
        public TileColor Color = TileColor.Blue;
        public Vector2Int GridSize = new(4, 4);
        public Vector2Int[] FigureCells = Array.Empty<Vector2Int>();
    }
}
