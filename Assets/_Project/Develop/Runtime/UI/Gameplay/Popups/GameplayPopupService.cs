using System;
using Runtime.Gameplay.Features.Minigames;
using Runtime.UI.Core;
using UnityEngine;

namespace Runtime.UI.Gameplay.Popups
{
    public class GameplayPopupService : PopupService
    {
        private readonly GameplayUIRoot _root;

        protected override Transform PopupLayer => _root.PopupsLayer;

        public GameplayPopupService(ViewFactory views, ProjectPresentersFactory presenters, GameplayUIRoot root)
            : base(views, presenters)
        {
            _root = root;
        }

        public void ShowResult(GameOverReason reason, Action restart, Action returnToMenu)
        {
            string id = reason == GameOverReason.Win ? ViewIDs.WinPopup : ViewIDs.DefeatPopup;
            GameResultPopupView view = ViewFactory.CreateView<GameResultPopupView>(id, PopupLayer);
            GameResultPopupPresenter presenter = ProjectPresentersFactory.CreateGameResultPopup(view, returnToMenu);
            OnPopupCreated(presenter, view, restart);
        }
    }
}
