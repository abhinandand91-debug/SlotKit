using TMPro;
using UnityEngine;

namespace SlotKit
{
    /// <summary>One line of text that tells the player what is going on.</summary>
    [AddComponentMenu("SlotKit/Message Label")]
    public sealed class MessageLabel : SlotPart
    {
        [SerializeField]
        private TMP_Text messageText;

        [Header("What it says")]
        [SerializeField]
        private string beforeFirstSpin = "PRESS SPIN TO PLAY";

        [SerializeField]
        private string whileSpinning = "GOOD LUCK!";

        [SerializeField]
        private string withoutWin = "";

        [SerializeField]
        private string normalWin = "YOU WIN!";

        [SerializeField]
        private string bigWin = "BIG WIN!";

        [SerializeField]
        private string megaWin = "MEGA WIN!";

        [SerializeField]
        private string epicWin = "EPIC WIN!";

        public void Setup(TMP_Text text)
        {
            messageText = text;
        }

        protected override void Connect()
        {
            Machine.SpinStarted += OnSpinStarted;
            Machine.SpinRefused += ShowMessage;
            Machine.WinPaid += OnWinPaid;
            ShowMessage(beforeFirstSpin);
        }

        protected override void Disconnect()
        {
            Machine.SpinStarted -= OnSpinStarted;
            Machine.SpinRefused -= ShowMessage;
            Machine.WinPaid -= OnWinPaid;
        }

        private void OnSpinStarted(SpinContext context)
        {
            ShowMessage(whileSpinning);
        }

        private void OnWinPaid(SpinContext context)
        {
            SpinOutcome outcome = context.Outcome;
            ShowMessage(MessageFor(Machine.Definition.WinLevelOf(outcome.VisibleWin, outcome.TotalBet)));
        }

        private string MessageFor(WinLevel level)
        {
            switch (level)
            {
                case WinLevel.Epic:
                    return epicWin;
                case WinLevel.Mega:
                    return megaWin;
                case WinLevel.Big:
                    return bigWin;
                case WinLevel.Normal:
                    return normalWin;
                default:
                    return withoutWin;
            }
        }

        private void ShowMessage(string message)
        {
            messageText.text = message;
        }
    }
}
