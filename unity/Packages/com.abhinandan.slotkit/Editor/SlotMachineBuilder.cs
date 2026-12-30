using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace SlotKit.Editor
{
    /// <summary>What to build.</summary>
    public sealed class SlotMachineRecipe
    {
        public string Name;
        public TextAsset MachineFile;
        public SymbolArt SymbolArt;
        public bool Use3dReels;
    }

    /// <summary>
    /// Puts a complete slot machine together from the normal parts, for any number of reels and rows.
    /// The result is made of ordinary objects, so you can move, restyle or delete everything afterwards.
    /// </summary>
    public static class SlotMachineBuilder
    {
        // The design is made for a screen of 1920 x 1080; other sizes are scaled
        private static readonly Vector2 ScreenSize = new Vector2(1920f, 1080f);
        private static readonly Color BackgroundColor = new Color(0.13f, 0.08f, 0.29f);

        public static SlotMachine Build(SlotMachineRecipe recipe)
        {
            if (!MachineFile.TryRead(recipe.MachineFile, out MachineDefinition definition, out List<string> problems))
            {
                throw new System.ArgumentException("The machine file has problems:\n- " + string.Join("\n- ", problems));
            }

            var root = new GameObject(recipe.Name);
            var machine = root.AddComponent<SlotMachine>();
            RectTransform canvas = CreateCanvas(root.transform);

            ReelBuildResult reels = recipe.Use3dReels
                ? DrumReelBuilder.Build(root.transform, definition, BackgroundColor)
                : FlatReelBuilder.Build(canvas, definition, BackgroundColor);
            machine.Setup(recipe.MachineFile, recipe.SymbolArt, reels.Reels);

            HudBuilder.Build(canvas, definition, recipe.Name, reels.Camera);
            AddOnBuilder.Build(root.transform, canvas, definition);
            CreateSounds(root.transform);
            new GameObject("Event System Starter", typeof(EventSystemStarter)).transform.SetParent(root.transform, false);
            return machine;
        }

        private static RectTransform CreateCanvas(Transform root)
        {
            var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(root, false);
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ScreenSize;
            scaler.matchWidthOrHeight = 1f;
            return canvasObject.GetComponent<RectTransform>();
        }

        private static void CreateSounds(Transform root)
        {
            var soundObject = new GameObject("Sounds", typeof(AudioSource), typeof(SlotSounds));
            soundObject.transform.SetParent(root, false);
            var audioSource = soundObject.GetComponent<AudioSource>();
            audioSource.playOnAwake = false;
            soundObject.GetComponent<SlotSounds>().Setup(
                audioSource,
                SampleContent.LoadSound("spin"),
                SampleContent.LoadSound("reel-stop"),
                SampleContent.LoadSound("win"),
                SampleContent.LoadSound("big-win"),
                SampleContent.LoadSound("refused"));
        }
    }

    /// <summary>The reels that a reel builder made.</summary>
    internal sealed class ReelBuildResult
    {
        public ReelView[] Reels;

        /// <summary>The camera that shows 3D reels, or null for flat reels.</summary>
        public Camera Camera;
    }

    /// <summary>Sizes that the flat and the 3D reels share, in pixels of the 1920 x 1080 design.</summary>
    internal static class ReelLayout
    {
        public const float ReelWidth = 210f;
        public const float ReelGap = 10f;
        public const float RowHeight = 185f;
        public const float SymbolSize = 165f;
        public const float FrameBorder = 28f;
        public const float WindowCenterY = 30f;

        public static float WindowWidth(int reels)
        {
            return reels * ReelWidth + (reels - 1) * ReelGap;
        }

        public static float WindowHeight(int rows)
        {
            return rows * RowHeight;
        }

        public static float ReelCenterX(int reel, int reels)
        {
            return (reel - (reels - 1) / 2f) * (ReelWidth + ReelGap);
        }
    }
}
