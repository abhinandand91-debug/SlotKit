using UnityEngine;
using UnityEngine.UI;

namespace SlotKit
{
    /// <summary>Shows a symbol as a UI Image, for flat reels.</summary>
    [AddComponentMenu("SlotKit/Image Symbol View")]
    public sealed class ImageSymbolView : SymbolView
    {
        [SerializeField]
        private Image image;

        public void Setup(Image symbolImage)
        {
            image = symbolImage;
        }

        public override void Show(SymbolPicture picture)
        {
            image.sprite = picture.sprite;
        }
    }
}
