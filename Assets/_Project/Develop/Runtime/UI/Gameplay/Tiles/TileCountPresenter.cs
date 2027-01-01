using Runtime.Gameplay.Features.Minigames.Board;
using Runtime.UI.CommonView;

namespace Runtime.UI.Gameplay.Tiles
{
    public class TileCountPresenter : TileProgressPresenter
    {
        private readonly IconTextView _view;

        public TileCountPresenter(IconTextView view, FigureBoard board, bool required)
            : base(board, required, required ? board.TotalRequiredTiles : board.TotalForbiddenTiles)
        {
            _view = view;
        }

        protected override void ShowProgress(int filled, int target)
        {
            _view.SetText($"{filled} / {target}");
        }
    }
}
