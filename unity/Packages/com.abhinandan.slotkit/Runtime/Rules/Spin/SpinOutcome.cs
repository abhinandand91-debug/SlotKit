using System.Collections.Generic;

namespace SlotKit
{
    /// <summary>A win on one payline.</summary>
    public sealed class LineWin
    {
        public LineWin(int lineIndex, int symbol, int matches, long amount, List<GridPosition> positions)
        {
            LineIndex = lineIndex;
            Symbol = symbol;
            Matches = matches;
            Amount = amount;
            Positions = positions;
        }

        public int LineIndex { get; }
        public int Symbol { get; }
        public int Matches { get; }
        public long Amount { get; }
        public List<GridPosition> Positions { get; }
    }

    /// <summary>A win from scatters anywhere in the window.</summary>
    public sealed class ScatterWin
    {
        public ScatterWin(long amount, List<GridPosition> positions)
        {
            Amount = amount;
            Positions = positions;
        }

        public long Amount { get; }
        public List<GridPosition> Positions { get; }
    }

    /// <summary>A win added by an add-on, such as a jackpot.</summary>
    public sealed class ExtraWin
    {
        public ExtraWin(string name, long amount, List<GridPosition> positions, bool isSurprise)
        {
            Name = name;
            Amount = amount;
            Positions = positions;
            IsSurprise = isSurprise;
        }

        public string Name { get; }
        public long Amount { get; }
        public List<GridPosition> Positions { get; }

        /// <summary>True when the player finds out the amount in a bonus game, so labels must not show it yet.</summary>
        public bool IsSurprise { get; }
    }

    /// <summary>Everything that happened in one spin. It is complete before the reels start to turn.</summary>
    public sealed class SpinOutcome
    {
        public SpinOutcome(int[] stops, SymbolGrid grid, long lineBet, long totalBet)
        {
            Stops = stops;
            Grid = grid;
            LineBet = lineBet;
            TotalBet = totalBet;
        }

        /// <summary>The strip position that each reel shows in its top row.</summary>
        public int[] Stops { get; }
        public SymbolGrid Grid { get; }
        public long LineBet { get; }
        public long TotalBet { get; }

        public List<LineWin> LineWins { get; } = new List<LineWin>();

        /// <summary>The scatter win, or null.</summary>
        public ScatterWin ScatterWin { get; set; }

        /// <summary>Wins from add-ons. Multiplier does not change them.</summary>
        public List<ExtraWin> ExtraWins { get; } = new List<ExtraWin>();

        /// <summary>Multiplies line and scatter wins, for example during free spins.</summary>
        public int Multiplier { get; set; } = 1;

        /// <summary>Everything this spin pays.</summary>
        public long TotalWin
        {
            get
            {
                return SumWins(true);
            }
        }

        /// <summary>What the player may know as soon as the reels stop: TotalWin without surprises.</summary>
        public long VisibleWin
        {
            get
            {
                return SumWins(false);
            }
        }

        private long SumWins(bool includeSurprises)
        {
            long reelWins = ScatterWin != null ? ScatterWin.Amount : 0;
            foreach (LineWin lineWin in LineWins)
            {
                reelWins += lineWin.Amount;
            }

            long total = reelWins * Multiplier;
            foreach (ExtraWin extraWin in ExtraWins)
            {
                if (includeSurprises || !extraWin.IsSurprise)
                {
                    total += extraWin.Amount;
                }
            }

            return total;
        }
    }
}
