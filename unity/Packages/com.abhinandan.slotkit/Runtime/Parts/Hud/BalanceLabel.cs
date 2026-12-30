using TMPro;
using UnityEngine;

namespace SlotKit
{
    /// <summary>Shows the player's credits.</summary>
    [AddComponentMenu("SlotKit/Balance Label")]
    public sealed class BalanceLabel : SlotPart
    {
        [SerializeField]
        private TMP_Text balanceText;

        public void Setup(TMP_Text text)
        {
            balanceText = text;
        }

        // It waits for WinShown instead of listening to the wallet, because the wallet is paid
        // before the win is shown. Otherwise the label would give away what a bonus game is worth.
        protected override void Connect()
        {
            Machine.SpinStarted += Refresh;
            Machine.WinShown += Refresh;
            Refresh(null);
        }

        protected override void Disconnect()
        {
            Machine.SpinStarted -= Refresh;
            Machine.WinShown -= Refresh;
        }

        private void Refresh(SpinContext context)
        {
            balanceText.text = CreditText.Format(Machine.Session.Wallet.Balance);
        }
    }
}
