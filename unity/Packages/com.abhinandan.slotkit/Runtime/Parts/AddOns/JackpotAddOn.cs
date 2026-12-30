using UnityEngine;

namespace SlotKit
{
    /// <summary>Switches on jackpots. The settings are under "jackpot" in the machine file.</summary>
    [DefaultExecutionOrder(-50)] // Add-ons start before the labels that show their values
    [AddComponentMenu("SlotKit/Add-ons/Jackpot")]
    public sealed class JackpotAddOn : SlotPart
    {
        /// <summary>The rules and values of the jackpots, or null when the machine file has no settings for them.</summary>
        public JackpotFeature Feature { get; private set; }

        protected override void Connect()
        {
            if (Machine.Definition.Jackpot == null)
            {
                Debug.LogWarning($"SlotKit: \"{name}\" does nothing, because the machine file has no jackpot settings.", this);
                return;
            }

            Feature = new JackpotFeature(Machine.Definition);
            Machine.AddFeature(Feature);
        }

        protected override void Disconnect()
        {
        }
    }
}
