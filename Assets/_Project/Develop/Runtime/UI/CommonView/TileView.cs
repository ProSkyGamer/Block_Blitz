#region

using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.CommonView
{
    public class TileView : MonoBehaviour, IView
    {
        [SerializeField] private Image _image;
        [SerializeField] private GameObject _requiredMarker;
        [SerializeField] private GameObject _forbiddenMarker;

        private bool _hasObjective;

        public RectTransform Visual => _image.rectTransform;

        private void Awake()
        {
            if (_hasObjective == false)
                SetMarkers(false, false);
        }

        public void SetSprite(Sprite sprite)
        {
            _image.sprite = sprite;
            _image.enabled = sprite != null;
        }

        public void ShowObjective(bool required)
        {
            _hasObjective = true;
            SetMarkers(required, required == false);
        }

        private void SetMarkers(bool required, bool forbidden)
        {
            if (_requiredMarker != null)
                _requiredMarker.SetActive(required);

            if (_forbiddenMarker != null)
                _forbiddenMarker.SetActive(forbidden);
        }
    }
}