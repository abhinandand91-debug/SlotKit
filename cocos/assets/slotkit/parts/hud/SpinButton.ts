import { _decorator, Button } from 'cc';
import { SlotPart } from '../machine/SlotPart';

const { ccclass, property } = _decorator;

/** Asks the machine to spin. The button is off while the machine is busy. */
@ccclass('SpinButton')
export class SpinButton extends SlotPart
{
    @property(Button)
    public button: Button = null!;

    protected override connect(): void
    {
        this.button.node.on(Button.EventType.CLICK, this.machine.requestSpin, this.machine);
        this.machine.busyChanged.on(this.refresh, this);
        this.refresh();
    }

    protected override disconnect(): void
    {
        this.button.node?.off(Button.EventType.CLICK, this.machine.requestSpin, this.machine);
        this.machine.busyChanged.off(this);
    }

    private refresh(): void
    {
        this.button.interactable = !this.machine.isBusy;
    }
}
