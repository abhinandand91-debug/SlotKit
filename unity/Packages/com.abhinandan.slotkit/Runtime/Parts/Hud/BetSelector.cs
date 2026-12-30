using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotKit
{
    /// <summary>Shows the total bet, with one button to raise it and one to lower it.</summary>
    [AddComponentMenu("SlotKit/Bet Selector")]
    public sealed class BetSelector : SlotPart
    {
        [SerializeField]
        private Button raiseButton;

        [SerializeField]
        private Button lowerButton;

        [SerializeField]
        private TMP_Text betText;

        public void Setup(Button raise, Button lower, TMP_Text text)
        {
            raiseButton = raise;
            lowerButton = lower;
            betText = text;
        }

        protected override void Connect()
        {
            raiseButton.onClick.AddListener(Machine.Session.Bet.Increase);
            lowerButton.onClick.AddListener(Machine.Session.Bet.Decrease);
            Machine.Session.Bet.Changed += Refresh;
            Machine.BusyChanged += Refresh;
            Refresh();
        }

        protected override void Disconnect()
        {
            raiseButton.onClick.RemoveListener(Machine.Session.Bet.Increase);
            lowerButton.onClick.RemoveListener(Machine.Session.Bet.Decrease);
            Machine.Session.Bet.Changed -= Refresh;
            Machine.BusyChanged -= Refresh;
        }

        private void Refresh()
        {
            Bet bet = Machine.Session.Bet;
            betText.text = CreditText.Format(bet.TotalBet);
            raiseButton.interactable = !Machine.IsBusy && bet.CanIncrease;
            lowerButton.interactable = !Machine.IsBusy && bet.CanDecrease;
        }
    }
}
