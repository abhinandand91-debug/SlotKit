using System;

namespace SlotKit
{
    // These classes have exactly the shape of a machine file (JSON).
    // Their fields start with a small letter because they must match the names in the file.
    // Game code should use MachineDefinition instead: it is checked and easier to work with.

    /// <summary>Everything written in a machine file.</summary>
    [Serializable]
    public sealed class MachineData
    {
        public int formatVersion;
        public string name;
        public int reels;
        public int rows;
        public SymbolData[] symbols;
        public ReelStripData[] reelStrips;
        public PaylineData[] paylines;
        public int[] lineBets;
        public int defaultLineBet;
        public long startBalance;
        public WinLevelsData winLevels;

        // Settings of the add-ons. Leave one out of the file when the machine does not use it.
        public FreeSpinsData freeSpins;
        public JackpotData jackpot;
        public PickBonusData pickBonus;
    }

    [Serializable]
    public sealed class SymbolData
    {
        public string id;
        /// <summary>"regular", "wild", "scatter" or "special".</summary>
        public string kind;
        public SymbolPayData[] pays;
    }

    [Serializable]
    public sealed class SymbolPayData
    {
        public int matches;
        public int multiplier;
    }

    [Serializable]
    public sealed class ReelStripData
    {
        /// <summary>Symbol ids from top to bottom.</summary>
        public string[] symbols;
    }

    [Serializable]
    public sealed class PaylineData
    {
        /// <summary>The row the line crosses on each reel; 0 is the top row.</summary>
        public int[] rows;
    }

    [Serializable]
    public sealed class WinLevelsData
    {
        public int big;
        public int mega;
        public int epic;
    }

    [Serializable]
    public sealed class FreeSpinsData
    {
        public FreeSpinAwardData[] awards;
        public int winMultiplier;
    }

    [Serializable]
    public sealed class FreeSpinAwardData
    {
        public int scatters;
        public int spins;
    }

    [Serializable]
    public sealed class JackpotData
    {
        public string symbol;
        public JackpotTierData[] tiers;
    }

    [Serializable]
    public sealed class JackpotTierData
    {
        public string name;
        public int symbolCount;
        public long startValue;
        public double contributionPercent;
    }

    [Serializable]
    public sealed class PickBonusData
    {
        public string triggerSymbol;
        public int[] triggerReels;
        public int boxes;
        public int picks;
        public PickPrizeData[] prizes;
    }

    [Serializable]
    public sealed class PickPrizeData
    {
        public int totalBets;
        public int weight;
    }
}
