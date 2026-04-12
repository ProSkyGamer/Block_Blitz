#region

using System;
using UnityEngine.InputSystem;
using Zenject;

#endregion

public class KeyboardInput : ITetrisInput, IInitializable, IDisposable
{
    private readonly GameInputActions _actions;

    public KeyboardInput(GameInputActions actions)
    {
        _actions = actions;
    }

    #region Events

    public event Action MoveLeft;
    public event Action MoveRight;
    public event Action MoveDown;
    public event Action DropFigure;
    public event Action RotateRight;
    public event Action RotateLeft;

    #endregion

    public void Initialize()
    {
        _actions.Keyboard.MoveLeft.performed += MoveLeft_Performed;
        _actions.Keyboard.MoveRight.performed += MoveRight_Performed;
        _actions.Keyboard.MoveDown.performed += MoveDown_Performed;
        _actions.Keyboard.LockFigure.performed += LockFigure_Performed;
        _actions.Keyboard.RotateRight.performed += RotateRight_Performed;
        _actions.Keyboard.RotateLeft.performed += RotateLeft_Performed;
    }

    private void MoveLeft_Performed(InputAction.CallbackContext obj)
    {
        MoveLeft?.Invoke();
    }

    private void MoveRight_Performed(InputAction.CallbackContext obj)
    {
        MoveRight?.Invoke();
    }

    private void MoveDown_Performed(InputAction.CallbackContext obj)
    {
        MoveDown?.Invoke();
    }

    private void LockFigure_Performed(InputAction.CallbackContext obj)
    {
        DropFigure?.Invoke();
    }

    private void RotateRight_Performed(InputAction.CallbackContext obj)
    {
        RotateRight?.Invoke();
    }

    private void RotateLeft_Performed(InputAction.CallbackContext obj)
    {
        RotateLeft?.Invoke();
    }

    public void Dispose()
    {
        _actions.Keyboard.MoveLeft.performed -= MoveLeft_Performed;
        _actions.Keyboard.MoveRight.performed -= MoveRight_Performed;
        _actions.Keyboard.MoveDown.performed -= MoveDown_Performed;
        _actions.Keyboard.LockFigure.performed -= LockFigure_Performed;
        _actions.Keyboard.RotateRight.performed -= RotateRight_Performed;
        _actions.Keyboard.RotateLeft.performed -= RotateLeft_Performed;
    }
}