namespace Runtime.Gameplay.Features.Minigames.Tetris.Results
{
    public interface ITetrisResult
    {
        public GameOverReason? CheckAfterFigure(TetrisBoard board);
        public GameOverReason? CheckOnSpawnBlocked(TetrisBoard board);
        public bool IsWinOnTimeOut(TetrisBoard board);
    }
}