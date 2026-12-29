#region

using System.Collections.Generic;
using DG.Tweening;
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

        [Header("Time Bonus")]
        [SerializeField, Min(0f)] private float _dropHeight = 160f;
        [SerializeField, Min(0.01f)] private float _dropDuration = 0.3f;
        [SerializeField, Min(0f)] private float _dropStagger = 0.06f;

        private readonly List<Image> _tiles = new();
        private readonly List<Image> _bonusTiles = new();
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
            _background.Build(_tilePrefab, count);

            while (_tiles.Count < count)
                _tiles.Add(Instantiate(_tilePrefab, _container));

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
                _tiles[i].enabled = seconds > i * SecondsPerTile;
                if (_tiles[i].enabled)
                    _tiles[i].sprite = GetTileSprite(i, seconds);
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
                    Image tile = Instantiate(_tilePrefab, _tiles[i].transform);
                    tile.raycastTarget = false;
                    _bonusTiles.Add(tile);
                }

                // Animate inside the slot so the layout group never moves the falling image.
                Image bonus = _bonusTiles[index];
                RectTransform rect = bonus.rectTransform;
                rect.SetParent(_tiles[i].transform, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.sizeDelta = Vector2.zero;
                rect.anchoredPosition = Vector2.up * _dropHeight;
                bonus.sprite = GetTileSprite(i, seconds);
                bonus.gameObject.SetActive(true);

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
            foreach (Image tile in _bonusTiles)
            {
                tile.gameObject.SetActive(false);
                tile.transform.localScale = Vector3.one;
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
