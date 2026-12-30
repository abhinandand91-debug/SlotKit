import { _decorator, Component, SpriteFrame } from 'cc';

const { ccclass, property } = _decorator;

/**
 * The pictures of all symbols. A picture belongs to the symbol with the same name:
 * "seven.png" is the picture of the symbol "seven" in the machine file.
 */
@ccclass('SymbolArt')
export class SymbolArt extends Component
{
    @property({ type: [SpriteFrame], tooltip: 'Drag in one picture for each symbol. The order does not matter' })
    public pictures: SpriteFrame[] = [];

    /** The picture of this symbol, or null. */
    public findPicture(symbolId: string): SpriteFrame | null
    {
        return this.pictures.find(picture => picture !== null && picture.name === symbolId) ?? null;
    }
}
