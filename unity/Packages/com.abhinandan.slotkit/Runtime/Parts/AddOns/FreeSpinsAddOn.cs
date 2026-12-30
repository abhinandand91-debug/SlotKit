using UnityEngine;

namespace SlotKit
{
    /// <summary>Switches on free spins. The settings are under "freeSpins" in the machine file.</summary>
    [DefaultExecutionOrder(-50)] // Add-ons start before the labels that show their values
    [AddComponentMenu("SlotKit/Add-ons/Free Spins")]
    public sealed class FreeSpinsAddOn : SlotPart
    {
        /// <summary>The rules and numbers of the free spins, or null when the machine file has no settings for them.</summary>
        public FreeSpinsFeature Feature { get; private set; }

        protected override void Connect()
        {
            if (Machine.Definition.FreeSpins == null)
            {
                Debug.LogWarning($"SlotKit: \"{name}\" does nothing, because the machine file has no freeSpins settings.", this);
                return;
            }

            Feature = new FreeSpinsFeature(Machine.Definition);
            Machine.AddFeature(Feature);
        }

        protected override void Disconnect()
        {
        }
    }
}
