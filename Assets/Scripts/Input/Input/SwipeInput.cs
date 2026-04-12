#region

using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

#endregion

public class SwipeInput : ITetrisInput, IInitializable, IDisposable
{
    private readonly GameInputActions _gameInputActions;

    public SwipeInput(GameInputActions gameInputActions)
    {
        _gameInputActions = gameInputActions;
    }

    #region Events

    public event Action MoveRight;
    public event Action MoveLeft;
    public event Action MoveDown;
    public event Action DropFigure;
    public event Action RotateRight;
    public event Action RotateLeft;

    #endregion

    private float _swipeDistanceForMovement = 50f;
    private float _swipeDistanceForRotatingPiece = 250f;
    private float _swipeDistanceForDroppingPiece = 500f;
    private readonly Vector2 _targetResolution = new(1080, 1920);

    public void Initialize()
    {
        _swipeDistanceForMovement *= Screen.width / _targetResolution.x;
        _swipeDistanceForRotatingPiece *= Screen.width / _targetResolution.x;
        _swipeDistanceForDroppingPiece *= Screen.height / _targetResolution.y;

        _gameInputActions.Touch.Swipe.performed += Swipe_Performed;
    }

    private void Swipe_Performed(InputAction.CallbackContext obj)
    {
        WaitTillSwipeEndAsync().Forget();
    }

    private async UniTaskVoid WaitTillSwipeEndAsync()
    {
        var touchInitialPosition = _gameInputActions.Touch.TouchPosition.ReadValue<Vector2>();

        await UniTask.WaitUntil(() => !_gameInputActions.Touch.TouchPosition.IsPressed());

        var touchEndingPosition = _gameInputActions.Touch.TouchPosition.ReadValue<Vector2>();
        var touchDelta = touchEndingPosition - touchInitialPosition;

        if (touchDelta.x > touchDelta.y)
        {
            if (touchDelta.x < 0)
            {
                touchDelta.x = -touchDelta.x;

                if (touchDelta.x >= _swipeDistanceForMovement && touchDelta.x < _swipeDistanceForRotatingPiece)
                    MoveLeft?.Invoke();
                else if (touchDelta.x >= _swipeDistanceForRotatingPiece)
                    RotateLeft?.Invoke();
            }
            else
            {
                if (touchDelta.x >= _swipeDistanceForMovement && touchDelta.x < _swipeDistanceForRotatingPiece)
                    MoveDown?.Invoke();
                else if (touchDelta.x >= _swipeDistanceForRotatingPiece)
                    RotateRight?.Invoke();
            }
        }
        else
        {
            if (touchDelta.y < 0)
            {
                touchDelta.y = -touchDelta.y;

                if (touchDelta.y >= _swipeDistanceForMovement && touchDelta.x < _swipeDistanceForRotatingPiece)
                    MoveDown?.Invoke();
                else if (touchDelta.x >= _swipeDistanceForDroppingPiece)
                    DropFigure?.Invoke();
            }
        }
    }

    public void Dispose()
    {
        _gameInputActions.Touch.Swipe.performed -= Swipe_Performed;
    }
}