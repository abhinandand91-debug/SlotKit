import { _decorator, Component, error, isValid, JsonAsset, type SpriteFrame } from 'cc';
import { type SlotFeature } from '../../rules/flow/SlotFeature';
import { type SpinContext } from '../../rules/flow/SpinContext';
import { SpinFlow, SpinState } from '../../rules/flow/SpinFlow';
import { type MachineData } from '../../rules/machine/MachineData';
import { type MachineDefinition } from '../../rules/machine/MachineDefinition';
import { readMachine } from '../../rules/machine/MachineReader';
import { GameSession } from '../../rules/session/GameSession';
import { Signal } from '../../rules/Signal';
import { type IRandom, SeededRandom } from '../../rules/spin/Random';
import { SpinEngine } from '../../rules/spin/SpinEngine';
import { type GridPosition } from '../../rules/spin/SymbolGrid';
import { ReelView, SPARE_SYMBOLS } from '../reels/ReelView';
import { type SymbolView } from '../reels/SymbolView';
import { SymbolArt } from './SymbolArt';
import { type IWinStep, wait } from './WinStep';

const { ccclass, property } = _decorator;

/**
 * The heart of the game. It reads the machine file, starts the reels and tells the other parts what happens.
 * It does not draw anything and does not know which parts exist, so parts can be added or removed freely.
 *
 * The order of events in one spin:
 * spinStarted, reelStopped (once for each reel), winPaid, the win steps, winShown.
 */
@ccclass('SlotMachine')
export class SlotMachine extends Component
{
    @property({ type: JsonAsset, tooltip: 'The JSON file with the reels, symbols, pays and bets' })
    public machineFile: JsonAsset | null = null;

    @property({ type: SymbolArt, tooltip: 'The pictures of the symbols' })
    public symbolArt: SymbolArt | null = null;

    @property({ type: [ReelView], tooltip: 'The reels from left to right' })
    public reels: ReelView[] = [];

    @property({ min: 0, tooltip: 'How long the first reel turns at full speed, in seconds' })
    public firstReelTime = 0.6;

    @property({ min: 0, tooltip: 'How much longer each next reel turns, in seconds' })
    public extraTimePerReel = 0.25;

    @property({ min: 0, tooltip: 'The pause before a spin that starts by itself, such as a free spin, in seconds' })
    public pauseBeforeNextSpin = 0.6;

    /** The bet is taken, the result is decided and the reels start. */
    public readonly spinStarted = new Signal<[context: SpinContext]>();

    /** The spin could not start. The text says why, for example "Not enough credits". */
    public readonly spinRefused = new Signal<[reason: string]>();

    /** One reel has stopped. The number is the reel; 0 is the left one. */
    public readonly reelStopped = new Signal<[reelIndex: number]>();

    /** All reels have stopped and the win is in the wallet. */
    public readonly winPaid = new Signal<[context: SpinContext]>();

    /** The player has seen everything this spin won. */
    public readonly winShown = new Signal<[context: SpinContext]>();

    /** isBusy has changed. */
    public readonly busyChanged = new Signal();

    /** These three exist as soon as isReady is true. */
    public definition!: MachineDefinition;
    public session!: GameSession;
    /** The random numbers of this machine. Add-ons use it too, so tests can repeat a whole game. */
    public random!: IRandom;

    private ready = false;
    private engine!: SpinEngine;
    private flow!: SpinFlow;
    private winSteps: IWinStep[] = [];
    private movingReels = 0;
    private startsNextSpinItself = false;

    /** False when the setup has a mistake. The Console then says what to fix. */
    public get isReady(): boolean
    {
        return this.ready;
    }

    /** True from the start of a spin until the player may press the button again. */
    public get isBusy(): boolean
    {
        return !this.ready || this.flow.state !== SpinState.Idle || this.startsNextSpinItself;
    }

    protected override onLoad(): void
    {
        const problems = this.findProblems();
        if (problems.length > 0)
        {
            error(`SlotKit: "${this.node.name}" cannot start.\n- ${problems.join('\n- ')}`);
            return;
        }
        this.startNewGame();
    }

    protected override onDestroy(): void
    {
        // Cocos destroys child nodes first, so the reels are usually gone already
        for (const reel of this.reels.filter(existing => isValid(existing)))
        {
            reel.stopped.off(this);
        }
    }

    /** Starts a spin. Nothing happens while another spin is running. */
    public requestSpin(): void
    {
        if (!this.isBusy)
        {
            this.startSpin();
        }
    }

