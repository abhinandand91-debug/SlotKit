import { _decorator, Label } from 'cc';
import { SlotPart } from '../machine/SlotPart';
import { formatCredits } from './creditText';

const { ccclass, property } = _decorator;

/** Shows the player's credits. */
@ccclass('BalanceLabel')
export class BalanceLabel extends SlotPart
{
    @property(Label)
    public balanceText: Label = null!;

    // It waits for winShown instead of listening to the wallet, because the wallet is paid
    // before the win is shown. Otherwise the label would give away what a bonus game is worth.
    protected override connect(): void
    {
        this.machine.spinStarted.on(this.refresh, this);
        this.machine.winShown.on(this.refresh, this);
        this.refresh();
    }

    protected override disconnect(): void
    {
        this.machine.spinStarted.off(this);
        this.machine.winShown.off(this);
    }

    private refresh(): void
    {
        this.balanceText.string = formatCredits(this.machine.session.wallet.balance);
    }
}
