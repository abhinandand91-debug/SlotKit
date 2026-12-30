using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotKit.Editor
{
    /// <summary>Adds an add-on for every add-on setting in the machine file.</summary>
    internal static class AddOnBuilder
    {
        private const float JackpotY = 455f;
        private const float JackpotWidth = 420f;
        private const float FreeSpinsY = 372f;
        private const float BoxSize = 170f;
        private const float BoxSpace = 205f;

        public static void Build(Transform root, RectTransform canvas, MachineDefinition definition)
        {
            if (definition.FreeSpins != null)
            {
                BuildFreeSpins(root, canvas);
            }

            if (definition.Jackpot != null)
            {
                BuildJackpots(root, canvas, definition.Jackpot);
            }

            if (definition.PickBonus != null)
            {
                BuildPickBonus(root, canvas, definition.PickBonus);
            }
        }

        private static T CreateAddOn<T>(string name, Transform root) where T : SlotPart
        {
            var addOnObject = new GameObject(name);
            addOnObject.transform.SetParent(root, false);
            return addOnObject.AddComponent<T>();
        }

        private static void BuildFreeSpins(Transform root, RectTransform canvas)
        {
            var addOn = CreateAddOn<FreeSpinsAddOn>("Free Spins Add-on", root);
            TMP_Text text = UiMaker.CreateText("Free Spins", canvas, new Vector2(0f, FreeSpinsY), new Vector2(1200f, 50f), "", 36f, Color.white);
            text.gameObject.AddComponent<FreeSpinsLabel>().Setup(addOn, text);
        }

        private static void BuildJackpots(Transform root, RectTransform canvas, JackpotSettings jackpot)
        {
            var addOn = CreateAddOn<JackpotAddOn>("Jackpot Add-on", root);
            for (int tierIndex = 0; tierIndex < jackpot.Tiers.Length; tierIndex++)
            {
                float centerX = (tierIndex - (jackpot.Tiers.Length - 1) / 2f) * (JackpotWidth + 30f);
                Image panel = UiMaker.CreateImage("Jackpot " + (tierIndex + 1), canvas, new Vector2(centerX, JackpotY), new Vector2(JackpotWidth, 96f), "panel", Image.Type.Sliced);
                TMP_Text nameText = UiMaker.CreateText("Name", panel.transform, new Vector2(0f, 22f), new Vector2(JackpotWidth, 34f), "", 26f, UiMaker.Gold);
                TMP_Text valueText = UiMaker.CreateText("Value", panel.transform, new Vector2(0f, -14f), new Vector2(JackpotWidth, 50f), "", 44f, Color.white);
                panel.gameObject.AddComponent<JackpotLabel>().Setup(addOn, tierIndex, nameText, valueText);
            }
        }

        private static void BuildPickBonus(Transform root, RectTransform canvas, PickBonusSettings bonus)
        {
            var addOn = CreateAddOn<PickBonusAddOn>("Pick Bonus Add-on", root);
            RectTransform viewBox = UiMaker.CreateFullBox("Pick Bonus", canvas);

            // The dark layer covers the whole screen, so the buttons behind it cannot be pressed
            Image darkLayer = UiMaker.AddImage(UiMaker.CreateFullBox("Panel", viewBox), null, Image.Type.Simple);
            darkLayer.color = new Color(0f, 0f, 0f, 0.75f);
            darkLayer.raycastTarget = true;

            int columns = Mathf.CeilToInt(Mathf.Sqrt(bonus.Boxes));
            int rows = Mathf.CeilToInt(bonus.Boxes / (float)columns);
            var panelSize = new Vector2(Mathf.Max(columns * BoxSpace + 80f, 720f), rows * BoxSpace + 190f);
            Image frame = UiMaker.CreateImage("Frame", darkLayer.transform, Vector2.zero, panelSize, "panel", Image.Type.Sliced);
            TMP_Text title = UiMaker.CreateText("Title", frame.transform, new Vector2(0f, panelSize.y / 2f - 75f), new Vector2(panelSize.x, 80f), "", 56f, UiMaker.Gold);

            var boxes = new PickBox[bonus.Boxes];
            for (int boxIndex = 0; boxIndex < boxes.Length; boxIndex++)
            {
                float centerX = (boxIndex % columns - (columns - 1) / 2f) * BoxSpace;
                float centerY = ((rows - 1) / 2f - boxIndex / columns) * BoxSpace - 50f;
                boxes[boxIndex] = BuildBox(frame.transform, boxIndex, new Vector2(centerX, centerY));
            }

            viewBox.gameObject.AddComponent<PickBonusView>().Setup(addOn, darkLayer.gameObject, title, boxes);
            darkLayer.gameObject.SetActive(false);
        }

        private static PickBox BuildBox(Transform parent, int boxIndex, Vector2 position)
        {
            var size = new Vector2(BoxSize, BoxSize);
            Button button = UiMaker.CreateButton("Box " + (boxIndex + 1), parent, position, size, "box", Image.Type.Simple, "", 0f);
            TMP_Text prize = UiMaker.CreateText("Prize", button.transform, Vector2.zero, size, "", 52f, Color.white);
            var box = button.gameObject.AddComponent<PickBox>();
            box.Setup(button, button.GetComponent<Image>(), prize);

            // The box chooses its own color, so the button must not make it darker
            button.transition = Selectable.Transition.None;
            return box;
        }
    }
}
