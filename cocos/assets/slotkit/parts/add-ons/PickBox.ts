import { _decorator, Button, Component, Label, UIOpacity } from 'cc';
import { Signal } from '../../rules/Signal';
import { formatCredits } from '../hud/creditText';

const { ccclass, property } = _decorator;

const VISIBLE = 255;
const OPENED_BOX = 90;
const MISSED_PRIZE = 115;

/** One box of the bonus game. PickBonusView decides what is inside. */
@ccclass('PickBox')
export class PickBox extends Component
{
    @property(Button)
    public button: Button = null!;

    @property({ type: UIOpacity, tooltip: 'Makes the picture of the box fade when it is open' })
    public picture: UIOpacity = null!;

    @property(Label)
    public prizeText: Label = null!;

    @property({ type: UIOpacity, tooltip: 'Makes prizes that were not picked look faint' })
    public prizeOpacity: UIOpacity = null!;

    /** The player pressed this box. */
    public readonly pressed = new Signal<[box: PickBox]>();

    private opened = false;

    public get isOpen(): boolean
    {
        return this.opened;
    }

    protected override onEnable(): void
    {
        this.button.node.on(Button.EventType.CLICK, this.onPressed, this);
    }

    protected override onDisable(): void
    {
        this.button.node?.off(Button.EventType.CLICK, this.onPressed, this);
    }

    public close(): void
    {
        this.opened = false;
        this.button.interactable = true;
        this.picture.opacity = VISIBLE;
        this.prizeText.string = '';
    }

    /** Shows the prize. A prize the player did not pick is shown faintly. */
    public open(prize: number, isPicked: boolean): void
    {
        this.opened = true;
        this.button.interactable = false;
        this.picture.opacity = OPENED_BOX;
        this.prizeOpacity.opacity = isPicked ? VISIBLE : MISSED_PRIZE;
        this.prizeText.string = formatCredits(prize);
    }

    private onPressed(): void
    {
        this.pressed.emit(this);
    }
}
