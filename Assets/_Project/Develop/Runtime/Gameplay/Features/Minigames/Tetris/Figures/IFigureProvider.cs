namespace Runtime.Gameplay.Features.Minigames.Tetris.Figures
{
    public interface IFigureProvider
    {
        public FigureData GetNext(FigureData previous);
    }
}