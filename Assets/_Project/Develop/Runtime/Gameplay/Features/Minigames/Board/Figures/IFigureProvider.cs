using Runtime.Configs.Gameplay;

namespace Runtime.Gameplay.Features.Minigames.Board.Figures
{
    public interface IFigureProvider
    {
        public FigureData GetNext(FigureData previous);
    }
}