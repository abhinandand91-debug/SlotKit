import { _decorator, Label } from 'cc';
import { type SpinContext } from '../../rules/flow/SpinContext';
import { WinLevel } from '../../rules/machine/MachineDefinition';
import { SlotPart } from '../machine/SlotPart';

const { ccclass, property } = _decorator;

/** One line of text that tells the player what is going on. */
@ccclass('MessageLabel')
export class MessageLabel extends SlotPart
{
    @property(Label)
    public messageText: Label = null!;

    @property
    public beforeFirstSpin = 'PRESS SPIN TO PLAY';

    @property
    public whileSpinning = 'GOOD LUCK!';

    @property
    public withoutWin = '';

    @property
    public normalWin = 'YOU WIN!';

    @property
    public bigWin = 'BIG WIN!';

    @property
    public megaWin = 'MEGA WIN!';

    @property
    public epicWin = 'EPIC WIN!';

    protected override connect(): void
    {
        this.machine.spinStarted.on(() => this.showMessage(this.whileSpinning), this);
        this.machine.spinRefused.on(this.showMessage, this);
        this.machine.winPaid.on(this.onWinPaid, this);
        this.showMessage(this.beforeFirstSpin);
    }

    protected override disconnect(): void
    {
        this.machine.spinStarted.off(this);
        this.machine.spinRefused.off(this);
        this.machine.winPaid.off(this);
    }

    private onWinPaid(context: SpinContext): void
    {
        const { visibleWin, totalBet } = context.outcome;
        this.showMessage(this.messageFor(this.machine.definition.winLevelOf(visibleWin, totalBet)));
    }

    private messageFor(level: WinLevel): string
    {
        switch (level)
        {
            case WinLevel.Epic:
                return this.epicWin;
            case WinLevel.Mega:
                return this.megaWin;
            case WinLevel.Big:
                return this.bigWin;
            case WinLevel.Normal:
                return this.normalWin;
            default:
                return this.withoutWin;
        }
    }

    private showMessage(message: string): void
    {
        this.messageText.string = message;
    }
}
