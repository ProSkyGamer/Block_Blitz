#region

using System.Threading;
using Cysharp.Threading.Tasks;
using Runtime.Utility.SceneManagement;

#endregion

namespace Runtime.MainMenu.Infrastructure.EntryPoint
{
    public class MainMenuBootstrap : SceneBootstrap
    {
        public override async UniTask InitializeAsync(CancellationToken token)
        {
            await UniTask.CompletedTask;
        }

        public override void Run()
        {
        }
    }
}