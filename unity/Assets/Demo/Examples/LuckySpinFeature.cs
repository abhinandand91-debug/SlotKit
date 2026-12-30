namespace SlotKit.Demo
{
    /// <summary>The rules of an example add-on: every tenth paid spin pays double.</summary>
    public sealed class LuckySpinFeature : SlotFeature
    {
        private const int SpinsBetweenLuckySpins = 10;

        private int paidSpins;

        public override void OnSpinAccepted(SpinContext context)
        {
            if (!context.IsFreeSpin)
            {
                paidSpins++;
            }
        }

        public override void OnOutcomeDecided(SpinContext context)
        {
            if (!context.IsFreeSpin && paidSpins % SpinsBetweenLuckySpins == 0)
            {
                context.Outcome.Multiplier *= 2;
            }
        }
    }
}
