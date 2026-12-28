using System;
using Runtime.Configs.Gameplay;
using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Runtime.UI.Gameplay
{
    public class TetrisControlsView : MonoBehaviour, IView
    {
        public event Action LeftClicked;
        public event Action RightClicked;
        public event Action DownClicked;
        public event Action DropClicked;
        public event Action RotateLeftClicked;
        public event Action RotateRightClicked;

        [SerializeField] private Button _leftButton;
        [SerializeField] private Button _rightButton;
        [SerializeField] private Button _downButton;
        [SerializeField] private Button _dropButton;
        [SerializeField] private Button _rotateLeftButton;
        [SerializeField] private Button _rotateRightButton;

        [Inject]
        private void Initialize(GameplayInputConfig config)
        {
            RepeatingButton.Attach(_leftButton, config.MoveLeft, OnLeft);
            RepeatingButton.Attach(_rightButton, config.MoveRight, OnRight);
            RepeatingButton.Attach(_downButton, config.MoveDown, OnDown);
            RepeatingButton.Attach(_dropButton, config.Drop, OnDrop);
            RepeatingButton.Attach(_rotateLeftButton, config.RotateLeft, OnRotateLeft);
            RepeatingButton.Attach(_rotateRightButton, config.RotateRight, OnRotateRight);
        }

        public void SetDownVisible(bool visible) => _downButton.gameObject.SetActive(visible);

        private void OnLeft() => LeftClicked?.Invoke();
        private void OnRight() => RightClicked?.Invoke();
        private void OnDown() => DownClicked?.Invoke();
        private void OnDrop() => DropClicked?.Invoke();
        private void OnRotateLeft() => RotateLeftClicked?.Invoke();
        private void OnRotateRight() => RotateRightClicked?.Invoke();
    }
}
