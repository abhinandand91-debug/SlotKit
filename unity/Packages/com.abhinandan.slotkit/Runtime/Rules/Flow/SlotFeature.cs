using System.Collections.Generic;

namespace SlotKit
{
    /// <summary>
    /// The base class of every add-on's rules. Override only the moments you need.
    /// They are called in this order: OnSpinRequested, OnSpinAccepted, OnOutcomeDecided, OnWinPaid.
    /// </summary>
    public abstract class SlotFeature
    {
        /// <summary>Features with a lower number go first.</summary>
        public virtual int Order
        {
            get
            {
                return 0;
            }
        }

        /// <summary>The player wants to spin. The spin can still be refused, so do not change your own state here.</summary>
        public virtual void OnSpinRequested(SpinContext context)
        {
        }

        /// <summary>The bet has been taken and the spin will happen.</summary>
        public virtual void OnSpinAccepted(SpinContext context)
        {
        }

        /// <summary>The result is known but the player has not seen it. Add wins or multipliers here.</summary>
        public virtual void OnOutcomeDecided(SpinContext context)
        {
        }

        /// <summary>The reels have stopped and the win has been paid. Ask for another spin here if you need one.</summary>
        public virtual void OnWinPaid(SpinContext context)
        {
        }
    }

    /// <summary>The features of a machine, always sorted by their Order.</summary>
    public sealed class FeatureList
    {
        private readonly List<SlotFeature> features = new List<SlotFeature>();

        public void Add(SlotFeature feature)
        {
            int insertAt = 0;
            while (insertAt < features.Count && features[insertAt].Order <= feature.Order)
            {
                insertAt++;
            }

            features.Insert(insertAt, feature);
        }

        public void SpinRequested(SpinContext context)
        {
            foreach (SlotFeature feature in features)
            {
                feature.OnSpinRequested(context);
            }
        }

        public void SpinAccepted(SpinContext context)
        {
            foreach (SlotFeature feature in features)
            {
                feature.OnSpinAccepted(context);
            }
        }

        public void OutcomeDecided(SpinContext context)
        {
            foreach (SlotFeature feature in features)
            {
                feature.OnOutcomeDecided(context);
            }
        }

        public void WinPaid(SpinContext context)
        {
            foreach (SlotFeature feature in features)
            {
                feature.OnWinPaid(context);
            }
        }
    }
}
