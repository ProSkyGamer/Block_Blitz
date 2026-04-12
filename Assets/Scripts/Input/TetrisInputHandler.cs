#region

using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

#endregion

public class TetrisInputHandler : IInitializable, IDisposable
{
    private readonly List<ITetrisInput> _tetrisInputs = new();
    private readonly TetrisBoardBasic _tetrisBoardBasic;

    public TetrisInputHandler(List<ITetrisInput> tetrisInputs, TetrisBoardBasic tetrisBoard)
    {
        _tetrisInputs.AddRange(tetrisInputs);
        _tetrisBoardBasic = tetrisBoard;
    }

    public void Initialize()
    {
        foreach (var tetrisInput in _tetrisInputs)
        {
            tetrisInput.MoveRight += TetrisInput_OnMoveRight;
            tetrisInput.MoveLeft += TetrisInput_OnMoveLeft;
            tetrisInput.MoveDown += TetrisInput_OnMoveDown;
            tetrisInput.DropFigure += TetrisInput_OnDropFigure;
            tetrisInput.RotateRight += TetrisInput_OnRotateRight;
            tetrisInput.RotateLeft += TetrisInput_OnRotateLeft;
        }
    }

    private void TetrisInput_OnMoveRight()
    {
        _tetrisBoardBasic.GetCurrentActiveFigure().Move(Vector2Int.right);
    }

    private void TetrisInput_OnMoveLeft()
    {
        _tetrisBoardBasic.GetCurrentActiveFigure().Move(Vector2Int.left);
    }

    private void TetrisInput_OnMoveDown()
    {
        _tetrisBoardBasic.GetCurrentActiveFigure().Move(Vector2Int.down);
    }

    private void TetrisInput_OnDropFigure()
    {
        _tetrisBoardBasic.GetCurrentActiveFigure().HardDrop();
    }

    private void TetrisInput_OnRotateRight()
    {
        _tetrisBoardBasic.GetCurrentActiveFigure().Rotate(Vector2Int.right);
    }

    private void TetrisInput_OnRotateLeft()
    {
        _tetrisBoardBasic.GetCurrentActiveFigure().Rotate(Vector2Int.left);
    }

    public void Dispose()
    {
        foreach (var tetrisInput in _tetrisInputs)
        {
            tetrisInput.MoveRight -= TetrisInput_OnMoveRight;
            tetrisInput.MoveLeft -= TetrisInput_OnMoveLeft;
            tetrisInput.MoveDown -= TetrisInput_OnMoveDown;
            tetrisInput.DropFigure -= TetrisInput_OnDropFigure;
            tetrisInput.RotateRight -= TetrisInput_OnRotateRight;
            tetrisInput.RotateLeft -= TetrisInput_OnRotateLeft;
        }
    }
}