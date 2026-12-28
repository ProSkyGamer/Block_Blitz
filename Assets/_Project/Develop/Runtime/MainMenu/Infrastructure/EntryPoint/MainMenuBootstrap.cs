#region

using System.Threading;
using Cysharp.Threading.Tasks;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Infrastructure;
using Runtime.Utility.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

#endregion

namespace Runtime.MainMenu.Infrastructure.EntryPoint
{
    public class MainMenuBootstrap : SceneBootstrap
    {
        [Inject] private SceneSwitcherService _sceneSwitcher;
        private bool _canSelect;

        public override UniTask InitializeAsync(CancellationToken token) => UniTask.CompletedTask;

        public override void Run()
        {
            _canSelect = true;
        }

        // Temporary keyboard selector until the main menu UI is ready.
        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (!_canSelect || keyboard == null)
                return;

            if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
                StartGame(GameType.Tetris);
            else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
                StartGame(GameType.Tetrika);
            else if (keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame)
                StartGame(GameType.TetrikaShrink);
        }

        private void StartGame(GameType gameType)
        {
            _canSelect = false;
            _sceneSwitcher.ProcessSwitchTo(Scenes.Gameplay, new GameplaySceneArgs(gameType),
                Application.exitCancellationToken).Forget();
        }

        private void OnGUI()
        {
            if (!_canSelect)
                return;

            Rect panel = new((Screen.width - 260) / 2f, (Screen.height - 132) / 2f, 260, 132);
            GUILayout.BeginArea(panel, GUI.skin.box);
            GUILayout.Label("Choose a minigame");
            GUILayout.Space(8);
            GUILayout.Label("1    Tetris");
            GUILayout.Label("2    Tetrika");
            GUILayout.Label("3    Tetrika Shrink");
            GUILayout.EndArea();
        }
    }
}
