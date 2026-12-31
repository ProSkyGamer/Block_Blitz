using Runtime.Configs.Gameplay;

namespace Runtime.Gameplay.Features.Minigames.Board.Results
{
    public class BoardResult : IGameResult
    {
        private readonly BoardSettingsConfig _settings;
        private readonly BoardScoreSystem _scoring;

        public BoardResult(BoardSettingsConfig settings, BoardScoreSystem scoring = null)
        {
            _settings = settings;
            _scoring = scoring;
        }

        public bool HasReachedTarget()
        {
            return _settings.TargetScore > 0 && _scoring != null && _scoring.Score.Value >= _settings.TargetScore;
        }

        public virtual GameOverReason? CheckAfterFigure(FigureBoard board)
        {
            return HasReachedTarget() ? GameOverReason.Win : null;
        }

        public virtual GameOverReason? CheckOnSpawnBlocked(FigureBoard board)
        {
            return GameOverReason.Failed;
        }

        public virtual bool IsWinOnTimeOut(FigureBoard board)
        {
            return HasReachedTarget();
        }
    }
}