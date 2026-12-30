using TMPro;
using UnityEngine;

namespace SlotKit
{
    /// <summary>Shows how many free spins are left, and what they won in the end.</summary>
    [AddComponentMenu("SlotKit/Add-ons/Free Spins Label")]
    public sealed class FreeSpinsLabel : SlotPart
    {
        [SerializeField]
        private FreeSpinsAddOn freeSpins;

        [SerializeField]
        private TMP_Text label;

        public void Setup(FreeSpinsAddOn addOn, TMP_Text text)
        {
            freeSpins = addOn;
            label = text;
        }

        protected override void Connect()
        {
            label.text = "";
            if (freeSpins.Feature != null)
            {
                freeSpins.Feature.Changed += Refresh;
            }
        }

        protected override void Disconnect()
        {
            if (freeSpins.Feature != null)
            {
                freeSpins.Feature.Changed -= Refresh;
            }
        }

        private void Refresh()
        {
            FreeSpinsFeature feature = freeSpins.Feature;
            if (feature.Remaining > 0)
            {
                label.text = $"FREE SPINS LEFT: {feature.Remaining}   ALL WINS x{feature.WinMultiplier}";
            }
            else if (feature.RoundWin > 0)
            {
                label.text = $"FREE SPINS WON {CreditText.Format(feature.RoundWin)}";
            }
            else
            {
                label.text = "";
            }
        }
    }
}
