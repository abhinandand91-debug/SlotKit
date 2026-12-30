import { _decorator, type Node } from 'cc';
import { ReelView } from './ReelView';

const { ccclass, property } = _decorator;

/** A flat 2D reel. The symbols move straight down inside a mask. */
@ccclass('FlatReelView')
export class FlatReelView extends ReelView
{
    @property({ tooltip: 'The distance between two rows' })
    public rowHeight = 185;

    protected override place(symbol: Node, row: number): void
    {
        const middleRow = (this.rowCount - 1) / 2;
        symbol.setPosition(0, (middleRow - row) * this.rowHeight, 0);
    }
}
