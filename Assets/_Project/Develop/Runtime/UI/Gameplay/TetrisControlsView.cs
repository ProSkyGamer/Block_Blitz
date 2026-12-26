using System;
using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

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

        private void Awake()
        {
            _leftButton.onClick.AddListener(OnLeft);
            _rightButton.onClick.AddListener(OnRight);
            _downButton.onClick.AddListener(OnDown);
            _dropButton.onClick.AddListener(OnDrop);
            _rotateLeftButton.onClick.AddListener(OnRotateLeft);
            _rotateRightButton.onClick.AddListener(OnRotateRight);
        }

        private void OnDestroy()
        {
            _leftButton.onClick.RemoveListener(OnLeft);
            _rightButton.onClick.RemoveListener(OnRight);
            _downButton.onClick.RemoveListener(OnDown);
            _dropButton.onClick.RemoveListener(OnDrop);
            _rotateLeftButton.onClick.RemoveListener(OnRotateLeft);
            _rotateRightButton.onClick.RemoveListener(OnRotateRight);
        }

        private void OnLeft() => LeftClicked?.Invoke();
        private void OnRight() => RightClicked?.Invoke();
        private void OnDown() => DownClicked?.Invoke();
        private void OnDrop() => DropClicked?.Invoke();
        private void OnRotateLeft() => RotateLeftClicked?.Invoke();
        private void OnRotateRight() => RotateRightClicked?.Invoke();
    }
}
