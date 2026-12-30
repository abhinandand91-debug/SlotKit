using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotKit.Editor
{
    /// <summary>Small helpers that create UI objects. Positions are measured from the middle of the parent.</summary>
    internal static class UiMaker
    {
        public static readonly Color Gold = new Color(1f, 0.82f, 0.35f);

        public static RectTransform CreateBox(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var box = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            box.SetParent(parent, false);
            box.anchoredPosition = position;
            box.sizeDelta = size;
            return box;
        }

        /// <summary>A box that is always as large as its parent.</summary>
        public static RectTransform CreateFullBox(string name, Transform parent)
        {
            RectTransform box = CreateBox(name, parent, Vector2.zero, Vector2.zero);
            box.anchorMin = Vector2.zero;
            box.anchorMax = Vector2.one;
            return box;
        }

        public static Image AddImage(RectTransform box, Sprite sprite, Image.Type type)
        {
            var image = box.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = type;
            image.raycastTarget = false;
            return image;
        }

        public static Image CreateImage(string name, Transform parent, Vector2 position, Vector2 size, string spriteName, Image.Type type)
        {
            return AddImage(CreateBox(name, parent, position, size), SampleContent.LoadUiSprite(spriteName), type);
        }

        public static TMP_Text CreateText(string name, Transform parent, Vector2 position, Vector2 size, string text, float fontSize, Color color)
        {
            var label = CreateBox(name, parent, position, size).gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = fontSize;
            label.fontStyle = FontStyles.Bold;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            return label;
        }

        public static Button CreateButton(string name, Transform parent, Vector2 position, Vector2 size, string spriteName, Image.Type type, string text, float fontSize)
        {
            Image image = CreateImage(name, parent, position, size, spriteName, type);
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            if (text.Length > 0)
            {
                CreateText("Text", image.transform, new Vector2(0f, size.y * 0.03f), size, text, fontSize, Color.white);
            }

            return button;
        }
    }
}
