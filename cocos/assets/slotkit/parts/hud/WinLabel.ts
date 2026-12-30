import { _decorator, Label } from 'cc';
import { SlotPart } from '../machine/SlotPart';
import { formatCredits } from './creditText';

const { ccclass, property } = _decorator;

/** Shows what the last spin won. */
@ccclass('WinLabel')
export class WinLabel extends SlotPart
{
    @property(Label)
    public winText: Label = null!;

    protected override connect(): void
    {
        this.machine.spinStarted.on(() => this.showWin(0), this);
        // A bonus game may still follow, so only show what the player can see on the reels
        this.machine.winPaid.on(context => this.showWin(context.outcome.visibleWin), this);
        this.machine.winShown.on(context => this.showWin(context.outcome.totalWin), this);
        this.showWin(0);
    }

    protected override disconnect(): void
    {
        this.machine.spinStarted.off(this);
        this.machine.winPaid.off(this);
        this.machine.winShown.off(this);
    }

    private showWin(win: number): void
    {
        this.winText.string = formatCredits(win);
    }
}
