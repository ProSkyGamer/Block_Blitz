using System.Collections.Generic;
using Runtime.UI.Core;

namespace Runtime.UI.Gameplay
{
    public class GameplayScreenPresenter : IPresenter
    {
        private readonly GameplayScreenView _view;
        private readonly GameplayPresentersFactory _presentersFactory;
        private readonly List<IPresenter> _presenters = new();

        public GameplayScreenPresenter(GameplayScreenView view, GameplayPresentersFactory presentersFactory)
        {
            _view = view;
            _presentersFactory = presentersFactory;
        }

        public void Initialize()
        {
            _presenters.Add(_presentersFactory.CreateScorePresenter(_view.ScoreView));
            _presenters.Add(_presentersFactory.CreateBoardPresenter(_view.BoardView));
            _presenters.Add(_presentersFactory.CreateTimerPresenter(_view.TimerView));
            _presenters.Add(_presentersFactory.CreateNextFigurePresenter(_view.NextFigureView));
            _presenters.Add(_presentersFactory.CreateControlsPresenter(_view.ControlsView));

            foreach (IPresenter presenter in _presenters)
                presenter.Initialize();
        }

        public void Dispose()
        {
            foreach (IPresenter presenter in _presenters)
                presenter.Dispose();

            _presenters.Clear();
        }
    }
}
