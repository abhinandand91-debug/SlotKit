import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { describe, expect, it } from 'vitest';
import { LuckySpinFeature } from '../assets/demo/examples/LuckySpinFeature';
import { FreeSpinsFeature } from '../assets/slotkit/rules/add-ons/FreeSpinsFeature';
import { JackpotFeature } from '../assets/slotkit/rules/add-ons/JackpotFeature';
import { PickBonusFeature } from '../assets/slotkit/rules/add-ons/PickBonusFeature';
import { simulatePayout } from '../assets/slotkit/rules/flow/PayoutSimulator';
import { type SpinContext } from '../assets/slotkit/rules/flow/SpinContext';
import { SpinFlow, SpinState } from '../assets/slotkit/rules/flow/SpinFlow';
import { WinLevel, type MachineDefinition } from '../assets/slotkit/rules/machine/MachineDefinition';
import { readMachine } from '../assets/slotkit/rules/machine/MachineReader';
import { GameSession } from '../assets/slotkit/rules/session/GameSession';
import { SeededRandom } from '../assets/slotkit/rules/spin/Random';
import { SpinEngine } from '../assets/slotkit/rules/spin/SpinEngine';
import { BELL, GEM, loadMachine, MACHINE_NAMES, SEVEN, smallMachineData, STAR, WILD } from './support';

function smallMachine(change: (data: ReturnType<typeof smallMachineData>) => void = () => undefined): MachineDefinition
{
    const data = smallMachineData();
    change(data);
    return readMachine(data).machine!;
}

function start(machine: MachineDefinition)
{
    const random = new SeededRandom(1);
    const session = new GameSession(machine);
    const engine = new SpinEngine(machine, random);
    return { random, session, engine, flow: new SpinFlow(session, engine) };
}

describe('wins', () =>
{
    const engine = new SpinEngine(smallMachine(), new SeededRandom(1));

    it.each([
        ['three sevens', [SEVEN, SEVEN, SEVEN], 100],
        ['a wild replaces a seven', [SEVEN, WILD, SEVEN], 100],
        ['two wilds alone beat two bells and a wild pair', [WILD, WILD, STAR], 40],
        ['two wilds and a bell pay as the better win', [WILD, WILD, BELL], 50],
        ['three wilds', [WILD, WILD, WILD], 500],
        ['two bells', [BELL, BELL, SEVEN], 20],
        ['a line must start at the left reel', [SEVEN, BELL, BELL], 0],
        ['three scatters pay on the total bet', [STAR, STAR, STAR], 30],
        ['a special symbol pays nothing', [GEM, GEM, GEM], 0],
    ])('%s', (_name, stops, expected) =>
    {
        expect(engine.outcomeAt(stops, 10).totalWin).toBe(expected);
    });

    it('names the size of a win', () =>
    {
        const machine = smallMachine();
        expect([0, 99, 100, 250, 500].map(win => machine.winLevelOf(win, 10))).toEqual([
            WinLevel.None,
            WinLevel.Normal,
            WinLevel.Big,
            WinLevel.Mega,
            WinLevel.Epic,
        ]);
    });
});

describe('a spin', () =>
{
    it('takes the bet first and pays the win when the reels stop', () =>
    {
        const { session, engine, flow } = start(smallMachine());
        engine.forceNextStops([SEVEN, SEVEN, SEVEN]);
        flow.requestSpin();
        expect(session.wallet.balance).toBe(99);
        expect(flow.requestSpin()).toBeNull();
        flow.payWin();
        expect(session.wallet.balance).toBe(109);
        flow.finish();
        expect(flow.state).toBe(SpinState.Idle);
    });

    it('is refused without enough credits, and nothing changes', () =>
    {
        const { session, flow } = start(smallMachine(data => (data.startBalance = 0)));
        expect(flow.requestSpin()!.rejectionReason).toBe('Not enough credits');
        expect(session.wallet.balance).toBe(0);
        expect(flow.state).toBe(SpinState.Idle);
    });

    it('does not allow its steps in the wrong order', () =>
    {
        const { flow } = start(smallMachine());
        expect(() => flow.payWin()).toThrow('The spin is Idle');
        expect(() => flow.finish()).toThrow('The spin is Idle');
    });
});

