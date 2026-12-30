import { SlotFeature } from '../flow/SlotFeature';
import { type SpinContext } from '../flow/SpinContext';
import { type MachineDefinition } from '../machine/MachineDefinition';
import { SymbolKind } from '../machine/SymbolDefinition';
import { Signal } from '../Signal';

export interface FreeSpinsSettings
{
    /** This many scatters give this many free spins. */
    readonly awards: { readonly scatters: number; readonly spins: number }[];
    /** Line and scatter wins are multiplied by this during free spins. */
    readonly winMultiplier: number;
}

/** Scatters start a round of free spins. More scatters during the round add more spins. */
export class FreeSpinsFeature extends SlotFeature
{
    /** One of the numbers below changed. */
    public readonly changed = new Signal();

    private readonly settings: FreeSpinsSettings;
    private readonly scatterSymbol: number;
    private spinsLeft = 0;
    private wonInRound = 0;

    /** Free spins are played with the bet that won them. */
    private roundLineBet = 0;

    public constructor(machine: MachineDefinition)
    {
        super();
        if (!machine.freeSpins)
        {
            throw new Error('The machine file has no freeSpins settings.');
        }
        this.settings = machine.freeSpins;
        this.scatterSymbol = machine.indexOfKind(SymbolKind.Scatter);
    }

    /** Free spins that have not been played yet. */
    public get remaining(): number
    {
        return this.spinsLeft;
    }

    /** What the round has won so far. It keeps its value until the next paid spin. */
    public get roundWin(): number
    {
        return this.wonInRound;
    }

    public get winMultiplier(): number
    {
        return this.settings.winMultiplier;
    }

    public override onSpinRequested(context: SpinContext): void
    {
        if (this.spinsLeft > 0)
        {
            context.isFreeSpin = true;
            context.lineBet = this.roundLineBet;
        }
    }

    public override onSpinAccepted(context: SpinContext): void
    {
        if (context.isFreeSpin)
        {
            this.spinsLeft--;
        }
        else
        {
            this.wonInRound = 0;
        }
        this.changed.emit();
    }

    public override onOutcomeDecided(context: SpinContext): void
    {
        if (context.isFreeSpin)
        {
            context.outcome.multiplier = this.settings.winMultiplier;
        }
    }

    public override onWinPaid(context: SpinContext): void
    {
        if (context.isFreeSpin)
        {
            this.wonInRound += context.outcome.totalWin;
        }

        const wonSpins = this.spinsFor(context.outcome.grid.positionsOf(this.scatterSymbol).length);
        if (wonSpins > 0)
        {
            this.roundLineBet = context.lineBet;
            this.spinsLeft += wonSpins;
        }
        if (this.spinsLeft > 0)
        {
            context.spinAgain = true;
        }
        this.changed.emit();
    }

    /** The spins for this many scatters: the best award that is reached, or 0. */
    private spinsFor(scatters: number): number
    {
        const reached = this.settings.awards.filter(award => scatters >= award.scatters);
        return reached.reduce((best, award) => Math.max(best, award.spins), 0);
    }
}
