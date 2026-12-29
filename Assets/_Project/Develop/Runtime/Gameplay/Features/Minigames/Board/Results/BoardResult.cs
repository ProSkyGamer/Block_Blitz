namespace Runtime.Gameplay.Features.Minigames.Board.Results
{
    public class BoardResult : IGameResult
    {
        public virtual GameOverReason? CheckAfterFigure(FigureBoard board)
        {
            return null;
        }

        public virtual GameOverReason? CheckOnSpawnBlocked(FigureBoard board)
        {
            return GameOverReason.Failed;
        }

        public virtual bool IsWinOnTimeOut(FigureBoard board)
        {
            return false;
        }
    }
}