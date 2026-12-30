using System;
using System.Collections.Generic;

namespace SlotKit
{
    /// <summary>
    /// Turns the data of a machine file into a MachineDefinition.
    /// It reports every mistake it finds in plain words, so a file can be fixed in one go.
    /// </summary>
    public sealed class MachineReader
    {
        public const int SupportedFormatVersion = 1;

        private readonly MachineData data;
        private readonly List<string> problems = new List<string>();
        private readonly MachineDefinition machine = new MachineDefinition();
        private readonly SymbolLookup symbols;

        private MachineReader(MachineData data)
        {
            this.data = data;
            symbols = new SymbolLookup(problems);
        }

        /// <summary>Returns true and a machine when the file is correct, or false and the list of problems.</summary>
        public static bool TryRead(MachineData data, out MachineDefinition machine, out List<string> problems)
        {
            var reader = new MachineReader(data);
            reader.ReadEverything();
            problems = reader.problems;
            machine = problems.Count == 0 ? reader.machine : null;
            return machine != null;
        }

        private void ReadEverything()
        {
            if (data == null)
            {
                problems.Add("The machine file is empty.");
                return;
            }

            if (data.formatVersion != SupportedFormatVersion)
            {
                problems.Add($"formatVersion is {data.formatVersion}, but this SlotKit reads version {SupportedFormatVersion}.");
                return;
            }

            if (data.reels < 1 || data.rows < 1)
            {
                problems.Add("The machine needs at least 1 reel and 1 row.");
                return;
            }

            machine.Name = data.name;
            machine.Reels = data.reels;
            machine.Rows = data.rows;

            ReadSymbols();
            ReadReelStrips();
            ReadPaylines();
            ReadBets();
            ReadWinLevels();
            new AddOnSettingsReader(data, machine, symbols, problems).ReadEverything();
        }

        private void ReadSymbols()
        {
            SymbolData[] symbolList = data.symbols ?? new SymbolData[0];
            if (symbolList.Length == 0)
            {
                problems.Add("The machine has no symbols.");
            }

            machine.Symbols = new SymbolDefinition[symbolList.Length];
            for (int symbolIndex = 0; symbolIndex < symbolList.Length; symbolIndex++)
            {
                machine.Symbols[symbolIndex] = ReadSymbol(symbolList[symbolIndex], symbolIndex);
            }
        }

        private SymbolDefinition ReadSymbol(SymbolData symbol, int symbolIndex)
        {
            symbols.Add(symbol.id, symbolIndex);
            var multiplierByMatches = new Dictionary<int, int>();
            foreach (SymbolPayData pay in symbol.pays ?? new SymbolPayData[0])
            {
                if (pay.matches < 1 || pay.multiplier < 1)
                {
                    problems.Add($"Symbol \"{symbol.id}\" has a pay without matches or multiplier.");
                    continue;
                }

                multiplierByMatches[pay.matches] = pay.multiplier;
            }

            return new SymbolDefinition(symbol.id, ReadKind(symbol), multiplierByMatches);
        }

        private SymbolKind ReadKind(SymbolData symbol)
        {
            switch (symbol.kind)
            {
                case "regular":
                    return SymbolKind.Regular;
                case "wild":
                    return SymbolKind.Wild;
                case "scatter":
                    return SymbolKind.Scatter;
                case "special":
                    return SymbolKind.Special;
                default:
                    problems.Add($"Symbol \"{symbol.id}\" has the kind \"{symbol.kind}\". Use regular, wild, scatter or special.");
                    return SymbolKind.Regular;
            }
        }

        private void ReadReelStrips()
        {
            ReelStripData[] strips = data.reelStrips ?? new ReelStripData[0];
            if (strips.Length != data.reels)
            {
                problems.Add($"The machine has {data.reels} reels, but reelStrips has {strips.Length}.");
            }

            machine.ReelStrips = new int[strips.Length][];
            for (int reel = 0; reel < strips.Length; reel++)
            {
                machine.ReelStrips[reel] = ReadReelStrip(strips[reel].symbols ?? new string[0], reel);
            }
        }

        private int[] ReadReelStrip(string[] symbolIds, int reel)
        {
            if (symbolIds.Length < data.rows)
            {
                problems.Add($"Reel {reel + 1} has {symbolIds.Length} symbols, but needs at least {data.rows}, one for each row.");
            }

            var strip = new int[symbolIds.Length];
            for (int position = 0; position < symbolIds.Length; position++)
            {
                strip[position] = symbols.Find(symbolIds[position], $"Reel {reel + 1}");
            }

            return strip;
        }

        private void ReadPaylines()
        {
            PaylineData[] paylines = data.paylines ?? new PaylineData[0];
            if (paylines.Length == 0)
            {
                problems.Add("The machine has no paylines.");
            }

            machine.Paylines = new int[paylines.Length][];
            for (int lineIndex = 0; lineIndex < paylines.Length; lineIndex++)
            {
                int[] rows = paylines[lineIndex].rows ?? new int[0];
                machine.Paylines[lineIndex] = rows;
                CheckPayline(rows, lineIndex);
            }
        }

        private void CheckPayline(int[] rows, int lineIndex)
        {
            if (rows.Length != data.reels)
            {
                problems.Add($"Payline {lineIndex + 1} has {rows.Length} rows, but needs {data.reels}, one for each reel.");
            }

            foreach (int row in rows)
            {
                if (row < 0 || row >= data.rows)
                {
                    problems.Add($"Payline {lineIndex + 1} uses row {row}. Rows go from 0 (top) to {data.rows - 1}.");
                }
            }
        }

        private void ReadBets()
        {
            machine.LineBets = data.lineBets ?? new int[0];
            machine.StartBalance = data.startBalance;
            if (machine.LineBets.Length == 0)
            {
                problems.Add("The machine has no lineBets.");
                return;
            }

            foreach (int lineBet in machine.LineBets)
            {
                if (lineBet < 1)
                {
                    problems.Add($"The line bet {lineBet} must be 1 or more.");
                }
            }

            machine.DefaultLineBetIndex = Array.IndexOf(machine.LineBets, data.defaultLineBet);
            if (machine.DefaultLineBetIndex < 0)
            {
                problems.Add($"defaultLineBet is {data.defaultLineBet}, which is not one of the lineBets.");
            }
        }

        private void ReadWinLevels()
        {
            WinLevelsData levels = data.winLevels;
            if (levels == null || levels.big < 1 || levels.mega <= levels.big || levels.epic <= levels.mega)
            {
                problems.Add("winLevels needs big, mega and epic, each larger than the one before.");
                return;
            }

            machine.BigWinMultiplier = levels.big;
            machine.MegaWinMultiplier = levels.mega;
            machine.EpicWinMultiplier = levels.epic;
        }
    }
}
