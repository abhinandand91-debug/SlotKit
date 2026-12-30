using System;

namespace SlotKit
{
    /// <summary>Decides where the reels stop and what that wins. It knows nothing about credits or graphics.</summary>
    public sealed class SpinEngine
    {
        private readonly MachineDefinition machine;
        private readonly IRandom random;
        private readonly IWinRule[] winRules;
        private int[] forcedStops;

        /// <summary>Uses paylines and scatters.</summary>
        public SpinEngine(MachineDefinition machine, IRandom random)
            : this(machine, random, new PaylineRule(), new ScatterRule())
        {
        }

        /// <summary>Uses your own list of win rules.</summary>
        public SpinEngine(MachineDefinition machine, IRandom random, params IWinRule[] winRules)
        {
            this.machine = machine;
            this.random = random;
            this.winRules = winRules;
        }

        public SpinOutcome Spin(long lineBet)
        {
            int[] stops = forcedStops ?? ChooseRandomStops();
            forcedStops = null;
            return OutcomeAt(stops, lineBet);
        }

        /// <summary>What these stops would win. Nothing here is random.</summary>
        public SpinOutcome OutcomeAt(int[] stops, long lineBet)
        {
            var grid = new SymbolGrid(machine, stops);
            var outcome = new SpinOutcome(stops, grid, lineBet, lineBet * machine.Paylines.Length);
            foreach (IWinRule winRule in winRules)
            {
                winRule.FindWins(machine, outcome);
            }

            return outcome;
        }

        /// <summary>For testing: the next spin stops here instead of at random.</summary>
        public void ForceNextStops(int[] stops)
        {
            if (stops.Length != machine.Reels)
            {
                throw new ArgumentException($"Expected {machine.Reels} stops, one for each reel, but got {stops.Length}.");
            }

            forcedStops = stops;
        }

        private int[] ChooseRandomStops()
        {
            var stops = new int[machine.Reels];
            for (int reel = 0; reel < stops.Length; reel++)
            {
                stops[reel] = random.Next(machine.ReelStrips[reel].Length);
            }

            return stops;
        }
    }
}
