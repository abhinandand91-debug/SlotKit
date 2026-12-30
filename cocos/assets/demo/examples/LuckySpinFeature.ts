import { SlotFeature } from '../../slotkit/rules/flow/SlotFeature';
import { type SpinContext } from '../../slotkit/rules/flow/SpinContext';

const SPINS_BETWEEN_LUCKY_SPINS = 10;

/** The rules of an example add-on: every tenth paid spin pays double. */
export class LuckySpinFeature extends SlotFeature
{
    private paidSpins = 0;

    public override onSpinAccepted(context: SpinContext): void
    {
        if (!context.isFreeSpin)
        {
            this.paidSpins++;
        }
    }

    public override onOutcomeDecided(context: SpinContext): void
    {
        if (!context.isFreeSpin && this.paidSpins % SPINS_BETWEEN_LUCKY_SPINS === 0)
        {
            context.outcome.multiplier *= 2;
        }
    }
}
