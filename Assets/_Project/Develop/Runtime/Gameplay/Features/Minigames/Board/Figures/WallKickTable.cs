using UnityEngine;

namespace Runtime.Gameplay.Features.Minigames.Board.Figures
{
    public class WallKickTable
    {
        private readonly Vector2Int[,] _line =
        {
            { new(0, 0), new(-2, 0), new(1, 0), new(-2, -1), new(1, 2) },
            { new(0, 0), new(2, 0), new(-1, 0), new(2, 1), new(-1, -2) },
            { new(0, 0), new(-1, 0), new(2, 0), new(-1, 2), new(2, -1) },
            { new(0, 0), new(1, 0), new(-2, 0), new(1, -2), new(-2, 1) },
            { new(0, 0), new(2, 0), new(-1, 0), new(2, 1), new(-1, -2) },
            { new(0, 0), new(-2, 0), new(1, 0), new(-2, -1), new(1, 2) },
            { new(0, 0), new(1, 0), new(-2, 0), new(1, -2), new(-2, 1) },
            { new(0, 0), new(-1, 0), new(2, 0), new(-1, 2), new(2, -1) }
        };

        private readonly Vector2Int[,] _standard =
        {
            { new(0, 0), new(-1, 0), new(-1, 1), new(0, -2), new(-1, -2) },
            { new(0, 0), new(1, 0), new(1, -1), new(0, 2), new(1, 2) },
            { new(0, 0), new(1, 0), new(1, -1), new(0, 2), new(1, 2) },
            { new(0, 0), new(-1, 0), new(-1, 1), new(0, -2), new(-1, -2) },
            { new(0, 0), new(1, 0), new(1, 1), new(0, -2), new(1, -2) },
            { new(0, 0), new(-1, 0), new(-1, -1), new(0, 2), new(-1, 2) },
            { new(0, 0), new(-1, 0), new(-1, -1), new(0, 2), new(-1, 2) },
            { new(0, 0), new(1, 0), new(1, 1), new(0, -2), new(1, -2) }
        };

        public Vector2Int[,] GetOffsets(FigureType type)
        {
            return type == FigureType.I ? _line : _standard;
        }
    }
}
