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
            _subscriptions.Add(_restarted.Subscribe(OnRestarted));
            _subscriptions.Add(_timer.SecondPassed.Subscribe(OnSecondPassed));
            _subscriptions.Add(_timer.Finished.Subscribe(OnFinished));
            OnRestarted();
        }

        private void OnSecondPassed(int seconds)
        {
            _view.SetSeconds(seconds);
        }

        private void OnFinished()
        {
            _view.SetSeconds(0);
        }

        private void OnRestarted()
        {
            _view.ResetTimer(Mathf.CeilToInt(_timer.Duration));
        }

        public void Dispose()
        {
            foreach (IDisposable subscription in _subscriptions)
            {
                subscription.Dispose();
            }

            _subscriptions.Clear();
        }
    }
}
