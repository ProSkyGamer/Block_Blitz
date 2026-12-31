using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.CommonView
{
    public class TileView : MonoBehaviour, IView
    {
        [SerializeField] private Image _image;

        // The layout owns the cell root. Animate its child independently.
        public RectTransform Visual => _image.rectTransform;

        public void SetSprite(Sprite sprite)
        {
            _image.sprite = sprite;
            _image.enabled = sprite != null;
        }
    }
}
