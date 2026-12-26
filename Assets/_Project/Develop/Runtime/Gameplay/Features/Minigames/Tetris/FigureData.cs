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
        public TileColor Color;
        public Vector2Int[] FigureCells;
    }
}