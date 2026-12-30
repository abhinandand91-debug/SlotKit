import { _decorator, warn } from 'cc';
import { PickBonusFeature } from '../../rules/add-ons/PickBonusFeature';
import { SlotPart } from '../machine/SlotPart';

const { ccclass, executionOrder } = _decorator;

/** Switches on the bonus game where the player opens boxes. The settings are under "pickBonus" in the machine file. */
@ccclass('PickBonusAddOn')
@executionOrder(-50) // Add-ons start before the parts that show their values
export class PickBonusAddOn extends SlotPart
{
    /** The rules and values, or null when the machine file has no settings for them. */
    public feature: PickBonusFeature | null = null;

    protected override connect(): void
    {
        if (!this.machine.definition.pickBonus)
        {
            warn(`SlotKit: "${this.node.name}" does nothing, because the machine file has no pickBonus settings.`);
            return;
        }
        this.feature = new PickBonusFeature(this.machine.definition, this.machine.random);
        this.machine.addFeature(this.feature);
    }

    protected override disconnect(): void {}
}
