import { _decorator, Component, Sprite, type SpriteFrame } from 'cc';

const { ccclass, property } = _decorator;

const PULSES_PER_SECOND = 1.6;
const PULSE_SIZE = 0.12;

/** Shows one symbol. The reel reuses a few of these for its whole strip. */
@ccclass('SymbolView')
export class SymbolView extends Component
{
    @property(Sprite)
    public sprite: Sprite = null!;

    private isHighlighted = false;
    private highlightTime = 0;

    protected override update(seconds: number): void
    {
        if (this.isHighlighted)
        {
            this.pulse(seconds);
        }
    }

    /** Changes the picture. */
    public show(picture: SpriteFrame): void
    {
        this.sprite.spriteFrame = picture;
    }

    /** A highlighted symbol grows and shrinks to show that it won. */
    public setHighlighted(highlighted: boolean): void
    {
        this.isHighlighted = highlighted;
        this.highlightTime = 0;
        this.node.setScale(1, 1, 1);
    }

    private pulse(seconds: number): void
    {
        this.highlightTime += seconds;
        const growth = 0.5 - 0.5 * Math.cos(this.highlightTime * PULSES_PER_SECOND * 2 * Math.PI);
        const scale = 1 + PULSE_SIZE * growth;
        this.node.setScale(scale, scale, 1);
    }
}
