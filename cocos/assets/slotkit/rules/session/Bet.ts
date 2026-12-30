import { type MachineDefinition } from '../machine/MachineDefinition';
import { Signal } from '../Signal';

/** The bet the player chose. The line bet is played on every payline. */
export class Bet
{
    public readonly changed = new Signal();
    private lineBetIndex: number;

    public constructor(private readonly machine: MachineDefinition)
    {
        this.lineBetIndex = machine.defaultLineBetIndex;
    }

    public get lineBet(): number
    {
        return this.machine.lineBets[this.lineBetIndex];
    }

    public get totalBet(): number
    {
        return this.lineBet * this.machine.paylines.length;
    }

    public get canIncrease(): boolean
    {
        return this.lineBetIndex < this.machine.lineBets.length - 1;
    }

    public get canDecrease(): boolean
    {
        return this.lineBetIndex > 0;
    }

    public increase(): void
    {
        if (this.canIncrease)
        {
            this.select(this.lineBetIndex + 1);
        }
    }

    public decrease(): void
    {
        if (this.canDecrease)
        {
            this.select(this.lineBetIndex - 1);
        }
    }

    /** Chooses a bet by its place in the machine's lineBets. */
    public select(newIndex: number): void
    {
        this.lineBetIndex = Math.max(0, Math.min(newIndex, this.machine.lineBets.length - 1));
        this.changed.emit();
    }
}
