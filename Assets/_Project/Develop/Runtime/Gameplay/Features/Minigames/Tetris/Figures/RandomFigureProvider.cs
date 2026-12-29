using System.Linq;
using Runtime.Configs.Gameplay;
using Runtime.Gameplay.Features.Minigames.Board.Figures;
using Random = UnityEngine.Random;

namespace Runtime.Gameplay.Features.Minigames.Tetris.Figures
{
    public class RandomFigureProvider : IFigureProvider
    {
        private readonly FigureData[] _figures;

        public RandomFigureProvider(FiguresConfig config)
        {
            _figures = config.Figures.ToArray();
            if (_figures.Length == 0)
                throw new System.InvalidOperationException($"Add a figure to {config.name}.");

            for (int i = 0; i < _figures.Length; i++)
                if (_figures[i] == null || _figures[i].FigureCells.Count == 0)
                    throw new System.InvalidOperationException($"Select tiles for figure {i + 1} in {config.name}.");
        }

        public FigureData GetNext(FigureData previous)
        {
            FigureData next;

            do
            {
                next = _figures[Random.Range(0, _figures.Length)];
            } while (_figures.Length > 1 && next == previous);

            return next;
        }
    }
}
