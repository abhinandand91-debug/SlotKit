import { type GameSession } from '../session/GameSession';
import { type SpinEngine } from '../spin/SpinEngine';
import { FeatureList } from './SlotFeature';
import { SpinContext } from './SpinContext';

const NOT_ENOUGH_CREDITS = 'Not enough credits';

export enum SpinState
{
    /** Waiting for the player. */
    Idle = 'Idle',
    /** The result is decided and the reels are turning. */
    Spinning = 'Spinning',
    /** The win is paid and is being shown. */
    ShowingWin = 'ShowingWin',
}

/**
 * Takes one spin from the bet to the payout: Idle, Spinning, ShowingWin and back to Idle.
 * The screen calls the three methods; this class makes sure they only work in the right order.
 */
export class SpinFlow
{
    public readonly features = new FeatureList();
    private currentState = SpinState.Idle;
    private currentSpin: SpinContext | null = null;

    public constructor(
        private readonly session: GameSession,
        private readonly engine: SpinEngine,
    ) {}

    public get state(): SpinState
    {
        return this.currentState;
    }

    /** The spin that is running, or null. */
    public get current(): SpinContext | null
    {
        return this.currentSpin;
    }

    /**
     * Step 1: takes the bet and decides the result. Returns null when the flow is busy.
     * When the spin is refused, the returned context has a rejectionReason and nothing has changed.
     */
    public requestSpin(): SpinContext | null
    {
        if (this.currentState !== SpinState.Idle)
        {
            return null;
        }

        const context = new SpinContext(this.session.machine, this.session.bet.lineBet);
        this.features.spinRequested(context);
        if (!context.rejectionReason && !context.isFreeSpin && !this.session.wallet.tryTake(context.totalBet))
        {
            context.rejectionReason = NOT_ENOUGH_CREDITS;
        }
        if (context.rejectionReason)
        {
            return context;
        }

        this.features.spinAccepted(context);
        context.outcome = this.engine.spin(context.lineBet);
        this.features.outcomeDecided(context);

        this.currentSpin = context;
        this.currentState = SpinState.Spinning;
        return context;
    }

    /** Step 2: call this when all reels have stopped. It pays the win. */
    public payWin(): void
    {
        const context = this.checkState(SpinState.Spinning);
        this.session.wallet.add(context.outcome.totalWin);
        this.features.winPaid(context);
        this.currentState = SpinState.ShowingWin;
    }

    /** Step 3: call this when the win has been shown. The next spin may start. */
    public finish(): void
    {
        this.checkState(SpinState.ShowingWin);
        this.currentSpin = null;
        this.currentState = SpinState.Idle;
    }

    private checkState(expected: SpinState): SpinContext
    {
        if (this.currentState !== expected || !this.currentSpin)
        {
            throw new Error(`The spin is ${this.currentState}, but this step needs it to be ${expected}.`);
        }
        return this.currentSpin;
    }
}
