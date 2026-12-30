import { _decorator, Camera, Graphics, UITransform, Vec3 } from 'cc';
import { type GridPosition } from '../../rules/spin/SymbolGrid';
import { SlotPart } from '../machine/SlotPart';

const { ccclass, property } = _decorator;

/** Draws a line through winning symbols. WinPresenter tells it which ones. */
@ccclass('PaylineView')
export class PaylineView extends SlotPart
{
    @property({ type: Graphics, tooltip: 'Set the color and the width of the line on this component' })
    public line: Graphics = null!;

    @property({ type: Camera, tooltip: 'Only for 3D reels with a perspective camera: that camera' })
    public perspectiveCamera: Camera | null = null;

    public showLine(positions: readonly GridPosition[]): void
    {
        this.line.clear();
        positions.forEach((position, pointIndex) =>
        {
            const point = this.pointOf(this.machine.symbolAt(position).node.worldPosition);
            if (pointIndex === 0)
            {
                this.line.moveTo(point.x, point.y);
            }
            else
            {
                this.line.lineTo(point.x, point.y);
            }
        });
        this.line.stroke();
    }

    public hide(): void
    {
        this.line.clear();
    }

    protected override connect(): void
    {
        this.hide();
    }

    protected override disconnect(): void {}

    private pointOf(symbolPosition: Vec3): Vec3
    {
        const point = symbolPosition.clone();
        if (this.perspectiveCamera)
        {
            this.moveToScreenPlane(point, this.perspectiveCamera.node.worldPosition);
        }
        return this.line.getComponent(UITransform)!.convertToNodeSpaceAR(point);
    }

    // A symbol that is further away looks closer to the middle of the screen.
    // This finds the point at depth 0, where the line is, that looks the same to the camera.
    private moveToScreenPlane(point: Vec3, cameraPosition: Readonly<Vec3>): void
    {
        const share = cameraPosition.z / (cameraPosition.z - point.z);
        Vec3.lerp(point, cameraPosition, point, share);
    }
}
