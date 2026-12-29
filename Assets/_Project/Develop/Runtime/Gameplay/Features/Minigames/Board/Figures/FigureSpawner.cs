#region

using Runtime.Configs.Gameplay;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.Minigames.Board.Figures
{
    public class FigureSpawner
    {
        private readonly ReactiveEvent _nextFigureChanged = new();

        private readonly FigureBoard _board;
        private readonly IFigureProvider _figureProvider;
        private readonly BoardSettingsConfig _settings;

        public IReadonlyEvent NextFigureChanged => _nextFigureChanged;
        public FigureData NextFigure { get; private set; }

        public FigureSpawner(FigureBoard board, IFigureProvider figureProvider, BoardSettingsConfig settings)
        {
            _board = board;
            _figureProvider = figureProvider;
            _settings = settings;
        }

        public void Reset()
        {
            SetNextFigure(_figureProvider.GetNext(null));
        }

        public bool TrySpawnNext()
        {
            FigureData data = NextFigure;
            SetNextFigure(_figureProvider.GetNext(data));

            return _board.TryAddFigure(data, _settings.SpawnPosition);
        }

        private void SetNextFigure(FigureData data)
        {
            NextFigure = data;
            _nextFigureChanged.Invoke();
        }
    }
}