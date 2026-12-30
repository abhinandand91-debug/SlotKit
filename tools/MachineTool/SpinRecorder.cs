using System.Collections.Generic;

namespace SlotKit.MachineTool
{
    public sealed class TestSpinsData
    {
        public string machine;
        public uint seed;
        public TestSpinData[] spins;
    }

    public sealed class TestSpinData
    {
        public int[] stops;
        public bool isFreeSpin;
        public int lineWins;
        public long visibleWin;
        public long totalWin;
        public long balance;
        public int freeSpinsLeft;
        public long[] jackpots;
    }

    // Plays a fixed number of spins and writes down everything a player could notice
    public static class SpinRecorder
    {
        private const uint Seed = 2027;
        private const int SpinCount = 1500;
        private const int SpinsPerBet = 50;
        private const long ExtraCredits = 10000000;

        public static TestSpinsData Record(MachineDefinition machine, string machineFileName)
        {
            var session = new GameSession(machine);
            session.Wallet.Add(ExtraCredits);
            var random = new SeededRandom(Seed);
            var flow = new SpinFlow(session, new SpinEngine(machine, random));

            FreeSpinsFeature freeSpins = machine.FreeSpins != null ? new FreeSpinsFeature(machine) : null;
            JackpotFeature jackpot = machine.Jackpot != null ? new JackpotFeature(machine) : null;
            PickBonusFeature pickBonus = machine.PickBonus != null ? new PickBonusFeature(machine, random) : null;
            foreach (SlotFeature feature in new SlotFeature[] { freeSpins, jackpot, pickBonus })
            {
                if (feature != null)
                {
                    flow.Features.Add(feature);
                }
            }

            var spins = new List<TestSpinData>();
            for (int spinIndex = 0; spinIndex < SpinCount; spinIndex++)
            {
                if (spinIndex % SpinsPerBet == 0)
                {
                    ChangeBet(session.Bet);
                }

                SpinContext context = flow.RequestSpin();
                flow.PayWin();
                spins.Add(Describe(context, session, freeSpins, jackpot));
                flow.Finish();
            }

            return new TestSpinsData { machine = machineFileName, seed = Seed, spins = spins.ToArray() };
        }

        // Goes up through every bet, then starts again at the lowest one
        private static void ChangeBet(Bet bet)
        {
            if (bet.CanIncrease)
            {
                bet.Increase();
                return;
            }

            while (bet.CanDecrease)
            {
                bet.Decrease();
            }
        }

        private static TestSpinData Describe(SpinContext context, GameSession session, FreeSpinsFeature freeSpins, JackpotFeature jackpot)
        {
            var jackpots = new long[jackpot != null ? jackpot.Tiers.Count : 0];
            for (int tierIndex = 0; tierIndex < jackpots.Length; tierIndex++)
            {
                jackpots[tierIndex] = jackpot.ValueOfTier(tierIndex);
            }

            return new TestSpinData
            {
                stops = context.Outcome.Stops,
                isFreeSpin = context.IsFreeSpin,
                lineWins = context.Outcome.LineWins.Count,
                visibleWin = context.Outcome.VisibleWin,
                totalWin = context.Outcome.TotalWin,
                balance = session.Wallet.Balance,
                freeSpinsLeft = freeSpins != null ? freeSpins.Remaining : 0,
                jackpots = jackpots,
            };
        }
    }
}
