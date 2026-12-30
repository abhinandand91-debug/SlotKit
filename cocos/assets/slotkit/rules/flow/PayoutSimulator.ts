import { addStandardFeatures } from '../add-ons/StandardFeatures';
import { type MachineDefinition } from '../machine/MachineDefinition';
import { GameSession } from '../session/GameSession';
import { SeededRandom } from '../spin/Random';
import { SpinEngine } from '../spin/SpinEngine';
import { type SpinContext } from './SpinContext';
import { SpinFlow } from './SpinFlow';

// More credits than any test needs, but small enough to be exact in JavaScript
const PLENTY_OF_CREDITS = 1000000000000000;

/** What many spins paid back. */
export class PayoutReport
{
    public paidSpins = 0;
    public freeSpins = 0;
    public winningSpins = 0;
    public wagered = 0;
    public returned = 0;

    /** How much of all bets the machine gives back, in percent. Slot games call this RTP. */
    public get returnPercent(): number
    {
        return this.wagered === 0 ? 0 : (100 * this.returned) / this.wagered;
    }

    /** How many of the paid spins win something, in percent. */
    public get hitPercent(): number
    {
        return this.paidSpins === 0 ? 0 : (100 * this.winningSpins) / this.paidSpins;
    }
}

/** Plays many spins without graphics to measure what a machine pays back. */
export function simulatePayout(machine: MachineDefinition, paidSpins: number, seed: number, lineBetIndex: number): PayoutReport
{
    const session = new GameSession(machine);
    session.bet.select(lineBetIndex);
    session.wallet.add(PLENTY_OF_CREDITS);
    const random = new SeededRandom(seed);
    const flow = new SpinFlow(session, new SpinEngine(machine, random));
    addStandardFeatures(flow.features, machine, random);

    const report = new PayoutReport();
    let spinAgain = false;
    while (report.paidSpins < paidSpins || spinAgain)
    {
        const context = flow.requestSpin();
        if (!context)
        {
            break;
        }
        count(context, report);
        flow.payWin();
        spinAgain = context.spinAgain;
        flow.finish();
    }
    return report;
}

function count(context: SpinContext, report: PayoutReport): void
{
    report.returned += context.outcome.totalWin;
    if (context.isFreeSpin)
    {
        report.freeSpins++;
        return;
    }
    report.paidSpins++;
    report.wagered += context.totalBet;
    if (context.outcome.totalWin > 0)
    {
        report.winningSpins++;
    }
}
