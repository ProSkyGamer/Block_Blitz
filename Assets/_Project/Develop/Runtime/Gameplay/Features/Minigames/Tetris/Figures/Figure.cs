#region

using System.Linq;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris.Figures
{
    public class Figure
    {
        public FigureData Data { get; private set; }
        public Vector2Int Position { get; set; }
        public Vector2Int[] Cells { get; private set; }
        public int RotationIndex { get; private set; }

        public Figure(FigureData data, Vector2Int position)
            : this(data, position, (Vector2Int[])data.FigureCells.Clone())
        {
        }

        internal Figure(FigureData data, Vector2Int position, Vector2Int[] cells)
        {
            Data = data;
            Position = position;
            Cells = cells;
        }

        public void ChangeShape(FigureData data)
        {
            Data = data;
            Cells = (Vector2Int[])data.FigureCells.Clone();
            RotationIndex = 0;
        }

        // direction: 1 is clockwise, -1 is counterclockwise
        public Vector2Int[] GetRotatedCells(int direction)
        {
            int offset = Data.FigureType is FigureType.I or FigureType.O ? 1 : 0;

            return Cells
                .Select(c => direction > 0
                    ? new Vector2Int(c.y, offset - c.x)
                    : new Vector2Int(offset - c.y, c.x))
                .ToArray();
        }

        public void ApplyRotation(Vector2Int[] cells, int direction)
        {
            Cells = cells;
            RotationIndex = (RotationIndex + direction + 4) % 4;
        }
    }
}