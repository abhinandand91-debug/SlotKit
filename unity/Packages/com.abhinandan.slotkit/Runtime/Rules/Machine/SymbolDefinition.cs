using System.Collections.Generic;

namespace SlotKit
{
    /// <summary>What a symbol does when it lands.</summary>
    public enum SymbolKind
    {
        /// <summary>Pays on a payline, from the left reel to the right.</summary>
        Regular,
        /// <summary>Replaces any regular symbol on a payline.</summary>
        Wild,
        /// <summary>Pays wherever it lands; it does not need a payline.</summary>
        Scatter,
        /// <summary>Pays nothing by itself. Add-ons look for it, for example a jackpot symbol.</summary>
        Special,
    }

    /// <summary>One symbol of a machine and what it pays.</summary>
    public sealed class SymbolDefinition
    {
        private readonly Dictionary<int, int> multiplierByMatches;

        public SymbolDefinition(string id, SymbolKind kind, Dictionary<int, int> multiplierByMatches)
        {
            Id = id;
            Kind = kind;
            this.multiplierByMatches = multiplierByMatches;
        }

        /// <summary>The symbol's name in the machine file. The picture is found by the same name.</summary>
        public string Id { get; }

        public SymbolKind Kind { get; }

        /// <summary>
        /// How many times the bet this many matching symbols pay, or 0.
        /// Scatters multiply the total bet; all other symbols multiply the line bet.
        /// </summary>
        public int MultiplierFor(int matches)
        {
            return multiplierByMatches.TryGetValue(matches, out int multiplier) ? multiplier : 0;
        }
    }
}
