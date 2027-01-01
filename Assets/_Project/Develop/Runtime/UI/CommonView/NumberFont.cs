using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

namespace Runtime.UI.CommonView
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class NumberFont : MonoBehaviour, ITextPreprocessor
    {
        [SerializeField] private TMP_FontAsset _numberFont;

        private TextMeshProUGUI _text;

        private void OnEnable()
        {
            if (_numberFont == null)
                return;

            _text = GetComponent<TextMeshProUGUI>();
            MaterialReferenceManager.AddFontAsset(_numberFont);
            _text.textPreprocessor = this;
            _text.havePropertiesChanged = true;
        }

        public string PreprocessText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Skip rich-text tags so numeric attributes such as colors stay intact.
            return Regex.Replace(text, @"<[^>]*>|[0-9]+", FormatNumber);
        }

        private string FormatNumber(Match match)
        {
            return match.Value[0] == '<'
                ? match.Value
                : $"<font=\"{_numberFont.name}\">{match.Value}</font>";
        }

        private void OnDisable()
        {
            if (_text == null || _text.textPreprocessor != this)
                return;

            _text.textPreprocessor = null;
            _text.havePropertiesChanged = true;
        }
    }
}
