using System.Collections.Generic;
using System.Linq;
using Runtime.Configs.Gameplay.Conditions;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Features.Minigames.Board;
using Runtime.Gameplay.Features.Minigames.Board.Results;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.UI.Gameplay.Conditions;

namespace Runtime.UI.Gameplay.Screen
{
    public class GameplayScreenPresenter : IPresenter
    {
        private readonly GameplayScreenView _view;
        private readonly GameplayPresentersFactory _presentersFactory;
        private readonly ViewFactory _viewFactory;
        private readonly BoardConditionSet _conditions;
        private readonly MinigameBase _game;
        private readonly BoardScoreSystem _scoring;
        private readonly List<IPresenter> _presenters = new();

        public GameplayScreenPresenter(GameplayScreenView view, GameplayPresentersFactory presentersFactory,
            ViewFactory viewFactory, BoardConditionSet conditions, MinigameBase game, BoardScoreSystem scoring = null)
        {
            _view = view;
            _presentersFactory = presentersFactory;
            _viewFactory = viewFactory;
            _conditions = conditions;
            _game = game;
            _scoring = scoring;
        }

        public void Initialize()
        {
            bool required = _conditions.WinConditions.Any(win => win.Config is RequiredTilesWinConditionConfig);
            bool forbidden = _conditions.LossConditions.Any(loss => loss.Config is ForbiddenTilesLossConditionConfig);

            _presenters.Add(_presentersFactory.CreateBoardPresenter(_view.BoardView));
            if (required || forbidden)
                _presenters.Add(_presentersFactory.CreateTilesPresenter(_view.BoardView, required, forbidden));

            _view.ScoreView.gameObject.SetActive(_scoring != null);
            if (_scoring != null)
                _presenters.Add(_presentersFactory.CreateScorePresenter(_view.ScoreView));

            AddTileCounter(_view.RequiredTilesView, required, required: true);
            AddTileCounter(_view.ForbiddenTilesView, forbidden, required: false);

            if (_view.ConditionTabs != null)
            {
                bool visible = _conditions.WinConditions.Count + _conditions.LossConditions.Count > 0;
                _view.ConditionTabs.gameObject.SetActive(visible);
                if (visible)
                    _presenters.Add(new ConditionTabsPresenter(_view.ConditionTabs, _conditions,
                        _presentersFactory, _viewFactory, _game.Started));
            }

            bool countdown = _game.GameTimer.IsEndless == false;
            _view.TimerView.ChangeVisibility(countdown);
            if (countdown)
                _presenters.Add(_presentersFactory.CreateTimerPresenter(_view.TimerView));

            _presenters.Add(_presentersFactory.CreateNextFigurePresenter(_view.NextFigureView));
            _presenters.Add(_presentersFactory.CreateControlsPresenter(_view.ControlsView));

            foreach (IPresenter presenter in _presenters)
                presenter.Initialize();
        }

        private void AddTileCounter(IconTextView view, bool visible, bool required)
        {
            if (view == null)
                return;

            view.gameObject.SetActive(visible);
            if (visible)
                _presenters.Add(_presentersFactory.CreateTileCountPresenter(view, required));
        }

        public void Dispose()
        {
            foreach (IPresenter presenter in _presenters)
                presenter.Dispose();

            _presenters.Clear();
        }
    }
}
