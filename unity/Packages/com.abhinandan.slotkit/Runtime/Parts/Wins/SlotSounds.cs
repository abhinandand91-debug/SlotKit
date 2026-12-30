using UnityEngine;

namespace SlotKit
{
    /// <summary>Plays a sound at each moment of a spin. Leave a sound empty to skip it.</summary>
    [AddComponentMenu("SlotKit/Slot Sounds")]
    public sealed class SlotSounds : SlotPart
    {
        [SerializeField]
        private AudioSource audioSource;

        [SerializeField]
        private AudioClip spin;

        [SerializeField]
        private AudioClip reelStop;

        [SerializeField]
        private AudioClip win;

        [SerializeField, Tooltip("For big, mega and epic wins")]
        private AudioClip bigWin;

        [SerializeField, Tooltip("When there are not enough credits")]
        private AudioClip refused;

        public void Setup(AudioSource source, AudioClip spinClip, AudioClip reelStopClip, AudioClip winClip, AudioClip bigWinClip, AudioClip refusedClip)
        {
            audioSource = source;
            spin = spinClip;
            reelStop = reelStopClip;
            win = winClip;
            bigWin = bigWinClip;
            refused = refusedClip;
        }

        protected override void Connect()
        {
            Machine.SpinStarted += OnSpinStarted;
            Machine.SpinRefused += OnSpinRefused;
            Machine.ReelStopped += OnReelStopped;
            Machine.WinPaid += OnWinPaid;
        }

        protected override void Disconnect()
        {
            Machine.SpinStarted -= OnSpinStarted;
            Machine.SpinRefused -= OnSpinRefused;
            Machine.ReelStopped -= OnReelStopped;
            Machine.WinPaid -= OnWinPaid;
        }

        private void OnSpinStarted(SpinContext context)
        {
            Play(spin);
        }

        private void OnSpinRefused(string reason)
        {
            Play(refused);
        }

        private void OnReelStopped(int reelIndex)
        {
            Play(reelStop);
        }

        private void OnWinPaid(SpinContext context)
        {
            SpinOutcome outcome = context.Outcome;
            WinLevel level = Machine.Definition.WinLevelOf(outcome.VisibleWin, outcome.TotalBet);
            if (level >= WinLevel.Big)
            {
                Play(bigWin);
            }
            else if (level == WinLevel.Normal)
            {
                Play(win);
            }
        }

        private void Play(AudioClip clip)
        {
            if (clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
