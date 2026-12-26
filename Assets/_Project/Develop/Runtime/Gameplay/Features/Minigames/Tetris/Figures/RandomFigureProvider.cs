#region

using Random = UnityEngine.Random;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Tetris.Figures
{
    public class RandomFigureProvider : IFigureProvider
    {
        private readonly TetrisSettings _settings;

        public RandomFigureProvider(TetrisSettings settings)
        {
            _settings = settings;
        }

        public FigureData GetNext(FigureData previous)
        {
            FigureData next;

            do
            {
                next = _settings.Figures[Random.Range(0, _settings.Figures.Length)];
            } while (_settings.Figures.Length > 1 && next == previous);

            return next;
        }
    }
}