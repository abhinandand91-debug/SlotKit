using System;

namespace SlotKit
{
    /// <summary>This many scatters give this many free spins.</summary>
    public sealed class FreeSpinAward
    {
        public FreeSpinAward(int scatters, int spins)
        {
            Scatters = scatters;
            Spins = spins;
        }

        public int Scatters { get; }
        public int Spins { get; }
    }

    public sealed class FreeSpinsSettings
    {
        public FreeSpinsSettings(FreeSpinAward[] awards, int winMultiplier)
        {
            Awards = awards;
            WinMultiplier = winMultiplier;
        }

        public FreeSpinAward[] Awards { get; }

        /// <summary>Line and scatter wins are multiplied by this during free spins.</summary>
        public int WinMultiplier { get; }

        /// <summary>The spins for this many scatters: the best award that is reached, or 0.</summary>
        public int SpinsFor(int scatters)
        {
            int spins = 0;
            foreach (FreeSpinAward award in Awards)
            {
                if (scatters >= award.Scatters)
                {
                    spins = Math.Max(spins, award.Spins);
                }
            }

            return spins;
        }
    }

    /// <summary>Scatters start a round of free spins. More scatters during the round add more spins.</summary>
    public sealed class FreeSpinsFeature : SlotFeature
    {
        private readonly FreeSpinsSettings settings;
        private readonly int scatterSymbol;

        // Free spins are played with the bet that won them
        private long roundLineBet;

        public FreeSpinsFeature(MachineDefinition machine)
        {
            settings = machine.FreeSpins;
            scatterSymbol = machine.IndexOfKind(SymbolKind.Scatter);
        }

        /// <summary>Something below changed.</summary>
        public event Action Changed;

        /// <summary>Free spins that have not been played yet.</summary>
        public int Remaining { get; private set; }

        /// <summary>What the round has won so far. It keeps its value until the next paid spin.</summary>
        public long RoundWin { get; private set; }

        public int WinMultiplier
        {
            get
            {
                return settings.WinMultiplier;
            }
        }

        public override void OnSpinRequested(SpinContext context)
        {
            if (Remaining > 0)
            {
                context.IsFreeSpin = true;
                context.LineBet = roundLineBet;
            }
        }

        public override void OnSpinAccepted(SpinContext context)
        {
            if (context.IsFreeSpin)
            {
                Remaining--;
            }
            else
            {
                RoundWin = 0;
            }

            Changed?.Invoke();
        }

        public override void OnOutcomeDecided(SpinContext context)
        {
            if (context.IsFreeSpin)
            {
                context.Outcome.Multiplier = settings.WinMultiplier;
            }
        }

        public override void OnWinPaid(SpinContext context)
        {
            if (context.IsFreeSpin)
            {
                RoundWin += context.Outcome.TotalWin;
            }

            int wonSpins = settings.SpinsFor(context.Outcome.Grid.PositionsOf(scatterSymbol).Count);
            if (wonSpins > 0)
            {
                roundLineBet = context.LineBet;
                Remaining += wonSpins;
            }

            if (Remaining > 0)
            {
                context.SpinAgain = true;
            }

            Changed?.Invoke();
        }
    }
}
