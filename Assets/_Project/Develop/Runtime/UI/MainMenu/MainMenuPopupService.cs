using System;
using Runtime.UI.Core;
using Runtime.UI.Gameplay;
using Runtime.Utility.SceneManagement;
using UnityEngine;

namespace Runtime.UI.MainMenu
{
    public class MainMenuPopupService : PopupService
    {
        private readonly GameplayUIRoot _root;
        private readonly SceneSwitcherService _sceneSwitcher;

        protected override Transform PopupLayer => _root.PopupsLayer;

        public MainMenuPopupService(ViewFactory views, ProjectPresentersFactory presenters,
            GameplayUIRoot root, SceneSwitcherService sceneSwitcher) : base(views, presenters)
        {
            _root = root;
            _sceneSwitcher = sceneSwitcher;
        }

        public void ShowLevels(Action onClosed)
        {
            LevelsPopupView view = ViewFactory.CreateView<LevelsPopupView>(ViewIDs.LevelsPopup, PopupLayer);
            LevelsPopupPresenter presenter = ProjectPresentersFactory.CreateLevelsPopup(view, _sceneSwitcher);
            OnPopupCreated(presenter, view, onClosed);
        }
    }
}
