using System.Collections.Generic;

namespace SlotKit
{
    /// <summary>One cell of the window: reel 0 is the left reel and row 0 is the top row.</summary>
    public readonly struct GridPosition
    {
        public readonly int Reel;
        public readonly int Row;

        public GridPosition(int reel, int row)
        {
            Reel = reel;
            Row = row;
        }
    }

    /// <summary>The symbols that show in the window after a spin.</summary>
    public sealed class SymbolGrid
    {
        private readonly int[,] symbols;

        /// <summary>Reads the window from the reel strips. A strip is a loop, so its end joins its start.</summary>
        public SymbolGrid(MachineDefinition machine, int[] stops)
        {
            symbols = new int[machine.Reels, machine.Rows];
            for (int reel = 0; reel < machine.Reels; reel++)
            {
                int[] strip = machine.ReelStrips[reel];
                for (int row = 0; row < machine.Rows; row++)
                {
                    symbols[reel, row] = strip[(stops[reel] + row) % strip.Length];
                }
            }
        }

        /// <summary>The symbol index at this cell.</summary>
        public int SymbolAt(int reel, int row)
        {
            return symbols[reel, row];
        }

        /// <summary>Every cell that shows this symbol.</summary>
        public List<GridPosition> PositionsOf(int symbol)
        {
            var positions = new List<GridPosition>();
            for (int reel = 0; reel < symbols.GetLength(0); reel++)
            {
                for (int row = 0; row < symbols.GetLength(1); row++)
                {
                    if (symbols[reel, row] == symbol)
                    {
                        positions.Add(new GridPosition(reel, row));
                    }
                }
            }

            return positions;
        }
    }
}
