#region

using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.Tiles
{
    public class Tile : ITile
    {
        private readonly ReactiveVariable<TileColor> _color = new();

        public IReadonlyVariable<TileColor> Color => _color;
        public bool IsOccupied => _color.Value is not (TileColor.Ghost or TileColor.None);

        public bool IsBlocked { get; private set; }

        public void SetBlocked(bool isBlocked)
        {
            IsBlocked = isBlocked;
        }

        public void SetColor(TileColor color)
        {
            _color.Value = color;
        }

        public void Reset()
        {
            SetColor(TileColor.None);
            SetBlocked(false);
        }
    }
}