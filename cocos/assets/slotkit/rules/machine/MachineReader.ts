import { AddOnSettingsReader } from './AddOnSettingsReader';
import { type MachineData, type SymbolData } from './MachineData';
import { MachineDefinition } from './MachineDefinition';
import { SymbolDefinition, SymbolKind } from './SymbolDefinition';
import { SymbolLookup } from './SymbolLookup';

export const SUPPORTED_FORMAT_VERSION = 1;

export interface MachineReadResult
{
    /** The machine, or null when the file has problems. */
    machine: MachineDefinition | null;
    problems: string[];
}

/**
 * Turns the data of a machine file into a MachineDefinition.
 * It reports every mistake it finds in plain words, so a file can be fixed in one go.
 */
export function readMachine(data: MachineData | null): MachineReadResult
{
    return new MachineReader().read(data);
}

class MachineReader
{
    private readonly problems: string[] = [];
    private readonly machine = new MachineDefinition();
    private readonly symbols = new SymbolLookup(this.problems);

    public read(data: MachineData | null): MachineReadResult
    {
        if (this.canRead(data))
        {
            this.readSymbols(data);
            this.readReelStrips(data);
            this.readPaylines(data);
            this.readBets(data);
            this.readWinLevels(data);
            new AddOnSettingsReader(data, this.machine, this.symbols, this.problems).readEverything();
        }
        return { machine: this.problems.length === 0 ? this.machine : null, problems: this.problems };
    }

    private canRead(data: MachineData | null): data is MachineData
    {
        if (!data)
        {
            this.problems.push('The machine file is empty.');
            return false;
        }
        if (data.formatVersion !== SUPPORTED_FORMAT_VERSION)
        {
            this.problems.push(`formatVersion is ${data.formatVersion}, but this SlotKit reads version ${SUPPORTED_FORMAT_VERSION}.`);
            return false;
        }
        if (!(data.reels >= 1 && data.rows >= 1))
        {
            this.problems.push('The machine needs at least 1 reel and 1 row.');
            return false;
        }
        this.machine.name = data.name;
        this.machine.reels = data.reels;
        this.machine.rows = data.rows;
        return true;
    }

    private readSymbols(data: MachineData): void
    {
        const symbols = data.symbols ?? [];
        if (symbols.length === 0)
        {
            this.problems.push('The machine has no symbols.');
        }
        this.machine.symbols = symbols.map((symbol, symbolIndex) => this.readSymbol(symbol, symbolIndex));
    }

    private readSymbol(symbol: SymbolData, symbolIndex: number): SymbolDefinition
    {
        this.symbols.add(symbol.id, symbolIndex);

        const multiplierByMatches = new Map<number, number>();
        for (const pay of symbol.pays ?? [])
        {
            if (pay.matches >= 1 && pay.multiplier >= 1)
            {
                multiplierByMatches.set(pay.matches, pay.multiplier);
            }
            else
            {
                this.problems.push(`Symbol "${symbol.id}" has a pay without matches or multiplier.`);
            }
        }
        return new SymbolDefinition(symbol.id, this.readKind(symbol), multiplierByMatches);
    }

    private readKind(symbol: SymbolData): SymbolKind
    {
        switch (symbol.kind)
        {
            case 'regular':
                return SymbolKind.Regular;
            case 'wild':
                return SymbolKind.Wild;
            case 'scatter':
                return SymbolKind.Scatter;
            case 'special':
                return SymbolKind.Special;
            default:
                this.problems.push(`Symbol "${symbol.id}" has the kind "${symbol.kind}". Use regular, wild, scatter or special.`);
                return SymbolKind.Regular;
        }
    }

    private readReelStrips(data: MachineData): void
    {
        const strips = data.reelStrips ?? [];
        if (strips.length !== data.reels)
        {
            this.problems.push(`The machine has ${data.reels} reels, but reelStrips has ${strips.length}.`);
        }

        this.machine.reelStrips = strips.map((strip, reel) =>
        {
            const symbolIds = strip.symbols ?? [];
            if (symbolIds.length < data.rows)
            {
                this.problems.push(
                    `Reel ${reel + 1} has ${symbolIds.length} symbols, but needs at least ${data.rows}, one for each row.`,
                );
            }
            return symbolIds.map(symbolId => this.symbols.find(symbolId, `Reel ${reel + 1}`));
        });
    }

    private readPaylines(data: MachineData): void
    {
        const paylines = data.paylines ?? [];
        if (paylines.length === 0)
        {
            this.problems.push('The machine has no paylines.');
        }

        this.machine.paylines = paylines.map(payline => payline.rows ?? []);
        this.machine.paylines.forEach((rows, lineIndex) =>
        {
            if (rows.length !== data.reels)
            {
                this.problems.push(`Payline ${lineIndex + 1} has ${rows.length} rows, but needs ${data.reels}, one for each reel.`);
            }
            for (const row of rows.filter(lineRow => lineRow < 0 || lineRow >= data.rows))
            {
                this.problems.push(`Payline ${lineIndex + 1} uses row ${row}. Rows go from 0 (top) to ${data.rows - 1}.`);
            }
        });
    }

    private readBets(data: MachineData): void
    {
        this.machine.lineBets = data.lineBets ?? [];
        this.machine.startBalance = data.startBalance;
        if (this.machine.lineBets.length === 0)
        {
            this.problems.push('The machine has no lineBets.');
            return;
        }

        for (const lineBet of this.machine.lineBets.filter(bet => bet < 1))
        {
            this.problems.push(`The line bet ${lineBet} must be 1 or more.`);
        }

        this.machine.defaultLineBetIndex = this.machine.lineBets.indexOf(data.defaultLineBet);
        if (this.machine.defaultLineBetIndex < 0)
        {
            this.problems.push(`defaultLineBet is ${data.defaultLineBet}, which is not one of the lineBets.`);
        }
    }

    private readWinLevels(data: MachineData): void
    {
        const levels = data.winLevels;
        if (!levels || levels.big < 1 || levels.mega <= levels.big || levels.epic <= levels.mega)
        {
            this.problems.push('winLevels needs big, mega and epic, each larger than the one before.');
            return;
        }
        this.machine.bigWinMultiplier = levels.big;
        this.machine.megaWinMultiplier = levels.mega;
        this.machine.epicWinMultiplier = levels.epic;
    }
}
