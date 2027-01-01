using System;
using System.Collections.Generic;
using Runtime.Gameplay.Features.Minigames.Board.Results;
using Runtime.UI.Core;
using Runtime.Utilities.Reactive;
using UnityEngine;

namespace Runtime.UI.Gameplay.Conditions
{
    public class ConditionTabsPresenter : IPresenter
    {
        private readonly ConditionTabsView _view;
        private readonly BoardConditionSet _conditions;
        private readonly GameplayPresentersFactory _factory;
        private readonly ViewFactory _viewFactory;
        private readonly IReadonlyEvent _started;
        private readonly List<IPresenter> _rows = new();
        private IDisposable _startedSubscription;

        public ConditionTabsPresenter(ConditionTabsView view, BoardConditionSet conditions,
            GameplayPresentersFactory factory, ViewFactory viewFactory, IReadonlyEvent started)
        {
            _view = view;
            _conditions = conditions;
            _factory = factory;
            _viewFactory = viewFactory;
            _started = started;
        }

        public void Initialize()
        {
            foreach (var win in _conditions.WinConditions)
                _rows.Add(_factory.CreateWinConditionPresenter(CreateRow(_view.WinContainer), win.Config, win.Condition));

            foreach (var loss in _conditions.LossConditions)
                _rows.Add(_factory.CreateLossConditionPresenter(CreateRow(_view.LossContainer), loss.Config, loss.Condition));

            foreach (IPresenter row in _rows)
                row.Initialize();

            _view.WinButton.onClick.AddListener(ShowWins);
            _view.LossButton.onClick.AddListener(ShowLosses);
            _startedSubscription = _started.Subscribe(OnStarted);
            OnStarted();
        }

        private ConditionRowView CreateRow(Transform parent)
        {
            ConditionRowView row = _viewFactory.CreateView<ConditionRowView>(ViewIDs.ConditionRowView, parent);
            row.gameObject.SetActive(true);
            return row;
        }

        private void OnStarted()
        {
            if (_conditions.WinConditions.Count > 0)
                ShowWins();
            else
                ShowLosses();
        }

        private void ShowWins() => _view.SelectTab(true, _conditions.WinConditions.Count == 0);
        private void ShowLosses() => _view.SelectTab(false, _conditions.LossConditions.Count == 0);

        public void Dispose()
        {
            _startedSubscription?.Dispose();
            _view.WinButton.onClick.RemoveListener(ShowWins);
            _view.LossButton.onClick.RemoveListener(ShowLosses);

            foreach (IPresenter row in _rows)
                row.Dispose();

            _rows.Clear();
        }
    }
}
