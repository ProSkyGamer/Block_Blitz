#region

using System;

#endregion

public interface ITetrisInput
{
    public event Action MoveRight;
    public event Action MoveLeft;
    public event Action MoveDown;
    public event Action DropFigure;
    public event Action RotateRight;
    public event Action RotateLeft;
}