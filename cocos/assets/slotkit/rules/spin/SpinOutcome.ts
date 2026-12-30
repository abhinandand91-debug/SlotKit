import { type GridPosition, type SymbolGrid } from './SymbolGrid';

/** A win on one payline. */
export interface LineWin
{
    readonly lineIndex: number;
    readonly symbol: number;
    readonly matches: number;
    readonly amount: number;
    readonly positions: GridPosition[];
}

/** A win from scatters anywhere in the window. */
export interface ScatterWin
{
    readonly amount: number;
    readonly positions: GridPosition[];
}

/** A win added by an add-on, such as a jackpot. */
export interface ExtraWin
{
    readonly name: string;
    readonly amount: number;
    readonly positions: GridPosition[];
    /** True when the player finds out the amount in a bonus game, so labels must not show it yet. */
    readonly isSurprise: boolean;
}

/** Everything that happened in one spin. It is complete before the reels start to turn. */
export class SpinOutcome
{
    public readonly lineWins: LineWin[] = [];
    public scatterWin: ScatterWin | null = null;

    /** Wins from add-ons. The multiplier does not change them. */
    public readonly extraWins: ExtraWin[] = [];

    /** Multiplies line and scatter wins, for example during free spins. */
    public multiplier = 1;

    public constructor(
        /** The strip position that each reel shows in its top row. */
        public readonly stops: readonly number[],
        public readonly grid: SymbolGrid,
        public readonly lineBet: number,
        public readonly totalBet: number,
    ) {}

    /** Everything this spin pays. */
    public get totalWin(): number
    {
        return this.sumWins(true);
    }

    /** What the player may know as soon as the reels stop: totalWin without surprises. */
    public get visibleWin(): number
    {
        return this.sumWins(false);
    }

    private sumWins(includeSurprises: boolean): number
    {
        let reelWins = this.scatterWin ? this.scatterWin.amount : 0;
        for (const lineWin of this.lineWins)
        {
            reelWins += lineWin.amount;
        }

        let total = reelWins * this.multiplier;
        for (const extraWin of this.extraWins)
        {
            if (includeSurprises || !extraWin.isSurprise)
            {
                total += extraWin.amount;
            }
        }
        return total;
    }
}
