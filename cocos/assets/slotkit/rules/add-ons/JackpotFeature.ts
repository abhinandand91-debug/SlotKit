import { SlotFeature } from '../flow/SlotFeature';
import { type SpinContext } from '../flow/SpinContext';
import { type MachineDefinition } from '../machine/MachineDefinition';
import { Signal } from '../Signal';

const HUNDREDTHS_PER_CREDIT = 100;

/** One jackpot, for example Mini or Grand. */
export interface JackpotTier
{
    readonly name: string;
    /** How many jackpot symbols win it, anywhere in the window. */
    readonly symbolCount: number;
    /** Its value at the start, and again after somebody wins it. */
    readonly startValue: number;
    /** The part of every bet that makes it grow, in percent. */
    readonly contributionPercent: number;
}

export interface JackpotSettings
{
    readonly symbol: number;
    readonly tiers: JackpotTier[];
}

/** Jackpots that grow with every bet until enough jackpot symbols land. */
export class JackpotFeature extends SlotFeature
{
    /** One or more jackpots have a new value. */
    public readonly changed = new Signal();

    private readonly settings: JackpotSettings;

    /** Small bets add less than one credit, so the values are kept in hundredths of a credit. */
    private readonly hundredths: number[];

    public constructor(machine: MachineDefinition)
    {
        super();
        if (!machine.jackpot)
        {
            throw new Error('The machine file has no jackpot settings.');
        }
        this.settings = machine.jackpot;
        this.hundredths = machine.jackpot.tiers.map(tier => tier.startValue * HUNDREDTHS_PER_CREDIT);
    }

    public override get order(): number
    {
        return 20;
    }

    public get tiers(): readonly JackpotTier[]
    {
        return this.settings.tiers;
    }

    /** The jackpot's value in whole credits. */
    public valueOfTier(tierIndex: number): number
    {
        return Math.floor(this.hundredths[tierIndex] / HUNDREDTHS_PER_CREDIT);
    }

    public override onSpinAccepted(context: SpinContext): void
    {
        if (context.isFreeSpin)
        {
            return;
        }
        this.settings.tiers.forEach((tier, tierIndex) =>
        {
            // One percent of a credit is exactly one hundredth, so no conversion is needed
            const share = context.totalBet * tier.contributionPercent;
            this.hundredths[tierIndex] += Math.floor(share + 0.5);
        });
        this.changed.emit();
    }

    public override onOutcomeDecided(context: SpinContext): void
    {
        const positions = context.outcome.grid.positionsOf(this.settings.symbol);
        const tierIndex = this.findWonTier(positions.length);
        if (tierIndex < 0)
        {
            return;
        }

        const tier = this.settings.tiers[tierIndex];
        context.outcome.extraWins.push({ name: tier.name, amount: this.valueOfTier(tierIndex), positions, isSurprise: false });
        this.hundredths[tierIndex] = tier.startValue * HUNDREDTHS_PER_CREDIT;
    }

    // The label may only drop back once the player has seen the win
    public override onWinPaid(_context: SpinContext): void
    {
        this.changed.emit();
    }

    /** The tier that needs the most symbols of those that are reached, or -1. */
    private findWonTier(symbolCount: number): number
    {
        let best = -1;
        this.settings.tiers.forEach((tier, tierIndex) =>
        {
            const isBetter = best < 0 || tier.symbolCount > this.settings.tiers[best].symbolCount;
            if (symbolCount >= tier.symbolCount && isBetter)
            {
                best = tierIndex;
            }
        });
        return best;
    }
}
