import { SlotFeature } from '../flow/SlotFeature';
import { type SpinContext } from '../flow/SpinContext';
import { type MachineDefinition } from '../machine/MachineDefinition';
import { type IRandom } from '../spin/Random';
import { type GridPosition } from '../spin/SymbolGrid';

export const PICK_BONUS_WIN_NAME = 'Bonus';

/** A prize that can be in a box. A higher weight makes it more common. */
export interface PickPrize
{
    readonly totalBets: number;
    readonly weight: number;
}

export interface PickBonusSettings
{
    readonly triggerSymbol: number;
    /** Every one of these reels must show the trigger symbol. */
    readonly triggerReels: number[];
    readonly boxes: number;
    readonly picks: number;
    readonly prizes: PickPrize[];
}

/**
 * One round of the bonus game. The prizes are decided before it starts: the first box the player
 * opens holds the first prize, whichever box that is. So the choice is fun, but it cannot change the odds.
 */
export class PickBonusRound
{
    public constructor(
        private readonly prizes: number[],
        /** How many boxes the player may open. */
        public readonly picks: number,
    ) {}

    public get boxes(): number
    {
        return this.prizes.length;
    }

    /** The credits in the box that is opened first (0), second (1) and so on. */
    public prizeOfPick(pickIndex: number): number
    {
        return this.prizes[pickIndex];
    }

    /** What the whole round pays. */
    public get totalPrize(): number
    {
        return this.prizes.slice(0, this.picks).reduce((total, prize) => total + prize, 0);
    }
}

/** The trigger symbol on every trigger reel opens a game where the player picks boxes. */
export class PickBonusFeature extends SlotFeature
{
    private readonly settings: PickBonusSettings;
    private openRound: PickBonusRound | null = null;

    public constructor(
        machine: MachineDefinition,
        private readonly random: IRandom,
    )
    {
        super();
        if (!machine.pickBonus)
        {
            throw new Error('The machine file has no pickBonus settings.');
        }
        this.settings = machine.pickBonus;
    }

    /** The round that this spin opened, or null. */
    public get round(): PickBonusRound | null
    {
        return this.openRound;
    }

    public override get order(): number
    {
        return 10;
    }

    public override onOutcomeDecided(context: SpinContext): void
    {
        this.openRound = null;
        const positions = context.outcome.grid.positionsOf(this.settings.triggerSymbol);
        if (!this.coversEveryTriggerReel(positions))
        {
            return;
        }

        this.openRound = this.drawRound(context.outcome.totalBet);
        const amount = this.openRound.totalPrize;
        context.outcome.extraWins.push({ name: PICK_BONUS_WIN_NAME, amount, positions, isSurprise: true });
    }

    private coversEveryTriggerReel(positions: GridPosition[]): boolean
    {
        return this.settings.triggerReels.every(reel => positions.some(position => position.reel === reel));
    }

    private drawRound(totalBet: number): PickBonusRound
    {
        const prizes: number[] = [];
        for (let boxIndex = 0; boxIndex < this.settings.boxes; boxIndex++)
        {
            prizes.push(this.drawPrize().totalBets * totalBet);
        }
        return new PickBonusRound(prizes, this.settings.picks);
    }

    // Think of a line where each prize takes as much space as its weight. A random point picks the prize.
    private drawPrize(): PickPrize
    {
        const prizes = this.settings.prizes;
        const totalWeight = prizes.reduce((total, prize) => total + prize.weight, 0);
        let point = this.random.next(totalWeight);
        for (const prize of prizes)
        {
            if (point < prize.weight)
            {
                return prize;
            }
            point -= prize.weight;
        }
        return prizes[prizes.length - 1];
    }
}
