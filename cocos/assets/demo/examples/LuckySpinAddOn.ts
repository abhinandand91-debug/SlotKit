import { _decorator } from 'cc';
import { SlotPart } from '../../slotkit/parts/machine/SlotPart';
import { LuckySpinFeature } from './LuckySpinFeature';

const { ccclass } = _decorator;

/** Put this on a node under a Slot Machine to switch the lucky spins on. */
@ccclass('LuckySpinAddOn')
export class LuckySpinAddOn extends SlotPart
{
    protected override connect(): void
    {
        this.machine.addFeature(new LuckySpinFeature());
    }

    protected override disconnect(): void {}
}
