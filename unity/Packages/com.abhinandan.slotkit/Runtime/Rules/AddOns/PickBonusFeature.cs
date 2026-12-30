using System.Collections.Generic;

namespace SlotKit
{
    /// <summary>A prize that can be in a box. A higher weight makes it more common.</summary>
    public sealed class PickPrize
    {
        public PickPrize(int totalBets, int weight)
        {
            TotalBets = totalBets;
            Weight = weight;
        }

        public int TotalBets { get; }
        public int Weight { get; }
    }

    public sealed class PickBonusSettings
    {
        public PickBonusSettings(int triggerSymbol, int[] triggerReels, int boxes, int picks, PickPrize[] prizes)
        {
            TriggerSymbol = triggerSymbol;
            TriggerReels = triggerReels;
            Boxes = boxes;
            Picks = picks;
            Prizes = prizes;
        }

        public int TriggerSymbol { get; }

        /// <summary>Every one of these reels must show the trigger symbol.</summary>
        public int[] TriggerReels { get; }
        public int Boxes { get; }
        public int Picks { get; }
        public PickPrize[] Prizes { get; }
    }

    /// <summary>
    /// One round of the bonus game. The prizes are decided before it starts: the first box the player
    /// opens holds the first prize, whichever box that is. So the choice is fun, but it cannot change the odds.
    /// </summary>
    public sealed class PickBonusRound
    {
        private readonly long[] prizes;

        public PickBonusRound(long[] prizes, int picks)
        {
            this.prizes = prizes;
            Picks = picks;
        }

        /// <summary>How many boxes the player may open.</summary>
        public int Picks { get; }

        public int Boxes
        {
            get
            {
                return prizes.Length;
            }
        }

        /// <summary>The credits in the box that is opened first (0), second (1) and so on.</summary>
        public long PrizeOfPick(int pickIndex)
        {
            return prizes[pickIndex];
        }

        /// <summary>What the whole round pays.</summary>
        public long TotalPrize
        {
            get
            {
                long total = 0;
                for (int pickIndex = 0; pickIndex < Picks; pickIndex++)
                {
                    total += prizes[pickIndex];
                }

                return total;
            }
        }
    }

    /// <summary>The trigger symbol on every trigger reel opens a game where the player picks boxes.</summary>
    public sealed class PickBonusFeature : SlotFeature
    {
        public const string WinName = "Bonus";

        private readonly PickBonusSettings settings;
        private readonly IRandom random;

        public PickBonusFeature(MachineDefinition machine, IRandom random)
        {
            settings = machine.PickBonus;
            this.random = random;
        }

        /// <summary>The round that this spin opened, or null.</summary>
        public PickBonusRound Round { get; private set; }

        public override int Order
        {
            get
            {
                return 10;
            }
        }

        public override void OnOutcomeDecided(SpinContext context)
        {
            Round = null;
            SpinOutcome outcome = context.Outcome;
            List<GridPosition> positions = outcome.Grid.PositionsOf(settings.TriggerSymbol);
            if (!CoversEveryTriggerReel(positions))
            {
                return;
            }

            Round = DrawRound(outcome.TotalBet);
            outcome.ExtraWins.Add(new ExtraWin(WinName, Round.TotalPrize, positions, true));
        }

        private bool CoversEveryTriggerReel(List<GridPosition> positions)
        {
            foreach (int reel in settings.TriggerReels)
            {
                if (!positions.Exists(position => position.Reel == reel))
                {
                    return false;
                }
            }

            return true;
        }

        private PickBonusRound DrawRound(long totalBet)
        {
            var prizes = new long[settings.Boxes];
            for (int boxIndex = 0; boxIndex < prizes.Length; boxIndex++)
            {
                prizes[boxIndex] = DrawPrize().TotalBets * totalBet;
            }

            return new PickBonusRound(prizes, settings.Picks);
        }

        // Think of a line where each prize takes as much space as its weight. A random point picks the prize.
        private PickPrize DrawPrize()
        {
            int totalWeight = 0;
            foreach (PickPrize prize in settings.Prizes)
            {
                totalWeight += prize.Weight;
            }

            int point = random.Next(totalWeight);
            foreach (PickPrize prize in settings.Prizes)
            {
                if (point < prize.Weight)
                {
                    return prize;
                }

                point -= prize.Weight;
            }

            return settings.Prizes[settings.Prizes.Length - 1];
        }
    }
}
