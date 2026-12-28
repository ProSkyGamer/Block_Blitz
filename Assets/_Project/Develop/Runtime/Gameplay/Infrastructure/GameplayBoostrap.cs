#region

using System.Threading;
using Cysharp.Threading.Tasks;
using Runtime.Gameplay.Features.Minigames;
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
        private bool _ready;

        public override async UniTask InitializeAsync(CancellationToken token)
        {
            await UniTask.CompletedTask;
        }

        public override void Run()
        {
            _minigame.StartGame();
            _ready = true;
        }

        private void Update()
        {
            if (!_ready)
                return;

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                _ready = false;
                _sceneSwitcher.ProcessSwitchTo(Scenes.MainMenu, token: Application.exitCancellationToken).Forget();
                return;
            }

            _minigame.Tick(Time.deltaTime);
        }
    }
}
