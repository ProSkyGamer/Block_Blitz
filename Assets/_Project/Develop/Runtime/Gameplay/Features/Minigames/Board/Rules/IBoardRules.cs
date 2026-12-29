#region

using Runtime.Gameplay.Features.Minigames.Board.Figures;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Board.Rules
{
    public interface IBoardRule
    {
    }

    public interface IGameStartRule : IBoardRule
    {
        public void OnGameStart(FigureBoard board);
    }

    public interface IFigureSpawnedRule : IBoardRule
    {
        public void OnFigureSpawned(FigureBoard board);
    }

    public interface ILandingPreviewRule : IBoardRule
    {
        // Return the projected footprint without changing the board or the input cells.
        (Vector2Int Position, Vector2Int[] Cells) PreviewLanding(
            FigureBoard board, Vector2Int position, Vector2Int[] cells);
    }

    public interface IFigureLandedRule : IBoardRule
    {
        // Before the figure is fixed, so it can be transformed. It is already on the grid.
        // Return true to keep it in play instead of locking it
        public bool OnFigureLanded(FigureBoard board);
    }

    public interface IFigureMergeRule : IBoardRule
    {
        int Merge(FigureBoard board, Figure figure);
    }

    public interface IFigureLockedRule : IBoardRule
    {
        public void OnFigureLocked(FigureBoard board, Figure figure);
    }

    public interface ILinesClearedRule : IBoardRule
    {
        public void OnLinesCleared(FigureBoard board, int count);
    }

    public interface IBoardTickRule : IBoardRule
    {
        public void OnTick(FigureBoard board, float deltaTime);
    }
}
