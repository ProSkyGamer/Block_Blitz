#region

using System.Threading;
using Cysharp.Threading.Tasks;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Utility.SceneManagement;
using UnityEngine;
using Zenject;

#endregion

namespace Runtime.Gameplay.Infrastructure
{
    public class GameplayBoostrap : SceneBootstrap
    {
        [Inject] private MinigameBase _minigame;

        public override async UniTask InitializeAsync(CancellationToken token)
        {
            await UniTask.CompletedTask;
        }

        public override void Run()
        {
            _minigame.StartGame();
        }

        private void Update()
        {
            _minigame.Tick(Time.deltaTime);
        }
    }
}
