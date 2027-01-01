using Runtime.Utility.Conditions;

namespace Runtime.Gameplay.Features.Minigames.Board.Results
{
    public class BoardResult : IGameResult
    {
        private readonly ICondition[] _winConditions;
        private readonly ICondition[] _lossConditions;

        public BoardResult(ICondition[] winConditions, ICondition[] lossConditions)
        {
            _winConditions = winConditions;
            _lossConditions = lossConditions;
        }

        public bool IsWon()
        {
            foreach (ICondition condition in _winConditions)
            {
                if (condition.Evaluate() == false)
                    return false;
            }

            return _winConditions.Length > 0;
        }

        public bool IsLost()
        {
            foreach (ICondition condition in _lossConditions)
            {
                if (condition.Evaluate())
                    return true;
            }

            return false;
        }
    }
}
