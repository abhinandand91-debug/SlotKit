import { type MachineDefinition } from '../machine/MachineDefinition';
import { SymbolKind } from '../machine/SymbolDefinition';
import { type LineWin, type SpinOutcome } from './SpinOutcome';
import { type SymbolGrid } from './SymbolGrid';

/** One way of winning. Write a new class with this interface to add another one. */
export interface IWinRule
{
    /** Looks at the outcome's grid and adds the wins it finds to the outcome. */
    findWins(machine: MachineDefinition, outcome: SpinOutcome): void;
}

/** Matching symbols on a payline, starting at the left reel. Wilds replace regular symbols. */
export class PaylineRule implements IWinRule
{
    public findWins(machine: MachineDefinition, outcome: SpinOutcome): void
    {
        for (let lineIndex = 0; lineIndex < machine.paylines.length; lineIndex++)
        {
            const win = this.findBestWin(machine, outcome, lineIndex);
            if (win)
            {
                outcome.lineWins.push(win);
            }
        }
    }

    // A line that starts with wilds can win in two ways: with the wilds alone, or with the
    // first regular symbol and the wilds before it. The player gets the better one.
    private findBestWin(machine: MachineDefinition, outcome: SpinOutcome, lineIndex: number): LineWin | null
    {
        const rows = machine.paylines[lineIndex];
        const firstSymbol = outcome.grid.symbolAt(0, rows[0]);
        const mainSymbol = this.firstSymbolThatIsNotWild(machine, outcome.grid, rows);

        let wildWin: LineWin | null = null;
        if (machine.symbols[firstSymbol].kind === SymbolKind.Wild)
        {
            wildWin = this.findWinOf(firstSymbol, machine, outcome, lineIndex);
        }

        let mainWin: LineWin | null = null;
        if (mainSymbol >= 0 && machine.symbols[mainSymbol].kind === SymbolKind.Regular)
        {
            mainWin = this.findWinOf(mainSymbol, machine, outcome, lineIndex);
        }

        if (!wildWin)
        {
            return mainWin;
        }
        return mainWin && mainWin.amount > wildWin.amount ? mainWin : wildWin;
    }

    private firstSymbolThatIsNotWild(machine: MachineDefinition, grid: SymbolGrid, rows: number[]): number
    {
        for (let reel = 0; reel < rows.length; reel++)
        {
            const symbol = grid.symbolAt(reel, rows[reel]);
            if (machine.symbols[symbol].kind !== SymbolKind.Wild)
            {
                return symbol;
            }
        }
        return -1;
    }

    /** The win of one symbol on this line, or null when it does not pay. */
    private findWinOf(symbol: number, machine: MachineDefinition, outcome: SpinOutcome, lineIndex: number): LineWin | null
    {
        const rows = machine.paylines[lineIndex];
        const matches = this.countMatches(symbol, machine, outcome.grid, rows);
        const multiplier = machine.symbols[symbol].multiplierFor(matches);
        if (multiplier === 0)
        {
            return null;
        }

        const positions = rows.slice(0, matches).map((row, reel) => ({ reel, row }));
        return { lineIndex, symbol, matches, amount: multiplier * outcome.lineBet, positions };
    }

    private countMatches(symbol: number, machine: MachineDefinition, grid: SymbolGrid, rows: number[]): number
    {
        const wildsHelp = machine.symbols[symbol].kind === SymbolKind.Regular;
        let matches = 0;
        while (matches < rows.length)
        {
            const shown = grid.symbolAt(matches, rows[matches]);
            const isWild = machine.symbols[shown].kind === SymbolKind.Wild;
            if (shown !== symbol && !(wildsHelp && isWild))
            {
                break;
            }
            matches++;
        }
        return matches;
    }
}

/** Enough scatters anywhere in the window pay a multiple of the total bet. */
export class ScatterRule implements IWinRule
{
    public findWins(machine: MachineDefinition, outcome: SpinOutcome): void
    {
        const scatter = machine.indexOfKind(SymbolKind.Scatter);
        if (scatter < 0)
        {
            return;
        }

        const positions = outcome.grid.positionsOf(scatter);
        const multiplier = machine.symbols[scatter].multiplierFor(positions.length);
        if (multiplier > 0)
        {
            outcome.scatterWin = { amount: multiplier * outcome.totalBet, positions };
        }
    }
}
