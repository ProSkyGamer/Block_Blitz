#region

using Runtime.UI.CommonView;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.UI
{
    public class ProjectPresentersFactory
    {
        public DoubleTextPresenter<T> CreateDoubleTextPresenter<T>(DoubleTextView view, IReadonlyVariable<T> variable, string name)
        {
            return new DoubleTextPresenter<T>(view, variable, name);
        }
    }
}