import { _decorator, AudioClip, AudioSource } from 'cc';
import { type SpinContext } from '../../rules/flow/SpinContext';
import { WinLevel } from '../../rules/machine/MachineDefinition';
import { SlotPart } from '../machine/SlotPart';

const { ccclass, property } = _decorator;

/** Plays a sound at each moment of a spin. Leave a sound empty to skip it. */
@ccclass('SlotSounds')
export class SlotSounds extends SlotPart
{
    @property(AudioSource)
    public audioSource: AudioSource = null!;

    @property(AudioClip)
    public spin: AudioClip | null = null;

    @property(AudioClip)
    public reelStop: AudioClip | null = null;

    @property(AudioClip)
    public win: AudioClip | null = null;

    @property({ type: AudioClip, tooltip: 'For big, mega and epic wins' })
    public bigWin: AudioClip | null = null;

    @property({ type: AudioClip, tooltip: 'When there are not enough credits' })
    public refused: AudioClip | null = null;

    protected override connect(): void
    {
        this.machine.spinStarted.on(() => this.play(this.spin), this);
        this.machine.spinRefused.on(() => this.play(this.refused), this);
        this.machine.reelStopped.on(() => this.play(this.reelStop), this);
        this.machine.winPaid.on(this.playWin, this);
    }

    protected override disconnect(): void
    {
        this.machine.spinStarted.off(this);
        this.machine.spinRefused.off(this);
        this.machine.reelStopped.off(this);
        this.machine.winPaid.off(this);
    }

    private playWin(context: SpinContext): void
    {
        const { visibleWin, totalBet } = context.outcome;
        const level = this.machine.definition.winLevelOf(visibleWin, totalBet);
        if (level >= WinLevel.Big)
        {
            this.play(this.bigWin);
        }
        else if (level === WinLevel.Normal)
        {
            this.play(this.win);
        }
    }

    private play(clip: AudioClip | null): void
    {
        if (clip)
        {
            this.audioSource.playOneShot(clip);
        }
    }
}
