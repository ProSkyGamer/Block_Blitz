using Runtime.Gameplay.Features.Minigames.Board;
using Runtime.UI.Core;
using UnityEngine;

namespace Runtime.UI.Gameplay.Controls
{
    public class TetrisControlsPresenter : IPresenter
    {
        private readonly TetrisControlsView _view;
        private readonly BoardController _controller;

        public TetrisControlsPresenter(TetrisControlsView view, BoardController controller)
        {
            _view = view;
            _controller = controller;
        }

        public void Initialize()
        {
            _view.SetDownVisible(_controller.DropOnly == false);
            _view.LeftClicked += MoveLeft;
            _view.RightClicked += MoveRight;
            if (_controller.DropOnly == false)
                _view.DownClicked += MoveDown;
            _view.DropClicked += Drop;
            _view.RotateLeftClicked += RotateLeft;
            _view.RotateRightClicked += RotateRight;
        }

        private void MoveLeft() => _controller.Move(Vector2Int.left);
        private void MoveRight() => _controller.Move(Vector2Int.right);
        private void MoveDown() => _controller.Move(Vector2Int.down);
        private void Drop() => _controller.HardDrop();
        private void RotateLeft() => _controller.Rotate(-1);
        private void RotateRight() => _controller.Rotate(1);

        public void Dispose()
        {
            _view.LeftClicked -= MoveLeft;
            _view.RightClicked -= MoveRight;
            _view.DownClicked -= MoveDown;
            _view.DropClicked -= Drop;
            _view.RotateLeftClicked -= RotateLeft;
            _view.RotateRightClicked -= RotateRight;
        }
    }
}
