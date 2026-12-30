import { _decorator, Component, type Node, type SpriteFrame } from 'cc';
import { Signal } from '../../rules/Signal';
import { ReelMotion } from './ReelMotion';
import { SymbolView } from './SymbolView';

const { ccclass, property } = _decorator;

/** A reel needs one hidden symbol above the window and one below it. */
export const SPARE_SYMBOLS = 2;

/**
 * One reel. This base class turns the strip and stops it at the right symbol.
 * FlatReelView and DrumReelView only decide where each symbol is placed.
 */
@ccclass('ReelView')
export abstract class ReelView extends Component
{
    @property({ type: [SymbolView], tooltip: 'One for each row, and 2 spare ones' })
    public symbolViews: SymbolView[] = [];

    @property({ min: 1 })
    public rowsPerSecond = 22;

    /** The reel has stopped. Gives the number of the reel. */
    public readonly stopped = new Signal<[reelIndex: number]>();

    private reelIndex = 0;
    private strip: number[] = [];
    private pictures: SpriteFrame[] = [];
    private motion: ReelMotion | null = null;
    private previousStop = 0;
    private stop = 0;

    /** The strip position that each view shows now, so a picture only changes when it has to. */
    private shownPositions: number[] = [];

    protected get rowCount(): number
    {
        return this.symbolViews.length - SPARE_SYMBOLS;
    }

    protected override update(seconds: number): void
    {
        if (this.motion?.isMoving)
        {
            this.turn(this.motion, seconds);
        }
    }

    /** Gives the reel its strip and shows it at this stop. Pictures are in the order of the symbols. */
    public load(reelIndex: number, strip: number[], pictures: SpriteFrame[], startStop: number): void
    {
        this.reelIndex = reelIndex;
        this.strip = strip;
        this.pictures = pictures;
        this.stop = startStop;
        this.motion = new ReelMotion(this.rowsPerSecond);
        this.shownPositions = this.symbolViews.map(() => -1);
        this.placeSymbols(this.motion);
    }

    public spin(newStop: number, secondsAtFullSpeed: number): void
    {
        this.previousStop = this.stop;
        this.stop = newStop;
        this.motion!.start(secondsAtFullSpeed);
    }

    /** The view that shows this row; 0 is the top row. Only use it while the reel stands still. */
    public symbolAtRow(row: number): SymbolView
    {
        return this.symbolViews[this.wrap(row, this.symbolViews.length)];
    }

    /** Puts a symbol at its place. Row 0 is the top row; the row can be a fraction or outside the window. */
    protected abstract place(symbol: Node, row: number): void;

    private turn(motion: ReelMotion, seconds: number): void
    {
        motion.advance(seconds);
        this.placeSymbols(motion);
        if (!motion.isMoving)
        {
            this.stopped.emit(this.reelIndex);
        }
    }

    // The whole spin is one long column of symbols. It ends at line 0, which is the top row of the result.
    // rowsLeft says which line of the column is at the top of the window now.
    private placeSymbols(motion: ReelMotion): void
    {
        const lineAboveWindow = Math.floor(motion.rowsLeft) - 1;
        for (let offset = 0; offset < this.symbolViews.length; offset++)
        {
            const line = lineAboveWindow + offset;
            const viewIndex = this.wrap(line, this.symbolViews.length);
            this.place(this.symbolViews[viewIndex].node, line - motion.rowsLeft);
            this.showPicture(viewIndex, this.stripPositionOf(line, motion));
        }
    }

    // The column starts with the symbols of the previous stop, so nothing jumps when the reel starts.
    // All lines before that already belong to the new stop.
    private stripPositionOf(line: number, motion: ReelMotion): number
    {
        const previousTopLine = motion.rowsInSpin;
        if (motion.isMoving && line >= previousTopLine)
        {
            return this.wrap(this.previousStop + line - previousTopLine, this.strip.length);
        }
        return this.wrap(this.stop + line, this.strip.length);
    }

    private showPicture(viewIndex: number, stripPosition: number): void
    {
        if (this.shownPositions[viewIndex] === stripPosition)
        {
            return;
        }
        this.shownPositions[viewIndex] = stripPosition;
        this.symbolViews[viewIndex].show(this.pictures[this.strip[stripPosition]]);
    }

    /** Like %, but the result is never negative: wrap(-1, 5) is 4. */
    private wrap(value: number, length: number): number
    {
        return ((value % length) + length) % length;
    }
}
