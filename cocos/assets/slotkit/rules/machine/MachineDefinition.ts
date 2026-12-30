import { type FreeSpinsSettings } from '../add-ons/FreeSpinsFeature';
import { type JackpotSettings } from '../add-ons/JackpotFeature';
import { type PickBonusSettings } from '../add-ons/PickBonusFeature';
import { type SymbolDefinition, type SymbolKind } from './SymbolDefinition';

/** How big a win is compared to the bet. */
export enum WinLevel
{
    None,
    Normal,
    Big,
    Mega,
    Epic,
}

/**
 * A machine that has been checked and is ready to play. readMachine creates it from a machine file.
 * Symbols are used by their index in symbols, because comparing numbers is faster than comparing names.
 */
export class MachineDefinition
{
    public name = '';
    public reels = 0;
    public rows = 0;
    public symbols: SymbolDefinition[] = [];

    /** One strip of symbol indices per reel. A reel shows `rows` symbols in a row from its strip. */
    public reelStrips: number[][] = [];

    /** For each payline, the row it crosses on each reel. Row 0 is the top row. */
    public paylines: number[][] = [];

    public lineBets: number[] = [];
    public defaultLineBetIndex = 0;
    public startBalance = 0;

    // A win of this many total bets counts as big, mega or epic
    public bigWinMultiplier = 0;
    public megaWinMultiplier = 0;
    public epicWinMultiplier = 0;

    // Add-on settings; null when the machine file does not have them
    public freeSpins: FreeSpinsSettings | null = null;
    public jackpot: JackpotSettings | null = null;
    public pickBonus: PickBonusSettings | null = null;

    /** The index of the symbol with this id, or -1. */
    public indexOfSymbol(id: string): number
    {
        return this.symbols.findIndex(symbol => symbol.id === id);
    }

    /** The index of the first symbol of this kind, or -1. */
    public indexOfKind(kind: SymbolKind): number
    {
        return this.symbols.findIndex(symbol => symbol.kind === kind);
    }

    public winLevelOf(win: number, totalBet: number): WinLevel
    {
        if (win <= 0)
        {
            return WinLevel.None;
        }
        if (win >= totalBet * this.epicWinMultiplier)
        {
            return WinLevel.Epic;
        }
        if (win >= totalBet * this.megaWinMultiplier)
        {
            return WinLevel.Mega;
        }
        return win >= totalBet * this.bigWinMultiplier ? WinLevel.Big : WinLevel.Normal;
    }
}
