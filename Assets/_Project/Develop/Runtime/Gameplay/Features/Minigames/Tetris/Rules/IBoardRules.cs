#region

using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris.Rules
{
    public interface IBoardRule
    {
    }

    public interface IGameStartRule : IBoardRule
    {
        public void OnGameStart(TetrisBoard board);
    }

    public interface IFigureSpawnedRule : IBoardRule
    {
        public void OnFigureSpawned(TetrisBoard board);
    }

    public interface ILandingPreviewRule : IBoardRule
    {
        // Return the projected footprint without changing the board or the input cells.
        (Vector2Int Position, Vector2Int[] Cells) PreviewLanding(
            TetrisBoard board, Vector2Int position, Vector2Int[] cells);
    }

    public interface IFigureLandedRule : IBoardRule
    {
        // Before the figure is fixed, so it can be transformed. It is already on the grid.
        // Return true to keep it in play instead of locking it
        public bool OnFigureLanded(TetrisBoard board);
    }

    public interface IFigureMergeRule : IBoardRule
    {
        int Merge(TetrisBoard board, Figure figure);
    }

    public interface IFigureLockedRule : IBoardRule
    {
        public void OnFigureLocked(TetrisBoard board, Figure figure);
    }

    public interface ILinesClearedRule : IBoardRule
    {
        public void OnLinesCleared(TetrisBoard board, int count);
    }

    public interface IBoardTickRule : IBoardRule
    {
        public void OnTick(TetrisBoard board, float deltaTime);
    }
}
