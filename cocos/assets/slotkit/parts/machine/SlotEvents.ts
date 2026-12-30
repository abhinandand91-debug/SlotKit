import { _decorator, EventHandler } from 'cc';
import { type SpinContext } from '../../rules/flow/SpinContext';
import { SlotPart } from './SlotPart';

const { ccclass, property } = _decorator;

/** Shows the machine's events in the Inspector, so you can react to them without changing SlotKit. */
@ccclass('SlotEvents')
export class SlotEvents extends SlotPart
{
    @property([EventHandler])
    public onSpinStarted: EventHandler[] = [];

    @property({ type: [EventHandler], tooltip: 'Gives the number of the reel; 0 is the left one' })
    public onReelStopped: EventHandler[] = [];

    @property({ type: [EventHandler], tooltip: 'Only called when the spin won something' })
    public onWon: EventHandler[] = [];

    @property([EventHandler])
    public onSpinFinished: EventHandler[] = [];

    protected override connect(): void
    {
        this.machine.spinStarted.on(() => EventHandler.emitEvents(this.onSpinStarted), this);
        this.machine.reelStopped.on(reelIndex => EventHandler.emitEvents(this.onReelStopped, reelIndex), this);
        this.machine.winPaid.on(this.emitWon, this);
        this.machine.winShown.on(() => EventHandler.emitEvents(this.onSpinFinished), this);
    }

    protected override disconnect(): void
    {
        this.machine.spinStarted.off(this);
        this.machine.reelStopped.off(this);
        this.machine.winPaid.off(this);
        this.machine.winShown.off(this);
    }

    private emitWon(context: SpinContext): void
    {
        if (context.outcome.visibleWin > 0)
        {
            EventHandler.emitEvents(this.onWon);
        }
    }
}
