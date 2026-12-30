using UnityEngine;
using UnityEngine.Events;

namespace SlotKit
{
    /// <summary>Shows the machine's events in the Inspector, so you can react to them without writing code.</summary>
    [AddComponentMenu("SlotKit/Slot Events")]
    public sealed class SlotEvents : SlotPart
    {
        [SerializeField]
        private UnityEvent spinStarted = new UnityEvent();

        [SerializeField, Tooltip("Gives the number of the reel; 0 is the left one")]
        private UnityEvent<int> reelStopped = new UnityEvent<int>();

        [SerializeField, Tooltip("Only called when the spin won something")]
        private UnityEvent won = new UnityEvent();

        [SerializeField]
        private UnityEvent spinFinished = new UnityEvent();

        protected override void Connect()
        {
            Machine.SpinStarted += OnSpinStarted;
            Machine.ReelStopped += OnReelStopped;
            Machine.WinPaid += OnWinPaid;
            Machine.WinShown += OnWinShown;
        }

        protected override void Disconnect()
        {
            Machine.SpinStarted -= OnSpinStarted;
            Machine.ReelStopped -= OnReelStopped;
            Machine.WinPaid -= OnWinPaid;
            Machine.WinShown -= OnWinShown;
        }

        private void OnSpinStarted(SpinContext context)
        {
            spinStarted.Invoke();
        }

        private void OnReelStopped(int reelIndex)
        {
            reelStopped.Invoke(reelIndex);
        }

        private void OnWinPaid(SpinContext context)
        {
            if (context.Outcome.VisibleWin > 0)
            {
                won.Invoke();
            }
        }

        private void OnWinShown(SpinContext context)
        {
            spinFinished.Invoke();
        }
    }
}
