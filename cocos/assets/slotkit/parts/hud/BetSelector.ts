import { _decorator, Button, Label } from 'cc';
import { SlotPart } from '../machine/SlotPart';
import { formatCredits } from './creditText';

const { ccclass, property } = _decorator;

/** Shows the total bet, with one button to raise it and one to lower it. */
@ccclass('BetSelector')
export class BetSelector extends SlotPart
{
    @property(Button)
    public raiseButton: Button = null!;

    @property(Button)
    public lowerButton: Button = null!;

    @property(Label)
    public betText: Label = null!;

    protected override connect(): void
    {
        const bet = this.machine.session.bet;
        this.raiseButton.node.on(Button.EventType.CLICK, bet.increase, bet);
        this.lowerButton.node.on(Button.EventType.CLICK, bet.decrease, bet);
        bet.changed.on(this.refresh, this);
        this.machine.busyChanged.on(this.refresh, this);
        this.refresh();
    }

    protected override disconnect(): void
    {
        const bet = this.machine.session.bet;
        this.raiseButton.node?.off(Button.EventType.CLICK, bet.increase, bet);
        this.lowerButton.node?.off(Button.EventType.CLICK, bet.decrease, bet);
        bet.changed.off(this);
        this.machine.busyChanged.off(this);
    }

    private refresh(): void
    {
        const bet = this.machine.session.bet;
        this.betText.string = formatCredits(bet.totalBet);
        this.raiseButton.interactable = !this.machine.isBusy && bet.canIncrease;
        this.lowerButton.interactable = !this.machine.isBusy && bet.canDecrease;
    }
}
