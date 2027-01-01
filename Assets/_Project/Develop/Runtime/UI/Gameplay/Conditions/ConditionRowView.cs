using Runtime.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.Gameplay.Conditions
{
    public enum ConditionRowState
    {
        Pending,
        Succeeded,
        Failed
    }

    public class ConditionRowView : MonoBehaviour, IView, ILayoutElement
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private Image _background;
        [SerializeField] private GameObject _checkmark;
        [SerializeField] private GameObject _cross;
        [SerializeField] private Color _winColor = new(0.12f, 0.55f, 0.28f);
        [SerializeField] private Color _lossColor = new(0.78f, 0.16f, 0.2f);

        private Color? _defaultColor;

        public float minHeight { get; private set; }
        public float preferredHeight => minHeight;
        public float flexibleHeight => -1f;
        public float minWidth => -1f;
        public float preferredWidth => -1f;
        public float flexibleWidth => -1f;
        public int layoutPriority => 0;

        public void CalculateLayoutInputHorizontal() { }

        public void CalculateLayoutInputVertical()
        {
            // Preserve the prefab height when the parent measures its children.
            if (minHeight <= 0f)
                minHeight = ((RectTransform)transform).rect.height;
        }

        public void SetProgress(string label, int current, int target, ConditionRowState state)
        {
            SetState($"{label} ({current} / {target})", state);
        }

        public void SetState(string text, ConditionRowState state)
        {
            _defaultColor ??= _background.color;
            _text.text = text;
            _checkmark.SetActive(state == ConditionRowState.Succeeded);
            _cross.SetActive(state == ConditionRowState.Failed);
            _background.color = state switch
            {
                ConditionRowState.Succeeded => _winColor,
                ConditionRowState.Failed => _lossColor,
                _ => _defaultColor.Value
            };
        }
    }
}
