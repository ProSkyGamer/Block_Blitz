#region

using System.Collections.Generic;
using DG.Tweening;
using Runtime.UI.Core;
using UnityEngine;

#endregion

namespace Runtime.UI.CommonView
{
    public class TimerView : MonoBehaviour, IView
    {
        [SerializeField] private Transform _container;
        [SerializeField] private TileView _cellPrefab;
        [SerializeField] private TileBackground _background = new();
        [SerializeField] private int _maxTiles = 10;

        [SerializeField] [Tooltip("From full to almost empty")]
        private Sprite[] _tileSprites;

        [Header("Time Bonus")]
        [SerializeField, Min(0f)] private float _dropHeight = 160f;
        [SerializeField, Min(0.01f)] private float _dropDuration = 0.3f;
        [SerializeField, Min(0f)] private float _dropStagger = 0.06f;

        private readonly List<TileView> _tiles = new();
        private readonly List<TileView> _bonusTiles = new();
        private Sequence _bonusAnimation;
        private int _visibleTiles;
        private int _seconds;

        private int SecondsPerTile => _tileSprites.Length;

        public void ResetTimer(int totalSeconds)
        {
            StopBonus();
            Build(totalSeconds);
            _seconds = totalSeconds;
            Render(_seconds);
        }

        private void Build(int totalSeconds)
        {
            int count = Mathf.Min(_maxTiles, Mathf.CeilToInt((float)totalSeconds / SecondsPerTile));
            _visibleTiles = count;
            _background.Build(_cellPrefab, count);

            while (_tiles.Count < count)
                _tiles.Add(Instantiate(_cellPrefab, _container));

            for (int i = 0; i < _tiles.Count; i++)
                _tiles[i].gameObject.SetActive(i < count);
        }

        public void SetSeconds(int seconds)
        {
            int previous = _seconds;
            _seconds = seconds;

            if (_visibleTiles < _maxTiles && seconds > _visibleTiles * SecondsPerTile)
                Build(seconds);

            if (seconds > previous && _visibleTiles > 0 && isActiveAndEnabled)
            {
                StopBonus();
                Render(previous);
                PlayBonus(previous, seconds);
                return;
            }

            if (seconds == 0)
                StopBonus();

            if (_bonusAnimation == null)
                Render(seconds);
        }

        private void Render(int seconds)
        {
            for (int i = 0; i < _visibleTiles; i++)
            {
                Sprite sprite = seconds > i * SecondsPerTile ? GetTileSprite(i, seconds) : null;
                _tiles[i].SetSprite(sprite);
            }
        }

        private Sprite GetTileSprite(int index, int seconds)
        {
            int fill = Mathf.Min(seconds - index * SecondsPerTile, SecondsPerTile);
            return _tileSprites[SecondsPerTile - fill];
        }

        private void PlayBonus(int previous, int seconds)
        {
            // If no new slot opens, drop onto the last filled tile instead.
            int last = Mathf.Min((seconds - 1) / SecondsPerTile, _visibleTiles - 1);
            int first = Mathf.Min(Mathf.CeilToInt((float)previous / SecondsPerTile), last);
            _bonusAnimation = DOTween.Sequence();

            for (int i = first; i <= last; i++)
            {
                int index = i - first;
                if (index == _bonusTiles.Count)
                {
                    TileView tile = Instantiate(_cellPrefab, _tiles[i].transform);
                    RectTransform slot = (RectTransform)tile.transform;
                    slot.anchorMin = Vector2.zero;
                    slot.anchorMax = Vector2.one;
                    slot.sizeDelta = Vector2.zero;
                    slot.anchoredPosition = Vector2.zero;
                    _bonusTiles.Add(tile);
                }

                TileView bonus = _bonusTiles[index];
                bonus.transform.SetParent(_tiles[i].transform, false);
                bonus.SetSprite(GetTileSprite(i, seconds));
                bonus.gameObject.SetActive(true);

                RectTransform rect = bonus.Visual;
                rect.anchoredPosition = Vector2.up * _dropHeight;

                float delay = index * _dropStagger;
                _bonusAnimation.Insert(delay, rect.DOAnchorPosY(0f, _dropDuration).SetEase(Ease.InQuad));
                _bonusAnimation.Insert(delay + _dropDuration,
                    rect.DOPunchScale(new Vector3(0.12f, -0.12f, 0f), 0.14f, 2));
            }

            _bonusAnimation.OnComplete(OnBonusCompleted);
        }

        private void OnBonusCompleted()
        {
            _bonusAnimation = null;
            HideBonusTiles();
            Render(_seconds);
        }

        private void StopBonus()
        {
            _bonusAnimation?.Kill();
            _bonusAnimation = null;
            HideBonusTiles();
        }

        private void HideBonusTiles()
        {
            foreach (TileView tile in _bonusTiles)
            {
                tile.gameObject.SetActive(false);
                tile.Visual.localScale = Vector3.one;
                tile.Visual.anchoredPosition = Vector2.zero;
            }
        }

        public void ChangeVisibility(bool isVisible)
        {
            gameObject.SetActive(isVisible);
        }

        private void OnDisable()
        {
            StopBonus();
            Render(_seconds);
        }
    }
}