    /** Adds rules, for example free spins. Add-ons call this when the game starts. */
    public addFeature(feature: SlotFeature): void
    {
        this.flow.features.add(feature);
    }

    public addWinStep(step: IWinStep): void
    {
        this.winSteps.push(step);
        this.winSteps.sort((left, right) => left.order - right.order);
    }

    public removeWinStep(step: IWinStep): void
    {
        this.winSteps = this.winSteps.filter(existing => existing !== step);
    }

    /** The object that shows the symbol at this place in the window. */
    public symbolAt(position: GridPosition): SymbolView
    {
        return this.reels[position.reel].symbolAtRow(position.row);
    }

    /** For testing: the next spin stops here instead of at random. */
    public forceNextStops(stops: readonly number[]): void
    {
        this.engine.forceNextStops(stops);
    }

    /** Everything that stops this machine from working. An empty list means it is fine. */
    public findProblems(): string[]
    {
        if (!this.machineFile)
        {
            return ['No machine file is chosen.'];
        }
        const { machine, problems } = readMachine(this.machineFile.json as MachineData | null);
        if (!machine)
        {
            return problems;
        }
        return this.findReelProblems(machine).concat(this.findArtProblems(machine));
    }

    private findReelProblems(machine: MachineDefinition): string[]
    {
        const problems: string[] = [];
        if (this.reels.length !== machine.reels)
        {
            problems.push(`The machine file has ${machine.reels} reels, but the Reels list has ${this.reels.length}.`);
        }

        const neededViews = machine.rows + SPARE_SYMBOLS;
        this.reels.forEach((reel, reelIndex) =>
        {
            if (!reel)
            {
                problems.push(`Place ${reelIndex + 1} in the Reels list is empty.`);
            }
            else if (reel.symbolViews.length < neededViews)
            {
                problems.push(
                    `Reel ${reelIndex + 1} needs ${neededViews} symbol views: one for each row and ${SPARE_SYMBOLS} spare ones.`,
                );
            }
        });
        return problems;
    }

    private findArtProblems(machine: MachineDefinition): string[]
    {
        const art = this.symbolArt;
        if (!art)
        {
            return ['No Symbol Art is chosen.'];
        }
        return machine.symbols
            .filter(symbol => !art.findPicture(symbol.id))
            .map(symbol => `${art.node.name} has no picture for the symbol "${symbol.id}".`);
    }

    private startNewGame(): void
    {
        this.definition = readMachine(this.machineFile!.json as unknown as MachineData).machine!;
        this.random = new SeededRandom();
        this.session = new GameSession(this.definition);
        this.engine = new SpinEngine(this.definition, this.random);
        this.flow = new SpinFlow(this.session, this.engine);
        this.loadReels();
        this.ready = true;
    }

    private loadReels(): void
    {
        const pictures = this.definition.symbols.map(symbol => this.symbolArt!.findPicture(symbol.id) as SpriteFrame);
        this.reels.forEach((reel, reelIndex) =>
        {
            const strip = this.definition.reelStrips[reelIndex];
            reel.load(reelIndex, strip, pictures, this.random.next(strip.length));
            reel.stopped.on(this.onReelStopped, this);
        });
    }

    private startSpin(): void
    {
        this.startsNextSpinItself = false;
        const context = this.flow.requestSpin();
        if (!context)
        {
            return;
        }
        if (context.rejectionReason)
        {
            this.busyChanged.emit();
            this.spinRefused.emit(context.rejectionReason);
            return;
        }

        this.movingReels = this.reels.length;
        this.reels.forEach((reel, reelIndex) =>
        {
            reel.spin(context.outcome.stops[reelIndex], this.firstReelTime + this.extraTimePerReel * reelIndex);
        });
        this.busyChanged.emit();
        this.spinStarted.emit(context);
    }

    private onReelStopped(reelIndex: number): void
    {
        this.reelStopped.emit(reelIndex);
        this.movingReels--;
        if (this.movingReels > 0)
        {
            return;
        }

        const context = this.flow.current!;
        this.flow.payWin();
        this.winPaid.emit(context);
        void this.showWin(context);
    }

    private async showWin(context: SpinContext): Promise<void>
    {
        // A copy, because a part may be removed while its win is showing
        for (const step of this.winSteps.slice())
        {
            await step.show(context);
        }

        this.flow.finish();
        this.startsNextSpinItself = context.spinAgain;
        this.winShown.emit(context);
        this.busyChanged.emit();
        if (this.startsNextSpinItself)
        {
            await wait(this, this.pauseBeforeNextSpin);
            this.startSpin();
        }
    }
}
