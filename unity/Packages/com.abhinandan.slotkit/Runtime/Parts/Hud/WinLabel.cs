using TMPro;
using UnityEngine;

namespace SlotKit
{
    /// <summary>Shows what the last spin won.</summary>
    [AddComponentMenu("SlotKit/Win Label")]
    public sealed class WinLabel : SlotPart
    {
        [SerializeField]
        private TMP_Text winText;

        public void Setup(TMP_Text text)
        {
            winText = text;
        }

        protected override void Connect()
        {
            Machine.SpinStarted += OnSpinStarted;
            Machine.WinPaid += OnWinPaid;
            Machine.WinShown += OnWinShown;
            ShowWin(0);
        }

        protected override void Disconnect()
        {
            Machine.SpinStarted -= OnSpinStarted;
            Machine.WinPaid -= OnWinPaid;
            Machine.WinShown -= OnWinShown;
        }

        private void OnSpinStarted(SpinContext context)
        {
            ShowWin(0);
        }

        // A bonus game may still follow, so only show what the player can see on the reels
        private void OnWinPaid(SpinContext context)
        {
            ShowWin(context.Outcome.VisibleWin);
        }

        private void OnWinShown(SpinContext context)
        {
            ShowWin(context.Outcome.TotalWin);
        }

        private void ShowWin(long win)
        {
            winText.text = CreditText.Format(win);
        }
    }
}
