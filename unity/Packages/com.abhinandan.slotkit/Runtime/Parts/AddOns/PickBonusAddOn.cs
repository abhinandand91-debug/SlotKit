using UnityEngine;

namespace SlotKit
{
    /// <summary>
    /// Switches on the bonus game where the player opens boxes. The settings are under "pickBonus" in the machine file.
    /// PickBonusView shows the game.
    /// </summary>
    [DefaultExecutionOrder(-50)] // Add-ons start before the views that show their values
    [AddComponentMenu("SlotKit/Add-ons/Pick Bonus")]
    public sealed class PickBonusAddOn : SlotPart
    {
        /// <summary>The rules of the bonus game, or null when the machine file has no settings for it.</summary>
        public PickBonusFeature Feature { get; private set; }

        protected override void Connect()
        {
            if (Machine.Definition.PickBonus == null)
            {
                Debug.LogWarning($"SlotKit: \"{name}\" does nothing, because the machine file has no pickBonus settings.", this);
                return;
            }

            Feature = new PickBonusFeature(Machine.Definition, Machine.Random);
            Machine.AddFeature(Feature);
        }

        protected override void Disconnect()
        {
        }
    }
}
