#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Minigames.Board.Figures;
using Runtime.Gameplay.Features.Minigames.Board.Rules;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Input;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Board
{
    public class BoardController : IDisposable
    {
        private readonly ReactiveEvent _figureSettled = new();
        private readonly ReactiveEvent _spawnBlocked = new();
        private readonly ReactiveEvent _started = new();
        private readonly ReactiveEvent _softDropped = new();
        private readonly ReactiveEvent<int> _hardDropped = new();
        private readonly ReactiveEvent<int, int> _figureLocked = new();
        private readonly ReactiveEvent<int> _linesCleared = new();
        private readonly ReactiveEvent<int> _figuresMerged = new();

        private readonly FigureBoard _board;
        private readonly FigureSpawner _spawner;
        private readonly FigureFaller _faller;
        private readonly BoardSettingsConfig _settings;
        private readonly IInput _input;
        private readonly List<IBoardRule> _rules;
        private readonly IDisposable _landedSubscription;

        private bool _isActive;

        public IReadonlyEvent FigureSettled => _figureSettled;
        public IReadonlyEvent SpawnBlocked => _spawnBlocked;
        public IReadonlyEvent Started => _started;
        public IReadonlyEvent SoftDropped => _softDropped;
        public IReadonlyEvent<int> HardDropped => _hardDropped;
        public IReadonlyEvent<int> FiguresMerged => _figuresMerged;
        public IReadonlyEvent<int, int> FigureLocked => _figureLocked;
        public IReadonlyEvent<int> LinesCleared => _linesCleared;

        public bool DropOnly => _settings.DropOnly;
        public bool ClearsLines => _settings.IsDeletingLines;
        public bool HasMergeRules => _rules.Any(rule => rule is IFigureMergeRule);

        private bool CanControl => _isActive && _board.ActiveFigure != null;

        public BoardController(
            FigureBoard board,
            FigureSpawner spawner,
            BoardSettingsConfig settings,
            IInput input,
            List<IBoardRule> rules,
            FigureFaller faller = null)
        {
            _board = board;
            _spawner = spawner;
            _faller = faller;
            _settings = settings;
            _input = input;
            _rules = rules;

            if (_faller != null)
                _landedSubscription = _faller.Landed.Subscribe(OnFigureLanded);
        }

        public void Start()
        {
            _board.Reset();
            _started.Invoke();
            _spawner.Reset();
            _isActive = true;

            foreach (IGameStartRule rule in Rules<IGameStartRule>())
            {
                rule.OnGameStart(_board);
            }

            _board.NotifyTilesChanged();
            SpawnFigure();
        }

        public void Stop()
        {
            _isActive = false;
        }

        public void Tick(float deltaTime)
        {
            if (_isActive == false)
                return;

            HandleInput();

            if (_isActive == false)
                return;

            _faller?.Tick(deltaTime);

            foreach (IBoardTickRule rule in Rules<IBoardTickRule>())
            {
                if (_isActive)
                    rule.OnTick(_board, deltaTime);
            }
        }

        private void HandleInput()
        {
            if (_input.MoveLeft) Move(Vector2Int.left);
            if (_input.MoveRight) Move(Vector2Int.right);
            if (DropOnly == false && _input.MoveDown) Move(Vector2Int.down);
            if (_input.RotateLeft) Rotate(-1);
            if (_input.RotateRight) Rotate(1);
            if (_input.Drop) HardDrop();
        }

        public void Move(Vector2Int delta)
        {
            if (DropOnly && delta.y != 0)
                return;

            if (CanControl && _board.TryMove(delta) && delta == Vector2Int.down)
                _softDropped.Invoke();
        }

        public void Rotate(int direction)
        {
            if (CanControl)
                _board.TryRotate(direction, DropOnly == false);
        }

        public void HardDrop()
        {
            if (CanControl == false)
                return;

            int startY = _board.ActiveFigure.Position.y;
            _board.DropFigure();
            _hardDropped.Invoke(startY - _board.ActiveFigure.Position.y);
            LockFigure();
        }

        private void SpawnFigure()
        {
            if (_spawner.TrySpawnNext() == false)
            {
                _spawnBlocked.Invoke();

                return;
            }

            _faller?.Restart();

            foreach (IFigureSpawnedRule rule in Rules<IFigureSpawnedRule>())
            {
                rule.OnFigureSpawned(_board);
            }
        }

        private void OnFigureLanded()
        {
            LockFigure();
        }

        private void LockFigure()
        {
            if (CanControl == false)
                return;

            int originalSize = _board.ActiveFigure.Cells.Length;
            bool isKeepingFalling = false;

            foreach (IFigureLandedRule rule in Rules<IFigureLandedRule>())
            {
                if (rule.OnFigureLanded(_board))
                    isKeepingFalling = true;
            }

            if (_isActive == false)
                return;

            if (isKeepingFalling || _board.TryLockFigure(out Figure lockedFigure) == false)
            {
                _faller?.Restart();

                return;
            }

            _figureLocked.Invoke(originalSize, lockedFigure.Cells.Length);

            foreach (IFigureMergeRule rule in Rules<IFigureMergeRule>())
            {
                int count = rule.Merge(_board, lockedFigure);

                if (count > 0)
                    _figuresMerged.Invoke(count);
            }

            foreach (IFigureLockedRule rule in Rules<IFigureLockedRule>())
            {
                rule.OnFigureLocked(_board, lockedFigure);
            }

            _board.NotifyTilesChanged();

            if (_settings.IsDeletingLines)
                ClearLines();

            if (_isActive == false)
                return;

            _figureSettled.Invoke();

            if (_isActive)
                SpawnFigure();
        }

        private void ClearLines()
        {
            _board.ClearFullLines(out int clearedCount);

            if (clearedCount == 0)
                return;

            _linesCleared.Invoke(clearedCount);

            foreach (ILinesClearedRule rule in Rules<ILinesClearedRule>())
            {
                rule.OnLinesCleared(_board, clearedCount);
            }

            _board.NotifyTilesChanged();
        }

        private IEnumerable<T> Rules<T>() where T : IBoardRule
        {
            return _rules.OfType<T>();
        }

        public void Dispose()
        {
            _landedSubscription?.Dispose();
        }
    }
}
