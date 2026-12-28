using System;
using System.Collections.Generic;
using Runtime.Gameplay.Features.Minigames.Tetris;
using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using Runtime.Gameplay.Features.Tiles;

namespace Runtime.Gameplay.Features.Minigames.Tetrika
{
    public sealed class TetrikaFigureProvider : IFigureProvider
    {
        private readonly FigureData[] _figures;
        private readonly int _spawnCount;

        public TetrikaFigureProvider(TetrisFiguresConfig config, GameType gameType)
        {
            _figures = config.Figures;
            if (_figures == null || _figures.Length == 0)
                throw new InvalidOperationException($"Add figures to {config.name}.");

            HashSet<TileColor> colors = new();
            int previousSize = 0;
            foreach (FigureData figure in _figures)
            {
                if (figure?.FigureCells == null || figure.FigureCells.Length == 0 ||
                    figure.Color is TileColor.None or TileColor.Ghost)
                    throw new InvalidOperationException($"Set a color and select cells for each figure in {config.name}.");

                if (gameType == GameType.Tetrika &&
                    (!colors.Add(figure.Color) || figure.FigureCells.Length <= previousSize))
                    throw new InvalidOperationException($"Use distinct colors and increasing figure sizes in {config.name}.");

                previousSize = figure.FigureCells.Length;
            }

            _spawnCount = gameType == GameType.Tetrika ? Math.Min(3, _figures.Length) : _figures.Length;
        }

        public FigureData GetNext(FigureData previous) =>
            _figures[UnityEngine.Random.Range(0, _spawnCount)];
    }
}
