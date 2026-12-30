using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotKit.Editor
{
    /// <summary>Builds the texts and buttons around the reels, and the winning line on top of them.</summary>
    internal static class HudBuilder
    {
        private const float BarY = -435f;
        private const float TitleY = 455f;
        private const float MessageY = -316f;

        public static void Build(RectTransform canvas, MachineDefinition definition, string title, Camera reelCamera)
        {
            if (definition.Jackpot == null)
            {
                UiMaker.CreateText("Title", canvas, new Vector2(0f, TitleY), new Vector2(1200f, 90f), title.ToUpperInvariant(), 64f, UiMaker.Gold);
            }

            BuildWinPresenter(canvas, reelCamera);
            UiMaker.CreateImage("Bar", canvas, new Vector2(-130f, BarY), new Vector2(1400f, 130f), "panel", Image.Type.Sliced);

            TMP_Text balance = CreateValue(canvas, "Balance", "BALANCE", -650f);
            balance.gameObject.AddComponent<BalanceLabel>().Setup(balance);

            TMP_Text win = CreateValue(canvas, "Win", "WIN", 330f);
            win.gameObject.AddComponent<WinLabel>().Setup(win);

            BuildBetSelector(canvas);
            BuildSpinButton(canvas);

            TMP_Text message = UiMaker.CreateText("Message", canvas, new Vector2(0f, MessageY), new Vector2(1200f, 60f), "", 42f, Color.white);
            message.gameObject.AddComponent<MessageLabel>().Setup(message);
        }

        private static TMP_Text CreateValue(RectTransform canvas, string name, string caption, float centerX)
        {
            UiMaker.CreateText(name + " Caption", canvas, new Vector2(centerX, BarY + 32f), new Vector2(300f, 36f), caption, 26f, UiMaker.Gold);
            return UiMaker.CreateText(name, canvas, new Vector2(centerX, BarY - 14f), new Vector2(300f, 60f), "0", 48f, Color.white);
        }

        private static void BuildBetSelector(RectTransform canvas)
        {
            const float centerX = -165f;
            TMP_Text bet = CreateValue(canvas, "Total Bet", "TOTAL BET", centerX);
            var buttonSize = new Vector2(84f, 84f);
            Button lower = UiMaker.CreateButton("Lower Bet", canvas, new Vector2(centerX - 165f, BarY), buttonSize, "button", Image.Type.Sliced, "-", 60f);
            Button raise = UiMaker.CreateButton("Raise Bet", canvas, new Vector2(centerX + 165f, BarY), buttonSize, "button", Image.Type.Sliced, "+", 60f);
            bet.gameObject.AddComponent<BetSelector>().Setup(raise, lower, bet);
        }

        private static void BuildSpinButton(RectTransform canvas)
        {
            Button spin = UiMaker.CreateButton("Spin Button", canvas, new Vector2(740f, -390f), new Vector2(250f, 250f), "spin-button", Image.Type.Simple, "SPIN", 62f);
            spin.gameObject.AddComponent<SpinButton>().Setup(spin);
        }

        private static void BuildWinPresenter(RectTransform canvas, Camera reelCamera)
        {
            RectTransform lineBox = UiMaker.CreateFullBox("Payline", canvas);
            var line = lineBox.gameObject.AddComponent<LineGraphic>();
            line.color = UiMaker.Gold;
            line.raycastTarget = false;
            var paylineView = lineBox.gameObject.AddComponent<PaylineView>();
            paylineView.Setup(line, reelCamera);

            RectTransform presenter = UiMaker.CreateBox("Win Presenter", canvas, Vector2.zero, Vector2.zero);
            presenter.gameObject.AddComponent<WinPresenter>().Setup(paylineView);
        }
    }
}
