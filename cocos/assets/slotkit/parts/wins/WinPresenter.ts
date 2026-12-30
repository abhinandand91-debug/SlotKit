import { _decorator, CCInteger, isValid } from 'cc';
import { type SpinContext } from '../../rules/flow/SpinContext';
import { type GridPosition } from '../../rules/spin/SymbolGrid';
import { SlotPart } from '../machine/SlotPart';
import { type IWinStep, wait } from '../machine/WinStep';
import { PaylineView } from './PaylineView';

const { ccclass, property } = _decorator;

/** Shows the wins one after another: the winning symbols pulse and a line connects them. */
@ccclass('WinPresenter')
export class WinPresenter extends SlotPart implements IWinStep
{
    @property({ type: PaylineView, tooltip: 'Optional: draws a line through the winning symbols' })
    public paylineView: PaylineView | null = null;

    @property({ min: 0 })
    public secondsPerWin = 0.8;

    @property({ type: CCInteger, min: 1, tooltip: 'With many wins, only the best ones are shown. All of them are paid' })
    public maximumLines = 4;

    public readonly order = 0;

    public async show(context: SpinContext): Promise<void>
    {
        const outcome = context.outcome;
        for (const extraWin of outcome.extraWins)
        {
            await this.showSymbols(extraWin.positions, false);
        }
        if (outcome.scatterWin)
        {
            await this.showSymbols(outcome.scatterWin.positions, false);
        }

        const bestLines = outcome.lineWins.slice().sort((left, right) => right.amount - left.amount);
        bestLines.splice(this.maximumLines);
        for (const lineWin of bestLines)
        {
            await this.showSymbols(lineWin.positions, true);
        }
    }

    protected override connect(): void
    {
        this.machine.addWinStep(this);
    }

    protected override disconnect(): void
    {
        this.machine.removeWinStep(this);
    }

    private async showSymbols(positions: GridPosition[], withLine: boolean): Promise<void>
    {
        // This part may be removed while a win is showing
        if (!this.isValid)
        {
            return;
        }

        const symbols = positions.map(position => this.machine.symbolAt(position));
        const line = this.paylineView;
        symbols.forEach(symbol => symbol.setHighlighted(true));
        if (withLine && isValid(line))
        {
            line!.showLine(positions);
        }

        await wait(this.machine, this.secondsPerWin);

        symbols.forEach(symbol => symbol.setHighlighted(false));
        if (isValid(line))
        {
            line!.hide();
        }
    }
}
