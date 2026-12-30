using System.Collections.Generic;

namespace SlotKit
{
    /// <summary>One way of winning. Write a new class with this interface to add another one.</summary>
    public interface IWinRule
    {
        /// <summary>Looks at the outcome's grid and adds the wins it finds to the outcome.</summary>
        void FindWins(MachineDefinition machine, SpinOutcome outcome);
    }

    /// <summary>Matching symbols on a payline, starting at the left reel. Wilds replace regular symbols.</summary>
    public sealed class PaylineRule : IWinRule
    {
        public void FindWins(MachineDefinition machine, SpinOutcome outcome)
        {
            for (int lineIndex = 0; lineIndex < machine.Paylines.Length; lineIndex++)
            {
                LineWin win = FindBestWin(machine, outcome, lineIndex);
                if (win != null)
                {
                    outcome.LineWins.Add(win);
                }
            }
        }

        // A line that starts with wilds can win in two ways: with the wilds alone, or with the
        // first regular symbol and the wilds before it. The player gets the better one.
        private static LineWin FindBestWin(MachineDefinition machine, SpinOutcome outcome, int lineIndex)
        {
            int[] rows = machine.Paylines[lineIndex];
            int firstSymbol = outcome.Grid.SymbolAt(0, rows[0]);
            int mainSymbol = FirstSymbolThatIsNotWild(machine, outcome.Grid, rows);

            LineWin wildWin = null;
            if (machine.Symbols[firstSymbol].Kind == SymbolKind.Wild)
            {
                wildWin = FindWinOf(firstSymbol, machine, outcome, lineIndex);
            }

            LineWin mainWin = null;
            if (mainSymbol >= 0 && machine.Symbols[mainSymbol].Kind == SymbolKind.Regular)
            {
                mainWin = FindWinOf(mainSymbol, machine, outcome, lineIndex);
            }

            if (wildWin == null)
            {
                return mainWin;
            }

            return mainWin != null && mainWin.Amount > wildWin.Amount ? mainWin : wildWin;
        }

        private static int FirstSymbolThatIsNotWild(MachineDefinition machine, SymbolGrid grid, int[] rows)
        {
            for (int reel = 0; reel < rows.Length; reel++)
            {
                int symbol = grid.SymbolAt(reel, rows[reel]);
                if (machine.Symbols[symbol].Kind != SymbolKind.Wild)
                {
                    return symbol;
                }
            }

            return -1;
        }

        // The win of one symbol on this line, or null when it does not pay
        private static LineWin FindWinOf(int symbol, MachineDefinition machine, SpinOutcome outcome, int lineIndex)
        {
            int[] rows = machine.Paylines[lineIndex];
            int matches = CountMatches(symbol, machine, outcome.Grid, rows);
            int multiplier = machine.Symbols[symbol].MultiplierFor(matches);
            if (multiplier == 0)
            {
                return null;
            }

            var positions = new List<GridPosition>(matches);
            for (int reel = 0; reel < matches; reel++)
            {
                positions.Add(new GridPosition(reel, rows[reel]));
            }

            return new LineWin(lineIndex, symbol, matches, multiplier * outcome.LineBet, positions);
        }

        private static int CountMatches(int symbol, MachineDefinition machine, SymbolGrid grid, int[] rows)
        {
            bool wildsHelp = machine.Symbols[symbol].Kind == SymbolKind.Regular;
            int matches = 0;
            while (matches < rows.Length)
            {
                int shown = grid.SymbolAt(matches, rows[matches]);
                bool isWild = machine.Symbols[shown].Kind == SymbolKind.Wild;
                if (shown != symbol && !(wildsHelp && isWild))
                {
                    break;
                }

                matches++;
            }

            return matches;
        }
    }

    /// <summary>Enough scatters anywhere in the window pay a multiple of the total bet.</summary>
    public sealed class ScatterRule : IWinRule
    {
        public void FindWins(MachineDefinition machine, SpinOutcome outcome)
        {
            int scatter = machine.IndexOfKind(SymbolKind.Scatter);
            if (scatter < 0)
            {
                return;
            }

            List<GridPosition> positions = outcome.Grid.PositionsOf(scatter);
            int multiplier = machine.Symbols[scatter].MultiplierFor(positions.Count);
            if (multiplier > 0)
            {
                outcome.ScatterWin = new ScatterWin(multiplier * outcome.TotalBet, positions);
            }
        }
    }
}
