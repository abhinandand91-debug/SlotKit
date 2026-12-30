using TMPro;
using UnityEngine;

namespace SlotKit
{
    /// <summary>Shows the name and the value of one jackpot.</summary>
    [AddComponentMenu("SlotKit/Add-ons/Jackpot Label")]
    public sealed class JackpotLabel : SlotPart
    {
        [SerializeField]
        private JackpotAddOn jackpot;

        [SerializeField, Min(0), Tooltip("Which jackpot of the machine file; 0 is the first")]
        private int tierIndex;

        [SerializeField]
        private TMP_Text nameText;

        [SerializeField]
        private TMP_Text valueText;

        public void Setup(JackpotAddOn addOn, int tier, TMP_Text nameLabel, TMP_Text valueLabel)
        {
            jackpot = addOn;
            tierIndex = tier;
            nameText = nameLabel;
            valueText = valueLabel;
        }

        protected override void Connect()
        {
            if (jackpot.Feature == null)
            {
                return;
            }

            nameText.text = jackpot.Feature.Tiers[tierIndex].Name;
            jackpot.Feature.Changed += Refresh;
            Refresh();
        }

        protected override void Disconnect()
        {
            if (jackpot.Feature != null)
            {
                jackpot.Feature.Changed -= Refresh;
            }
        }

        private void Refresh()
        {
            valueText.text = CreditText.Format(jackpot.Feature.ValueOfTier(tierIndex));
        }
    }
}
