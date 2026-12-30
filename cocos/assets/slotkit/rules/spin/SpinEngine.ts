import { type MachineDefinition } from '../machine/MachineDefinition';
import { type IRandom } from './Random';
import { SpinOutcome } from './SpinOutcome';
import { SymbolGrid } from './SymbolGrid';
import { type IWinRule, PaylineRule, ScatterRule } from './WinRules';

/** Decides where the reels stop and what that wins. It knows nothing about credits or graphics. */
export class SpinEngine
{
    private forcedStops: readonly number[] | null = null;

    /** Uses paylines and scatters, unless you give your own list of win rules. */
    public constructor(
        private readonly machine: MachineDefinition,
        private readonly random: IRandom,
        private readonly winRules: IWinRule[] = [new PaylineRule(), new ScatterRule()],
    ) {}

    public spin(lineBet: number): SpinOutcome
    {
        const stops = this.forcedStops ?? this.chooseRandomStops();
        this.forcedStops = null;
        return this.outcomeAt(stops, lineBet);
    }

    /** What these stops would win. Nothing here is random. */
    public outcomeAt(stops: readonly number[], lineBet: number): SpinOutcome
    {
        const grid = new SymbolGrid(this.machine, stops);
        const outcome = new SpinOutcome(stops, grid, lineBet, lineBet * this.machine.paylines.length);
        for (const winRule of this.winRules)
        {
            winRule.findWins(this.machine, outcome);
        }
        return outcome;
    }

    /** For testing: the next spin stops here instead of at random. */
    public forceNextStops(stops: readonly number[]): void
    {
        if (stops.length !== this.machine.reels)
        {
            throw new Error(`Expected ${this.machine.reels} stops, one for each reel, but got ${stops.length}.`);
        }
        this.forcedStops = stops;
    }

    private chooseRandomStops(): number[]
    {
        return this.machine.reelStrips.map(strip => this.random.next(strip.length));
    }
}
