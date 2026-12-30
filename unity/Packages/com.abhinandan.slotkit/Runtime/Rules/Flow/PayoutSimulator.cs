namespace SlotKit
{
    /// <summary>What many spins paid back.</summary>
    public sealed class PayoutReport
    {
        public long PaidSpins;
        public long FreeSpins;
        public long WinningSpins;
        public long Wagered;
        public long Returned;

        /// <summary>How much of all bets the machine gives back, in percent. Slot games call this RTP.</summary>
        public double ReturnPercent
        {
            get
            {
                return Wagered == 0 ? 0 : 100.0 * Returned / Wagered;
            }
        }

        /// <summary>How many of the paid spins win something, in percent.</summary>
        public double HitPercent
        {
            get
            {
                return PaidSpins == 0 ? 0 : 100.0 * WinningSpins / PaidSpins;
            }
        }
    }

    /// <summary>Plays many spins without graphics to measure what a machine pays back.</summary>
    public static class PayoutSimulator
    {
        // More credits than any test needs, but small enough to be exact in JavaScript too
        private const long PlentyOfCredits = 1000000000000000;

        public static PayoutReport Run(MachineDefinition machine, int paidSpins, uint seed, int lineBetIndex)
        {
            var session = new GameSession(machine);
            session.Bet.Select(lineBetIndex);
            session.Wallet.Add(PlentyOfCredits);
            var random = new SeededRandom(seed);
            var flow = new SpinFlow(session, new SpinEngine(machine, random));
            StandardFeatures.AddTo(flow.Features, machine, random);

            var report = new PayoutReport();
            bool spinAgain = false;
            while (report.PaidSpins < paidSpins || spinAgain)
            {
                SpinContext context = flow.RequestSpin();
                Count(context, report);
                flow.PayWin();
                spinAgain = context.SpinAgain;
                flow.Finish();
            }

            return report;
        }

        private static void Count(SpinContext context, PayoutReport report)
        {
            report.Returned += context.Outcome.TotalWin;
            if (context.IsFreeSpin)
            {
                report.FreeSpins++;
                return;
            }

            report.PaidSpins++;
            report.Wagered += context.TotalBet;
            if (context.Outcome.TotalWin > 0)
            {
                report.WinningSpins++;
            }
        }
    }
}
