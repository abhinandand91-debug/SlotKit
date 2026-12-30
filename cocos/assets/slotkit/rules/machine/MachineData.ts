// These interfaces have exactly the shape of a machine file (JSON).
// Game code should use MachineDefinition instead: it is checked and easier to work with.

/** Everything written in a machine file. */
export interface MachineData
{
    formatVersion: number;
    name: string;
    reels: number;
    rows: number;
    symbols?: SymbolData[];
    reelStrips?: ReelStripData[];
    paylines?: PaylineData[];
    lineBets?: number[];
    defaultLineBet: number;
    startBalance: number;
    winLevels?: WinLevelsData;

    // Settings of the add-ons. Leave one out of the file when the machine does not use it.
    freeSpins?: FreeSpinsData;
    jackpot?: JackpotData;
    pickBonus?: PickBonusData;
}

export interface SymbolData
{
    id: string;
    /** "regular", "wild", "scatter" or "special". */
    kind: string;
    pays?: SymbolPayData[];
}

export interface SymbolPayData
{
    matches: number;
    multiplier: number;
}

export interface ReelStripData
{
    /** Symbol ids from top to bottom. */
    symbols?: string[];
}

export interface PaylineData
{
    /** The row the line crosses on each reel; 0 is the top row. */
    rows?: number[];
}

export interface WinLevelsData
{
    big: number;
    mega: number;
    epic: number;
}

export interface FreeSpinsData
{
    awards?: { scatters: number; spins: number }[];
    winMultiplier: number;
}

export interface JackpotData
{
    symbol: string;
    tiers?: { name: string; symbolCount: number; startValue: number; contributionPercent: number }[];
}

export interface PickBonusData
{
    triggerSymbol: string;
    triggerReels?: number[];
    boxes: number;
    picks: number;
    prizes?: { totalBets: number; weight: number }[];
}
