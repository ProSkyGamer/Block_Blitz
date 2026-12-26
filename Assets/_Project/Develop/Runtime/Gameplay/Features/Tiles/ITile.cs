#region

using Runtime.Gameplay.Features.Grid;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.Tiles
{
    public interface ITile : IGridElement
    {
        public IReadonlyVariable<TileColor> Color { get; }
        public bool IsOccupied { get; }
        public bool IsBlocked { get; }
    }
}