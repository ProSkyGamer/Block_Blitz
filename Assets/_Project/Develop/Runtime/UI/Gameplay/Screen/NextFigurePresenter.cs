#region

using System;
using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Minigames.Board.Figures;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using UnityEngine;

#endregion

namespace Runtime.UI.Gameplay.Screen
{
    public class NextFigurePresenter : IPresenter
    {
        private readonly GridView _view;
        private readonly FigureSpawner _spawner;
        private readonly TileSpritesConfig _sprites;

        private IDisposable _subscription;

        public NextFigurePresenter(GridView view, FigureSpawner spawner, TileSpritesConfig sprites)
        {
            _view = view;
            _spawner = spawner;
            _sprites = sprites;
        }

        public void Initialize()
        {
            _view.Build(_view.Size);
            _subscription = _spawner.NextFigureChanged.Subscribe(OnNextFigureChanged);
            Redraw();
        }

        private void OnNextFigureChanged()
        {
            Redraw();
        }

        private void Redraw()
        {
            for (int x = 0; x < _view.Size.x; x++)
            for (int y = 0; y < _view.Size.y; y++)
                _view.SetCell(new Vector2Int(x, y), null);

            FigureData figure = _spawner.NextFigure;

            if (figure == null) return;

            Vector2Int min = figure.FigureCells[0];
            Vector2Int max = figure.FigureCells[0];

            foreach (Vector2Int cell in figure.FigureCells)
            {
                min = Vector2Int.Min(min, cell);
                max = Vector2Int.Max(max, cell);
            }

            Vector2Int offset = (_view.Size - (max - min + Vector2Int.one)) / 2 - min;
            Sprite sprite = _sprites.GetSprite(figure.Color);

            foreach (Vector2Int cell in figure.FigureCells)
            {
                _view.SetCell(cell + offset, sprite);
            }
        }

        public void Dispose()
        {
            _subscription?.Dispose();
        }
    }
}
