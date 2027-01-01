using System;
using Runtime.UI.Core;
using Runtime.Utility.Conditions;

namespace Runtime.UI.Gameplay.Conditions
{
    public class ConditionPresenter : IPresenter
    {
        private readonly ConditionRowView _view;
        private readonly IReactiveCondition<int> _condition;
        private readonly string _label;
        private readonly bool _countdown;
        private readonly ConditionRowState _fulfilledState;
        private IDisposable _subscription;

        public ConditionPresenter(ConditionRowView view, IReactiveCondition<int> condition, string label,
            ConditionRowState fulfilledState, bool countdown = false)
        {
            _view = view;
            _label = label;
            _countdown = countdown;
            _condition = condition;
            _fulfilledState = fulfilledState;
        }

        public void Initialize()
        {
            _subscription = _condition.Progress.Subscribe(OnProgressChanged);
            Refresh(_condition.Progress.Value);
        }

        private void OnProgressChanged((int Current, bool Fulfilled) previous, (int Current, bool Fulfilled) current)
        {
            Refresh(current);
        }

        private void Refresh((int Current, bool Fulfilled) progress)
        {
            ConditionRowState state = progress.Fulfilled ? _fulfilledState : ConditionRowState.Pending;
            if (_countdown)
                _view.SetState($"{_label} ({progress.Current}s left)", state);
            else
                _view.SetProgress(_label, progress.Current, _condition.Target, state);
        }

        public void Dispose()
        {
            _subscription?.Dispose();
        }
    }
}
