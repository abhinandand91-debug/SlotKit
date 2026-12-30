using UnityEngine;

namespace SlotKit.Editor
{
    /// <summary>Builds 3D reels in the world, with their own camera. One unit in the world is 100 pixels of the design.</summary>
    internal static class DrumReelBuilder
    {
        private const float UnitsPerPixel = 0.01f;
        private const float DrumRadius = 3.4f;
        private const float SymbolPictureSize = 256f;

        // At this distance the camera sees exactly 1080 pixels of the design from top to bottom
        private const float CameraAngle = 30f;
        private const float CameraDistance = 20.15f;

        // The frame is behind the drums, so 3D models never sink into it. It is larger to look the same size.
        private const float FrameDepth = 2f;
        private const float FrameScale = 1f + FrameDepth / CameraDistance;

        private const int FrameOrder = 0;
        private const int ReelOrder = 1;
        private const int SymbolOrder = 2;

        public static ReelBuildResult Build(Transform root, MachineDefinition definition, Color backgroundColor)
        {
            var world = new GameObject("3D Reels").transform;
            world.SetParent(root, false);
            Camera camera = CreateCamera(world, backgroundColor);

            var window = new GameObject("Window").transform;
            window.SetParent(world, false);
            window.localPosition = new Vector3(0f, ReelLayout.WindowCenterY * UnitsPerPixel, 0f);

            var windowSize = new Vector2(ReelLayout.WindowWidth(definition.Reels), ReelLayout.WindowHeight(definition.Rows)) * UnitsPerPixel;
            Vector2 frameSize = windowSize + Vector2.one * (2f * ReelLayout.FrameBorder * UnitsPerPixel);
            CreatePanel("Frame", window, Vector2.zero, frameSize, "panel", FrameOrder);
            CreateMask(window, windowSize);

            var reels = new ReelView[definition.Reels];
            for (int reelIndex = 0; reelIndex < reels.Length; reelIndex++)
            {
                float centerX = ReelLayout.ReelCenterX(reelIndex, reels.Length) * UnitsPerPixel;
                var reelSize = new Vector2(ReelLayout.ReelWidth * UnitsPerPixel, windowSize.y);
                CreatePanel("Reel Background " + (reelIndex + 1), window, new Vector2(centerX, 0f), reelSize, "reel", ReelOrder);
                reels[reelIndex] = BuildReel(window, reelIndex, centerX, definition.Rows);
            }

            return new ReelBuildResult { Reels = reels, Camera = camera };
        }

        private static Camera CreateCamera(Transform parent, Color backgroundColor)
        {
            var camera = new GameObject("Reel Camera").AddComponent<Camera>();
            camera.transform.SetParent(parent, false);
            camera.transform.localPosition = new Vector3(0f, 0f, -CameraDistance);
            camera.fieldOfView = CameraAngle;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = backgroundColor;
            camera.depth = 1f;
            return camera;
        }

        private static void CreatePanel(string name, Transform parent, Vector2 position, Vector2 size, string spriteName, int order)
        {
            var panel = new GameObject(name).AddComponent<SpriteRenderer>();
            panel.transform.SetParent(parent, false);
            panel.transform.localPosition = new Vector3(position.x * FrameScale, position.y * FrameScale, FrameDepth);
            panel.transform.localScale = Vector3.one * FrameScale;
            panel.sprite = SampleContent.LoadUiSprite(spriteName);
            panel.drawMode = SpriteDrawMode.Sliced;
            panel.size = size;
            panel.sortingOrder = order;
        }

        // Hides the parts of the symbols that turn out of the window
        private static void CreateMask(Transform parent, Vector2 windowSize)
        {
            var mask = new GameObject("Window Mask").AddComponent<SpriteMask>();
            mask.transform.SetParent(parent, false);
            mask.sprite = SampleContent.LoadUiSprite("reel");
            Vector2 spriteSize = mask.sprite.bounds.size;
            mask.transform.localScale = new Vector3(windowSize.x / spriteSize.x, windowSize.y / spriteSize.y, 1f);
        }

        private static ReelView BuildReel(Transform parent, int reelIndex, float centerX, int rows)
        {
            var reel = new GameObject("Reel " + (reelIndex + 1)).AddComponent<DrumReelView>();
            reel.transform.SetParent(parent, false);
            reel.transform.localPosition = new Vector3(centerX, 0f, 0f);

            var symbols = new SymbolView[rows + ReelView.SpareSymbols];
            for (int symbolIndex = 0; symbolIndex < symbols.Length; symbolIndex++)
            {
                symbols[symbolIndex] = BuildSymbol(reel.transform, symbolIndex);
            }

            reel.Setup(symbols);
            reel.SetSize(ReelLayout.RowHeight * UnitsPerPixel, DrumRadius);
            return reel;
        }

        private static SymbolView BuildSymbol(Transform parent, int symbolIndex)
        {
            var symbol = new GameObject("Symbol " + (symbolIndex + 1)).AddComponent<WorldSymbolView>();
            symbol.transform.SetParent(parent, false);

            var picture = new GameObject("Picture").AddComponent<SpriteRenderer>();
            picture.transform.SetParent(symbol.transform, false);
            picture.transform.localScale = Vector3.one * (ReelLayout.SymbolSize / SymbolPictureSize);
            picture.sortingOrder = SymbolOrder;
            picture.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            symbol.Setup(picture);
            return symbol;
        }
    }
}
