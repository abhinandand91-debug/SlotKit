import { type MachineDefinition } from '../machine/MachineDefinition';

/** One cell of the window: reel 0 is the left reel and row 0 is the top row. */
export interface GridPosition
{
    readonly reel: number;
    readonly row: number;
}

/** The symbols that show in the window after a spin. */
export class SymbolGrid
{
    /** symbols[reel][row] */
    private readonly symbols: number[][];

    /** Reads the window from the reel strips. A strip is a loop, so its end joins its start. */
    public constructor(machine: MachineDefinition, stops: readonly number[])
    {
        this.symbols = machine.reelStrips.map((strip, reel) =>
        {
            const shown: number[] = [];
            for (let row = 0; row < machine.rows; row++)
            {
                shown.push(strip[(stops[reel] + row) % strip.length]);
            }
            return shown;
        });
    }

    /** The symbol index at this cell. */
    public symbolAt(reel: number, row: number): number
    {
        return this.symbols[reel][row];
    }

    /** Every cell that shows this symbol. */
    public positionsOf(symbol: number): GridPosition[]
    {
        const positions: GridPosition[] = [];
        this.symbols.forEach((shown, reel) =>
        {
            shown.forEach((shownSymbol, row) =>
            {
                if (shownSymbol === symbol)
                {
                    positions.push({ reel, row });
                }
            });
        });
        return positions;
    }
}
