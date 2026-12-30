using UnityEngine;
using UnityEngine.UI;

namespace SlotKit.Editor
{
    /// <summary>Builds flat reels in the UI.</summary>
    internal static class FlatReelBuilder
    {
        public static ReelBuildResult Build(RectTransform canvas, MachineDefinition definition, Color backgroundColor)
        {
            Image background = UiMaker.AddImage(UiMaker.CreateFullBox("Background", canvas), null, Image.Type.Simple);
            background.color = backgroundColor;

            var windowSize = new Vector2(ReelLayout.WindowWidth(definition.Reels), ReelLayout.WindowHeight(definition.Rows));
            Vector2 frameSize = windowSize + Vector2.one * (2f * ReelLayout.FrameBorder);
            var center = new Vector2(0f, ReelLayout.WindowCenterY);
            UiMaker.CreateImage("Frame", canvas, center, frameSize, "panel", Image.Type.Sliced);

            // The reels move all the time. Their own canvas keeps Unity from rebuilding the rest of the UI with them.
            RectTransform reelsParent = UiMaker.CreateBox("Reels", canvas, center, windowSize);
            reelsParent.gameObject.AddComponent<Canvas>();

            var reels = new ReelView[definition.Reels];
            for (int reelIndex = 0; reelIndex < reels.Length; reelIndex++)
            {
                reels[reelIndex] = BuildReel(reelsParent, reelIndex, definition);
            }

            return new ReelBuildResult { Reels = reels };
        }

        private static ReelView BuildReel(RectTransform parent, int reelIndex, MachineDefinition definition)
        {
            var position = new Vector2(ReelLayout.ReelCenterX(reelIndex, definition.Reels), 0f);
            var size = new Vector2(ReelLayout.ReelWidth, ReelLayout.WindowHeight(definition.Rows));
            Image reelImage = UiMaker.CreateImage("Reel " + (reelIndex + 1), parent, position, size, "reel", Image.Type.Sliced);
            reelImage.gameObject.AddComponent<RectMask2D>();

            var symbols = new SymbolView[definition.Rows + ReelView.SpareSymbols];
            for (int symbolIndex = 0; symbolIndex < symbols.Length; symbolIndex++)
            {
                RectTransform box = UiMaker.CreateBox("Symbol " + (symbolIndex + 1), reelImage.transform, Vector2.zero, Vector2.one * ReelLayout.SymbolSize);
                var symbol = box.gameObject.AddComponent<ImageSymbolView>();
                symbol.Setup(UiMaker.AddImage(box, null, Image.Type.Simple));
                symbols[symbolIndex] = symbol;
            }

            var reel = reelImage.gameObject.AddComponent<FlatReelView>();
            reel.Setup(symbols);
            reel.SetRowHeight(ReelLayout.RowHeight);
            return reel;
        }
    }
}
