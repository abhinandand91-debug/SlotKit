import { type SpinContext } from './SpinContext';

/**
 * The base class of every add-on's rules. Override only the moments you need.
 * They are called in this order: onSpinRequested, onSpinAccepted, onOutcomeDecided, onWinPaid.
 */
export abstract class SlotFeature
{
    /** Features with a lower number go first. */
    public get order(): number
    {
        return 0;
    }

    /** The player wants to spin. The spin can still be refused, so do not change your own state here. */
    public onSpinRequested(_context: SpinContext): void {}

    /** The bet has been taken and the spin will happen. */
    public onSpinAccepted(_context: SpinContext): void {}

    /** The result is known but the player has not seen it. Add wins or multipliers here. */
    public onOutcomeDecided(_context: SpinContext): void {}

    /** The reels have stopped and the win has been paid. Ask for another spin here if you need one. */
    public onWinPaid(_context: SpinContext): void {}
}

/** The features of a machine, always sorted by their order. */
export class FeatureList
{
    private readonly features: SlotFeature[] = [];

    public add(feature: SlotFeature): void
    {
        let insertAt = 0;
        while (insertAt < this.features.length && this.features[insertAt].order <= feature.order)
        {
            insertAt++;
        }
        this.features.splice(insertAt, 0, feature);
    }

    public spinRequested(context: SpinContext): void
    {
        this.features.forEach(feature => feature.onSpinRequested(context));
    }

    public spinAccepted(context: SpinContext): void
    {
        this.features.forEach(feature => feature.onSpinAccepted(context));
    }

    public outcomeDecided(context: SpinContext): void
    {
        this.features.forEach(feature => feature.onOutcomeDecided(context));
    }

    public winPaid(context: SpinContext): void
    {
        this.features.forEach(feature => feature.onWinPaid(context));
    }
}
