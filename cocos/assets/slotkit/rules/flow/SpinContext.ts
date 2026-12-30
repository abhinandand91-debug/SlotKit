import { type MachineDefinition } from '../machine/MachineDefinition';
import { type SpinOutcome } from '../spin/SpinOutcome';

/** One spin on its way through the game. Features read it and may change it. */
export class SpinContext
{
    /** A free spin takes no credits. */
    public isFreeSpin = false;

    /** Why the spin may not start, in words for the player. Null when it may. */
    public rejectionReason: string | null = null;

    /** Set to true to start the next spin without the player pressing the button. */
    public spinAgain = false;

    private decidedOutcome: SpinOutcome | null = null;

    public constructor(
        public readonly machine: MachineDefinition,
        public lineBet: number,
    ) {}

    public get totalBet(): number
    {
        return this.lineBet * this.machine.paylines.length;
    }

    /** The result. It does not exist until the spin has been accepted. */
    public get outcome(): SpinOutcome
    {
        if (!this.decidedOutcome)
        {
            throw new Error('This spin has no outcome yet, because it has not been accepted.');
        }
        return this.decidedOutcome;
    }

    public set outcome(outcome: SpinOutcome)
    {
        this.decidedOutcome = outcome;
    }
}
