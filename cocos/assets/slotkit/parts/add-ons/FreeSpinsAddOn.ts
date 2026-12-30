import { _decorator, warn } from 'cc';
import { FreeSpinsFeature } from '../../rules/add-ons/FreeSpinsFeature';
import { SlotPart } from '../machine/SlotPart';

const { ccclass, executionOrder } = _decorator;

/** Switches on free spins. The settings are under "freeSpins" in the machine file. */
@ccclass('FreeSpinsAddOn')
@executionOrder(-50) // Add-ons start before the parts that show their values
export class FreeSpinsAddOn extends SlotPart
{
    /** The rules and values, or null when the machine file has no settings for them. */
    public feature: FreeSpinsFeature | null = null;

    protected override connect(): void
    {
        if (!this.machine.definition.freeSpins)
        {
            warn(`SlotKit: "${this.node.name}" does nothing, because the machine file has no freeSpins settings.`);
            return;
        }
        this.feature = new FreeSpinsFeature(this.machine.definition);
        this.machine.addFeature(this.feature);
    }

    protected override disconnect(): void {}
}
