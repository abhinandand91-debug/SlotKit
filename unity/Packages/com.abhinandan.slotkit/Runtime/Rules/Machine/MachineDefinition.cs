namespace SlotKit
{
    /// <summary>How big a win is compared to the bet.</summary>
    public enum WinLevel
    {
        None,
        Normal,
        Big,
        Mega,
        Epic,
    }

    /// <summary>
    /// A machine that has been checked and is ready to play. MachineReader creates it from a machine file.
    /// Symbols are used by their index in Symbols, because comparing numbers is faster than comparing names.
    /// </summary>
    public sealed class MachineDefinition
    {
        public string Name;
        public int Reels;
        public int Rows;
        public SymbolDefinition[] Symbols;

        /// <summary>One strip of symbol indices per reel. A reel shows Rows symbols in a row from its strip.</summary>
        public int[][] ReelStrips;

        /// <summary>For each payline, the row it crosses on each reel. Row 0 is the top row.</summary>
        public int[][] Paylines;

        public int[] LineBets;
        public int DefaultLineBetIndex;
        public long StartBalance;

        // A win of this many total bets counts as big, mega or epic
        public int BigWinMultiplier;
        public int MegaWinMultiplier;
        public int EpicWinMultiplier;

        // Add-on settings; null when the machine file does not have them
        public FreeSpinsSettings FreeSpins;
        public JackpotSettings Jackpot;
        public PickBonusSettings PickBonus;

        /// <summary>The index of the symbol with this id, or -1.</summary>
        public int IndexOfSymbol(string id)
        {
            for (int symbolIndex = 0; symbolIndex < Symbols.Length; symbolIndex++)
            {
                if (Symbols[symbolIndex].Id == id)
                {
                    return symbolIndex;
                }
            }

            return -1;
        }

        /// <summary>The index of the first symbol of this kind, or -1.</summary>
        public int IndexOfKind(SymbolKind kind)
        {
            for (int symbolIndex = 0; symbolIndex < Symbols.Length; symbolIndex++)
            {
                if (Symbols[symbolIndex].Kind == kind)
                {
                    return symbolIndex;
                }
            }

            return -1;
        }

        public WinLevel WinLevelOf(long win, long totalBet)
        {
            if (win <= 0)
            {
                return WinLevel.None;
            }

            if (win >= totalBet * EpicWinMultiplier)
            {
                return WinLevel.Epic;
            }

            if (win >= totalBet * MegaWinMultiplier)
            {
                return WinLevel.Mega;
            }

            return win >= totalBet * BigWinMultiplier ? WinLevel.Big : WinLevel.Normal;
        }
    }
}
