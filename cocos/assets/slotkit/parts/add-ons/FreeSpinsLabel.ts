import { _decorator, Label } from 'cc';
import { formatCredits } from '../hud/creditText';
import { SlotPart } from '../machine/SlotPart';
import { FreeSpinsAddOn } from './FreeSpinsAddOn';

const { ccclass, property } = _decorator;

/** Shows how many free spins are left, and what they won in the end. */
@ccclass('FreeSpinsLabel')
export class FreeSpinsLabel extends SlotPart
{
    @property(FreeSpinsAddOn)
    public freeSpins: FreeSpinsAddOn = null!;

    @property(Label)
    public label: Label = null!;

    protected override connect(): void
    {
        this.freeSpins.feature?.changed.on(this.refresh, this);
        this.refresh();
    }

    protected override disconnect(): void
    {
        this.freeSpins.feature?.changed.off(this);
    }

    private refresh(): void
    {
        this.label.string = this.describe();
    }

    private describe(): string
    {
        const feature = this.freeSpins.feature;
        if (!feature)
        {
            return '';
        }
        if (feature.remaining > 0)
        {
            return `FREE SPINS LEFT: ${feature.remaining}   ALL WINS x${feature.winMultiplier}`;
        }
        return feature.roundWin > 0 ? `FREE SPINS WON ${formatCredits(feature.roundWin)}` : '';
    }
}