describe('add-ons', () =>
{
    it('free spins keep the bet that won them and double the wins', () =>
    {
        const machine = smallMachine(data => (data.freeSpins = { winMultiplier: 2, awards: [{ scatters: 3, spins: 2 }] }));
        const { session, engine, flow } = start(machine);
        const freeSpins = new FreeSpinsFeature(machine);
        flow.features.add(freeSpins);
        engine.forceNextStops([STAR, STAR, STAR]);
        const first = flow.requestSpin()!;
        flow.payWin();
        flow.finish();
        expect([first.spinAgain, freeSpins.remaining]).toEqual([true, 2]);

        session.bet.increase();
        const balance = session.wallet.balance;
        engine.forceNextStops([SEVEN, SEVEN, SEVEN]);
        const free = flow.requestSpin()!;
        flow.payWin();
        expect([free.isFreeSpin, free.lineBet, session.wallet.balance - balance]).toEqual([true, 1, 20]);
        expect(freeSpins.roundWin).toBe(20);
    });

    it('a jackpot grows with the bets and starts again after a win', () =>
    {
        const tier = { name: 'MINI', symbolCount: 3, startValue: 50, contributionPercent: 25 };
        const machine = smallMachine(data => (data.jackpot = { symbol: 'gem', tiers: [tier] }));
        const { session, engine, flow } = start(machine);
        const jackpot = new JackpotFeature(machine);
        flow.features.add(jackpot);
        session.bet.increase();
        engine.forceNextStops([SEVEN, BELL, SEVEN]);
        flow.requestSpin();
        flow.payWin();
        flow.finish();
        expect(jackpot.valueOfTier(0)).toBe(52);

        engine.forceNextStops([GEM, GEM, GEM]);
        expect(flow.requestSpin()!.outcome.totalWin).toBe(55);
        expect(jackpot.valueOfTier(0)).toBe(50);
    });

    it('the pick bonus is a surprise that is still part of the total win', () =>
    {
        const machine = smallMachine(data =>
        {
            const prizes = [{ totalBets: 4, weight: 1 }];
            data.pickBonus = { triggerSymbol: 'gem', triggerReels: [0, 2], boxes: 5, picks: 2, prizes };
        });
        const { random, engine, flow } = start(machine);
        const bonus = new PickBonusFeature(machine, random);
        flow.features.add(bonus);
        engine.forceNextStops([GEM, SEVEN, GEM]);
        const { outcome } = flow.requestSpin()!;
        expect([outcome.visibleWin, outcome.totalWin, bonus.round!.boxes]).toEqual([0, 8, 5]);
    });
});

describe('payout', () =>
{
    it.each(MACHINE_NAMES)('%s gives back between 88% and 98%', name =>
    {
        const machine = loadMachine(name);
        const report = simulatePayout(machine, 300000, 5, machine.lineBets.length - 1);
        expect(report.returnPercent).toBeGreaterThan(88);
        expect(report.returnPercent).toBeLessThan(98);
    }, 60000);
});

describe('The example add-on in the guide', () =>
{
    it('doubles only every tenth paid spin', () =>
    {
        const feature = new LuckySpinFeature();
        const multipliers: number[] = [];
        for (let spin = 1; spin <= 20; spin++)
        {
            const context = { isFreeSpin: false, outcome: { multiplier: 1 } } as SpinContext;
            feature.onSpinAccepted(context);
            feature.onOutcomeDecided(context);
            multipliers.push(context.outcome.multiplier);
        }
        expect(multipliers.map((multiplier, index) => (multiplier === 2 ? index + 1 : 0)).filter(Boolean)).toEqual([10, 20]);
    });
});

describe('The small example in the machine file guide', () =>
{
    it('is a correct machine', () =>
    {
        const guide = readFileSync(join(__dirname, '..', '..', 'docs', 'machine-file.md'), 'utf8');
        const example = guide.match(/```json\n(\{[\s\S]*?\n\})\n```/)![1];
        expect(readMachine(JSON.parse(example)).problems).toEqual([]);
    });
});
