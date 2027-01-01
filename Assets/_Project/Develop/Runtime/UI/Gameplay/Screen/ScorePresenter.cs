using Runtime.UI.CommonView;
using Runtime.Utilities.Reactive;

namespace Runtime.UI.Gameplay.Screen
{
    public class ScorePresenter : DoubleTextPresenter<int>
    {
        public ScorePresenter(DoubleTextView view, IReadonlyVariable<int> score)
            : base(view, score, "SCORE")
        {
        }
    }
}
