import { _decorator, warn } from 'cc';
import { JackpotFeature } from '../../rules/add-ons/JackpotFeature';
import { SlotPart } from '../machine/SlotPart';

const { ccclass, executionOrder } = _decorator;

/** Switches on jackpots. The settings are under "jackpot" in the machine file. */
@ccclass('JackpotAddOn')
@executionOrder(-50) // Add-ons start before the parts that show their values
export class JackpotAddOn extends SlotPart
{
    /** The rules and values, or null when the machine file has no settings for them. */
    public feature: JackpotFeature | null = null;

    protected override connect(): void
    {
        if (!this.machine.definition.jackpot)
        {
            warn(`SlotKit: "${this.node.name}" does nothing, because the machine file has no jackpot settings.`);
            return;
        }
        this.feature = new JackpotFeature(this.machine.definition);
        this.machine.addFeature(this.feature);
    }

    protected override disconnect(): void {}
}
