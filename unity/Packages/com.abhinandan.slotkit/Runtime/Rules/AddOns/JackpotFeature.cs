using System;
using System.Collections.Generic;

namespace SlotKit
{
    /// <summary>One jackpot, for example Mini or Grand.</summary>
    public sealed class JackpotTier
    {
        public JackpotTier(string name, int symbolCount, long startValue, double contributionPercent)
        {
            Name = name;
            SymbolCount = symbolCount;
            StartValue = startValue;
            ContributionPercent = contributionPercent;
        }

        public string Name { get; }

        /// <summary>How many jackpot symbols win it, anywhere in the window.</summary>
        public int SymbolCount { get; }

        /// <summary>Its value at the start, and again after somebody wins it.</summary>
        public long StartValue { get; }

        /// <summary>The part of every bet that makes it grow, in percent.</summary>
        public double ContributionPercent { get; }
    }

    public sealed class JackpotSettings
    {
        public JackpotSettings(int symbol, JackpotTier[] tiers)
        {
            Symbol = symbol;
            Tiers = tiers;
        }

        public int Symbol { get; }
        public JackpotTier[] Tiers { get; }
    }

    /// <summary>Jackpots that grow with every bet until enough jackpot symbols land.</summary>
    public sealed class JackpotFeature : SlotFeature
    {
        private const int HundredthsPerCredit = 100;

        private readonly JackpotSettings settings;

        // Small bets add less than one credit, so the values are kept in hundredths of a credit
        private readonly long[] hundredths;

        public JackpotFeature(MachineDefinition machine)
        {
            settings = machine.Jackpot;
            hundredths = new long[settings.Tiers.Length];
            for (int tierIndex = 0; tierIndex < hundredths.Length; tierIndex++)
            {
                hundredths[tierIndex] = settings.Tiers[tierIndex].StartValue * HundredthsPerCredit;
            }
        }

        /// <summary>One or more jackpots have a new value.</summary>
        public event Action Changed;

        public override int Order
        {
            get
            {
                return 20;
            }
        }

        public IReadOnlyList<JackpotTier> Tiers
        {
            get
            {
                return settings.Tiers;
            }
        }

        /// <summary>The jackpot's value in whole credits.</summary>
        public long ValueOfTier(int tierIndex)
        {
            return hundredths[tierIndex] / HundredthsPerCredit;
        }

        public override void OnSpinAccepted(SpinContext context)
        {
            if (context.IsFreeSpin)
            {
                return;
            }

            for (int tierIndex = 0; tierIndex < hundredths.Length; tierIndex++)
            {
                // One percent of a credit is exactly one hundredth, so no conversion is needed
                double share = context.TotalBet * settings.Tiers[tierIndex].ContributionPercent;
                hundredths[tierIndex] += (long)Math.Floor(share + 0.5);
            }

            Changed?.Invoke();
        }

        public override void OnOutcomeDecided(SpinContext context)
        {
            List<GridPosition> positions = context.Outcome.Grid.PositionsOf(settings.Symbol);
            int tierIndex = FindWonTier(positions.Count);
            if (tierIndex < 0)
            {
                return;
            }

            JackpotTier tier = settings.Tiers[tierIndex];
            context.Outcome.ExtraWins.Add(new ExtraWin(tier.Name, ValueOfTier(tierIndex), positions, false));
            hundredths[tierIndex] = tier.StartValue * HundredthsPerCredit;
        }

        // The label may only drop back once the player has seen the win
        public override void OnWinPaid(SpinContext context)
        {
            Changed?.Invoke();
        }

        // The tier that needs the most symbols of those that are reached, or -1
        private int FindWonTier(int symbolCount)
        {
            int best = -1;
            for (int tierIndex = 0; tierIndex < settings.Tiers.Length; tierIndex++)
            {
                int needed = settings.Tiers[tierIndex].SymbolCount;
                if (symbolCount >= needed && (best < 0 || needed > settings.Tiers[best].SymbolCount))
                {
                    best = tierIndex;
                }
            }

            return best;
        }
    }
}
