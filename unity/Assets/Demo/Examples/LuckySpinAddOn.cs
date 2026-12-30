using UnityEngine;

namespace SlotKit.Demo
{
    /// <summary>Put this on an object under a Slot Machine to switch the lucky spins on.</summary>
    [AddComponentMenu("SlotKit/Examples/Lucky Spin Add-on")]
    public sealed class LuckySpinAddOn : SlotPart
    {
        protected override void Connect()
        {
            Machine.AddFeature(new LuckySpinFeature());
        }

        protected override void Disconnect()
        {
        }
    }
}
