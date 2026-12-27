#region

using System.Collections.Generic;
using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.CommonView
{
    public class TimerView : MonoBehaviour, IView
    {
        [SerializeField] private Transform _container;
        [SerializeField] private Image _tilePrefab;
        [SerializeField] private TileBackground _background = new();
        [SerializeField] private int _maxTiles = 10;

        [SerializeField] [Tooltip("From full to almost empty")]
        private Sprite[] _tileSprites;

        private readonly List<Image> _tiles = new();

        private int SecondsPerTile => _tileSprites.Length;

        public void Build(int totalSeconds)
        {
            int count = Mathf.Min(_maxTiles, Mathf.CeilToInt((float)totalSeconds / SecondsPerTile));
            _background.Build(_tilePrefab, count);

            while (_tiles.Count < count)
                _tiles.Add(Instantiate(_tilePrefab, _container));

            for (int i = 0; i < _tiles.Count; i++)
                _tiles[i].gameObject.SetActive(i < count);
        }

        public void SetSeconds(int seconds)
        {
            for (int i = 0; i < _tiles.Count; i++)
            {
                int secondsInTile = Mathf.Clamp(seconds - i * SecondsPerTile, 0, SecondsPerTile);

                _tiles[i].enabled = secondsInTile > 0;

                if (secondsInTile > 0)
                    _tiles[i].sprite = _tileSprites[SecondsPerTile - secondsInTile];
            }
        }

        public void ChangeVisibility(bool isVisible)
        {
            gameObject.SetActive(isVisible);
        }
    }
}
