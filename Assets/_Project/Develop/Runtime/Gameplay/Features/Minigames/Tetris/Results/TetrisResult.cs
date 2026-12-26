namespace Runtime.Gameplay.Features.Minigames.Tetris.Results
{
    public class TetrisResult : ITetrisResult
    {
        public virtual GameOverReason? CheckAfterFigure(TetrisBoard board)
        {
            return null;
        }

        public virtual GameOverReason? CheckOnSpawnBlocked(TetrisBoard board)
        {
            return GameOverReason.Failed;
        }

        public virtual bool IsWinOnTimeOut(TetrisBoard board)
        {
            return false;
        }
    }
}