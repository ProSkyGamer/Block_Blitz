#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using Runtime.Gameplay.Features.Minigames.Tetris.Rules;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris
{
    //TODO create an abstract class from part this
    public class TetrisController : IDisposable
    {
        private readonly TetrisBoard _board;
        private readonly FigureSpawner _spawner;
        private readonly FigureFaller _faller;
        private readonly TetrisSettings _settings;
        private readonly List<IBoardRule> _rules;
        private readonly IDisposable _landedSubscription;

        private readonly ReactiveEvent _figureSettled = new();
        private readonly ReactiveEvent _spawnBlocked = new();

        private bool _isActive;

        public IReadonlyEvent FigureSettled => _figureSettled;
        public IReadonlyEvent SpawnBlocked => _spawnBlocked;

        private bool CanControl => _isActive && _board.ActiveFigure != null;

        public TetrisController(
            TetrisBoard board,
            FigureSpawner spawner,
            FigureFaller faller,
            TetrisSettings settings,
            List<IBoardRule> rules)
        {
            _board = board;
            _spawner = spawner;
            _faller = faller;
            _settings = settings;
            _rules = rules;

            _landedSubscription = _faller.Landed.Subscribe(LockFigure);
        }

        public void Dispose()
        {
            _landedSubscription?.Dispose();
        }

        public void Start()
        {
            _board.Reset();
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

            _faller.Tick(deltaTime);

            foreach (IBoardTickRule rule in Rules<IBoardTickRule>())
            {
                if (_isActive)
                    rule.OnTick(_board, deltaTime);
            }
        }

        public void Move(Vector2Int delta)
        {
            if (CanControl)
                _board.TryMove(delta);
        }

        public void Rotate(int direction)
        {
            if (CanControl)
                _board.TryRotate(direction);
        }

        public void HardDrop()
        {
            if (CanControl == false)
                return;

            _board.DropFigure();
            LockFigure();
        }

        private void SpawnFigure()
        {
            if (_spawner.TrySpawnNext() == false)
            {
                _spawnBlocked.Invoke();

                return;
            }

            _faller.Restart();

            foreach (IFigureSpawnedRule rule in Rules<IFigureSpawnedRule>())
            {
                rule.OnFigureSpawned(_board);
            }
        }

        private void LockFigure()
        {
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
                _faller.Restart();

                return;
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
    }
}
