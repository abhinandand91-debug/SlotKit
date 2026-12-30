import { _decorator, error, isValid, Label, Node } from 'cc';
import { type PickBonusRound } from '../../rules/add-ons/PickBonusFeature';
import { type SpinContext } from '../../rules/flow/SpinContext';
import { formatCredits } from '../hud/creditText';
import { SlotPart } from '../machine/SlotPart';
import { type IWinStep, wait } from '../machine/WinStep';
import { PickBonusAddOn } from './PickBonusAddOn';
import { PickBox } from './PickBox';

const { ccclass, property } = _decorator;

/** Shows the bonus game and lets the player open the boxes. */
@ccclass('PickBonusView')
export class PickBonusView extends SlotPart implements IWinStep
{
    @property(PickBonusAddOn)
    public pickBonus: PickBonusAddOn = null!;

    @property({ type: Node, tooltip: 'The panel with the boxes. It is hidden until the bonus game starts' })
    public panel: Node = null!;

    @property(Label)
    public titleText: Label = null!;

    @property({ type: [PickBox], tooltip: 'At least as many as pickBonus.boxes in the machine file' })
    public boxes: PickBox[] = [];

    @property({ min: 0, tooltip: 'How long the result stays on the screen, in seconds' })
    public secondsForResult = 2;

    public readonly order = 10;

    private round: PickBonusRound | null = null;
    private picksUsed = 0;
    private prizeSoFar = 0;

    /** Continues `show` when the player has opened the last box. */
    private finishPicking: () => void = () => undefined;

    public async show(_context: SpinContext): Promise<void>
    {
        this.round = this.pickBonus.feature?.round ?? null;
        if (!this.round)
        {
            return;
        }

        this.openPanel(this.round);
        await new Promise<void>(resolve => (this.finishPicking = resolve));
        // The view may have been removed while the player was picking
        if (!this.isValid)
        {
            return;
        }

        this.showMissedPrizes(this.round);
        this.titleText.string = `YOU WON ${formatCredits(this.prizeSoFar)}!`;
        const panel = this.panel;
        await wait(this.machine, this.secondsForResult);
        if (isValid(panel))
        {
            panel.active = false;
        }
    }

    protected override connect(): void
    {
        this.panel.active = false;
        const settings = this.machine.definition.pickBonus;
        if (settings && this.boxes.length < settings.boxes)
        {
            error(
                `SlotKit: "${this.node.name}" has ${this.boxes.length} boxes, but the machine file asks for ${settings.boxes}. ` +
                    'The bonus game is not shown.',
            );
            return;
        }
        for (const box of this.boxes)
        {
            box.pressed.on(this.onBoxPressed, this);
        }
        this.machine.addWinStep(this);
    }

    protected override disconnect(): void
    {
        this.machine.removeWinStep(this);
        for (const box of this.boxes.filter(existing => isValid(existing)))
        {
            box.pressed.off(this);
        }
        this.finishPicking();
    }

    private openPanel(round: PickBonusRound): void
    {
        this.picksUsed = 0;
        this.prizeSoFar = 0;
        this.boxes.forEach((box, boxIndex) =>
        {
            box.close();
            box.node.active = boxIndex < round.boxes;
        });
        this.panel.active = true;
        this.showPicksLeft(round);
    }

    private onBoxPressed(box: PickBox): void
    {
        if (!this.round || this.picksUsed >= this.round.picks || box.isOpen)
        {
            return;
        }

        const prize = this.round.prizeOfPick(this.picksUsed);
        box.open(prize, true);
        this.prizeSoFar += prize;
        this.picksUsed++;
        this.showPicksLeft(this.round);
        if (this.picksUsed === this.round.picks)
        {
            this.finishPicking();
        }
    }

    private showPicksLeft(round: PickBonusRound): void
    {
        const picksLeft = round.picks - this.picksUsed;
        this.titleText.string = picksLeft === 1 ? 'PICK 1 MORE BOX' : `PICK ${picksLeft} BOXES`;
    }

    private showMissedPrizes(round: PickBonusRound): void
    {
        let nextPrize = round.picks;
        for (const box of this.boxes)
        {
            if (box.isOpen || nextPrize >= round.boxes)
            {
                continue;
            }
            box.open(round.prizeOfPick(nextPrize), false);
            nextPrize++;
        }
    }
}
