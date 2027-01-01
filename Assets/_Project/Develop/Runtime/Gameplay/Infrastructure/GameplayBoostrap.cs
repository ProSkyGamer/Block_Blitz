#region

using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Runtime.Gameplay.Features.Minigames;
using Runtime.UI.Gameplay.Popups;
using Runtime.Utility.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

#endregion

namespace Runtime.Gameplay.Infrastructure
{
    public class GameplayBoostrap : SceneBootstrap
    {
        [Inject] private MinigameBase _minigame;
        [Inject] private SceneSwitcherService _sceneSwitcher;
        [Inject] private GameplayPopupService _popups;

        private IDisposable _finishedSubscription;
        private bool _ready;

        public override async UniTask InitializeAsync(CancellationToken token)
        {
            await UniTask.CompletedTask;
        }

        public override void Run()
        {
            _finishedSubscription = _minigame.Finished.Subscribe(OnGameFinished);
            _ready = true;
            _minigame.StartGame();
        }

        private void Update()
        {
            if (_ready == false)
                return;

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                ReturnToMenu();
                return;
            }

            _minigame.Tick(Time.deltaTime);
        }

        private void OnGameFinished(GameOverReason reason, int elapsedSeconds)
        {
            _popups.ShowResult(reason, RestartGame, ReturnToMenu);
        }

        private void RestartGame()
        {
            if (_ready)
                _minigame.StartGame();
        }

        private void ReturnToMenu()
        {
            if (_ready == false)
                return;

            _ready = false;
            _sceneSwitcher.ProcessSwitchTo(Scenes.MainMenu, token: Application.exitCancellationToken).Forget();
        }

        private void OnDestroy()
        {
            _finishedSubscription?.Dispose();
        }
    }
}
