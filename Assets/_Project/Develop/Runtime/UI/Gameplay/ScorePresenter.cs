using Runtime.UI.CommonView;
using Runtime.Utilities.Reactive;

namespace Runtime.UI.Gameplay
{
    public class ScorePresenter : DoubleTextPresenter<int>
    {
        private readonly DoubleTextView _scoreView;
        private readonly int _target;

        public ScorePresenter(DoubleTextView view, IReadonlyVariable<int> score, int target)
            : base(view, score, "SCORE")
        {
            _scoreView = view;
            _target = target;
        }

        protected override void UpdateValue(int value)
        {
            _scoreView.SetValue(_target > 0 ? $"{value} / {_target}" : value.ToString());
        }
    }
}
