using Runtime.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.Gameplay.Conditions
{
    public class ConditionTabsView : MonoBehaviour, IView
    {
        [field: SerializeField] public Button WinButton { get; private set; }
        [field: SerializeField] public Button LossButton { get; private set; }

        [SerializeField] private Sprite _winActiveSprite;
        [SerializeField] private Sprite _lossActiveSprite;
        [SerializeField] private TextMeshProUGUI _heading;
        [SerializeField] private ScrollRect _scroll;
        [SerializeField] private RectTransform _winContainer;
        [SerializeField] private RectTransform _lossContainer;

        public RectTransform WinContainer => _winContainer;
        public RectTransform LossContainer => _lossContainer;

        public void SelectTab(bool win, bool empty)
        {
            WinButton.image.overrideSprite = win ? _winActiveSprite : null;
            LossButton.image.overrideSprite = win ? null : _lossActiveSprite;
            _heading.text = win ? "Win conditions" : "Loss conditions";
            if (empty)
                _heading.text += " (none active)";

            _scroll.StopMovement();
            _winContainer.gameObject.SetActive(win);
            _lossContainer.gameObject.SetActive(win == false);
            _scroll.content = win ? _winContainer : _lossContainer;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_scroll.content);
            _scroll.verticalNormalizedPosition = 1f;
        }
    }
}
