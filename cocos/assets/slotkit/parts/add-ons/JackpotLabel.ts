import { _decorator, CCInteger, Label } from 'cc';
import { formatCredits } from '../hud/creditText';
import { SlotPart } from '../machine/SlotPart';
import { JackpotAddOn } from './JackpotAddOn';

const { ccclass, property } = _decorator;

/** Shows the name and the value of one jackpot. */
@ccclass('JackpotLabel')
export class JackpotLabel extends SlotPart
{
    @property(JackpotAddOn)
    public jackpot: JackpotAddOn = null!;

    @property({ type: CCInteger, min: 0, tooltip: 'Which jackpot of the machine file; 0 is the first' })
    public tierIndex = 0;

    @property(Label)
    public nameText: Label = null!;

    @property(Label)
    public valueText: Label = null!;

    protected override connect(): void
    {
        const feature = this.jackpot.feature;
        if (!feature)
        {
            return;
        }
        this.nameText.string = feature.tiers[this.tierIndex].name;
        feature.changed.on(this.refresh, this);
        this.refresh();
    }

    protected override disconnect(): void
    {
        this.jackpot.feature?.changed.off(this);
    }

    private refresh(): void
    {
        this.valueText.string = formatCredits(this.jackpot.feature!.valueOfTier(this.tierIndex));
    }
}
