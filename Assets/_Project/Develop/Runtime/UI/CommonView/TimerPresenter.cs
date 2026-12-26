#region

using System;
using System.Collections.Generic;
using Runtime.UI.Core;
using Runtime.Utilities.Reactive;
using Runtime.Utilities.Timers;
using UnityEngine;

#endregion

namespace Runtime.UI.CommonView
{
    public class TimerPresenter : IPresenter
    {
        private readonly TimerView _view;
        private readonly IReadonlyTimer _timer;
        private readonly IReadonlyEvent _restarted;
        private readonly List<IDisposable> _subscriptions = new();

        public TimerPresenter(TimerView view, IReadonlyTimer timer, IReadonlyEvent restarted)
        {
            _view = view;
            _timer = timer;
            _restarted = restarted;
        }

        public void Initialize()
        {
            _view.ChangeVisibility(_timer.IsEndless == false);

            if (_timer.IsEndless) return;

            _view.Build(Mathf.CeilToInt(_timer.Duration));
            _subscriptions.Add(_restarted.Subscribe(OnRestarted));
            _subscriptions.Add(_timer.SecondPassed.Subscribe(seconds => _view.SetSeconds(seconds + 1)));
            _subscriptions.Add(_timer.Finished.Subscribe(() => _view.SetSeconds(0)));
            OnRestarted();
        }

        public void Dispose()
        {
            foreach (IDisposable subscription in _subscriptions)
            {
                subscription.Dispose();
            }

            _subscriptions.Clear();
        }

        private void OnRestarted()
        {
            _view.SetSeconds(Mathf.CeilToInt(_timer.Duration));
        }
    }
}