#region

using System;
using Runtime.Gameplay.Features.Tiles;
using UnityEngine;

#endregion

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(menuName = "Configs/UI/TileSpritesConfig", fileName = "TileSpritesConfig")]
    public class TileSpritesConfig : ScriptableObject
    {
        [Serializable]
        private class ColorSprite
        {
            [field: SerializeField] public TileColor Color { get; private set; }
            [field: SerializeField] public Sprite Sprite { get; private set; }
        }

        [SerializeField] private ColorSprite[] _sprites;
        [SerializeField] private Sprite _blockedSprite;

        public Sprite GetSprite(ITile tile)
        {
            return tile.IsBlocked ? _blockedSprite : GetSprite(tile.Color.Value);
        }

        public Sprite GetSprite(TileColor color)
        {
            foreach (ColorSprite pair in _sprites)
            {
                if (pair.Color == color)
                    return pair.Sprite;
            }

            return null;
        }
    }
}