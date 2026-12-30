import { _decorator, type Node } from 'cc';
import { ReelView } from './ReelView';

const { ccclass, property } = _decorator;

const DEGREES_PER_RADIAN = 180 / Math.PI;

/**
 * A 3D reel. The symbols turn around a drum, like in a real slot machine.
 * It needs a camera with the projection PERSPECTIVE. The demo scene "Fruit 5x3 Bonus 3D" has the right settings.
 */
@ccclass('DrumReelView')
export class DrumReelView extends ReelView
{
    @property({ tooltip: 'The distance between two rows, measured along the drum' })
    public rowHeight = 185;

    @property({ tooltip: 'A smaller drum looks rounder' })
    public drumRadius = 340;

    protected override place(symbol: Node, row: number): void
    {
        // The middle row faces the player. Every other row is turned away by its distance from the middle.
        const middleRow = (this.rowCount - 1) / 2;
        const angle = ((middleRow - row) * this.rowHeight) / this.drumRadius;
        const height = Math.sin(angle) * this.drumRadius;
        const depth = (1 - Math.cos(angle)) * this.drumRadius;
        symbol.setPosition(0, height, -depth);
        symbol.setRotationFromEuler(-angle * DEGREES_PER_RADIAN, 0, 0);
    }
}
