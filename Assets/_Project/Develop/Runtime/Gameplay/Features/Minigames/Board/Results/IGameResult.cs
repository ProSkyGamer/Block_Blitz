namespace Runtime.Gameplay.Features.Minigames.Board.Results
{
    public interface IGameResult
    {
        public bool HasReachedTarget();
        public GameOverReason? CheckAfterFigure(FigureBoard board);
        public GameOverReason? CheckOnSpawnBlocked(FigureBoard board);
        public bool IsWinOnTimeOut(FigureBoard board);
    }
}