import { describe, expect, it } from 'vitest';
import { FreeSpinsFeature } from '../assets/slotkit/rules/add-ons/FreeSpinsFeature';
import { JackpotFeature } from '../assets/slotkit/rules/add-ons/JackpotFeature';
import { PickBonusFeature } from '../assets/slotkit/rules/add-ons/PickBonusFeature';
import { SpinFlow } from '../assets/slotkit/rules/flow/SpinFlow';
import { type MachineData } from '../assets/slotkit/rules/machine/MachineData';
import { readMachine } from '../assets/slotkit/rules/machine/MachineReader';
import { type Bet } from '../assets/slotkit/rules/session/Bet';
import { GameSession } from '../assets/slotkit/rules/session/GameSession';
import { SeededRandom } from '../assets/slotkit/rules/spin/Random';
import { SpinEngine } from '../assets/slotkit/rules/spin/SpinEngine';
import { loadMachine, MACHINE_NAMES, readShared } from './support';

// The files in shared/test-spins were written by the C# rules. Unity checks the same files.
const EXTRA_CREDITS = 10000000;
const SPINS_PER_BET = 50;

interface TestSpins
{
    seed: number;
    spins: Record<string, unknown>[];
}

interface BrokenMachines
{
    cases: { mistake: string; problems: string[]; machine: MachineData }[];
}

function changeBet(bet: Bet): void
{
    if (bet.canIncrease)
    {
        bet.increase();
        return;
    }
    bet.select(0);
}

describe('Cocos gives the same results as Unity', () =>
{
    it.each(MACHINE_NAMES)('%s: every recorded spin', name =>
    {
        const machine = loadMachine(name);
        const recording = readShared<TestSpins>(`test-spins/${name}.json`);
        const session = new GameSession(machine);
        session.wallet.add(EXTRA_CREDITS);
        const random = new SeededRandom(recording.seed);
        const flow = new SpinFlow(session, new SpinEngine(machine, random));
        const freeSpins = machine.freeSpins ? new FreeSpinsFeature(machine) : null;
        const jackpot = machine.jackpot ? new JackpotFeature(machine) : null;
        const pickBonus = machine.pickBonus ? new PickBonusFeature(machine, random) : null;
        for (const feature of [freeSpins, jackpot, pickBonus])
        {
            if (feature)
            {
                flow.features.add(feature);
            }
        }

        expect(recording.spins.length).toBeGreaterThan(1000);
        recording.spins.forEach((expected, spinIndex) =>
        {
            if (spinIndex % SPINS_PER_BET === 0)
            {
                changeBet(session.bet);
            }
            const context = flow.requestSpin()!;
            flow.payWin();
            const played = {
                stops: context.outcome.stops,
                isFreeSpin: context.isFreeSpin,
                lineWins: context.outcome.lineWins.length,
                visibleWin: context.outcome.visibleWin,
                totalWin: context.outcome.totalWin,
                balance: session.wallet.balance,
                freeSpinsLeft: freeSpins ? freeSpins.remaining : 0,
                jackpots: jackpot ? jackpot.tiers.map((_, tierIndex) => jackpot.valueOfTier(tierIndex)) : [],
            };
            expect(played, `spin ${spinIndex}`).toEqual(expected);
            flow.finish();
        });
    });

    const broken = readShared<BrokenMachines>('test-spins/broken-machines.json').cases;
    it.each(broken)('explains $mistake in the same words', ({ machine, problems }) =>
    {
        expect(readMachine(machine).problems).toEqual(problems);
    });
});
