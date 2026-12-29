using System;
using System.Collections.Generic;
using Runtime.Gameplay.Features.Minigames.Board.Figures;
using Runtime.Gameplay.Features.Tiles;
using UnityEngine;
using UnityEngine.Serialization;

namespace Runtime.Configs.Gameplay
{
    [Serializable]
    public class FigureData
    {
        [SerializeField, FormerlySerializedAs("FigureType")] private FigureType _figureType;
        [SerializeField, FormerlySerializedAs("Color")] private TileColor _color = TileColor.Blue;
        [SerializeField, FormerlySerializedAs("GridSize")] private Vector2Int _gridSize = new(4, 4);
        [SerializeField, FormerlySerializedAs("FigureCells")] private Vector2Int[] _figureCells = Array.Empty<Vector2Int>();

        public FigureType FigureType => _figureType;
        public TileColor Color => _color;
        public Vector2Int GridSize => _gridSize;
        public IReadOnlyList<Vector2Int> FigureCells => Array.AsReadOnly(_figureCells);

        public FigureData(FigureType type, TileColor color, Vector2Int gridSize, Vector2Int[] cells)
        {
            _figureType = type;
            _color = color;
            _gridSize = gridSize;
            _figureCells = (Vector2Int[])cells.Clone();
        }
    }
}
