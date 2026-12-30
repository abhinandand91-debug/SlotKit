// Plays the four demo scenes in a real browser build, like a player would.
// 1. Build the project for web-mobile with the debug option.
// 2. In the cocos folder, run: python3 -m http.server 7461
// 3. Open http://localhost:7461/build/web-mobile/ and paste this into the browser's console:
//      await import('/tests/browser/playTest.js').then(test => test.playEverything())

/* global cc */

const FRAME_TIME = 1 / 30;
const FRAMES_AT_ONCE = 10;
const SPINS_PER_SCENE = 5;
const LONGEST_WAIT = 30000;

/** Lets the browser finish other work, such as loading files. Unlike setTimeout it is never slowed down. */
const nextTask = () => new Promise(resolve =>
{
    const channel = new MessageChannel();
    channel.port1.onmessage = resolve;
    channel.port2.postMessage(null);
});
const find = type => cc.director.getScene().getComponentInChildren(type);
const machine = () => find('SlotMachine');
const textOf = name => machine().node.getChildByName(name).getComponent(cc.Label).string;
const creditsIn = name => Number(textOf(name).replace(/,/g, ''));
const press = node => node.emit(cc.Button.EventType.CLICK, node.getComponent(cc.Button));

function check(condition, message)
{
    if (!condition)
    {
        throw new Error(message);
    }
}

// The test moves the game forward itself, because a browser slows down pages that nobody looks at
async function playFrames(count)
{
    for (let frame = 0; frame < count; frame++)
    {
        cc.director.tick(FRAME_TIME);
        await Promise.resolve();
    }
    await nextTask();
}

async function waitFor(condition, message)
{
    const started = Date.now();
    while (!condition())
    {
        check(Date.now() - started < LONGEST_WAIT, `Waited too long: ${message}`);
        await playFrames(FRAMES_AT_ONCE);
    }
}

async function openScene(name)
{
    let isOpen = false;
    cc.director.loadScene(name, problem =>
    {
        check(!problem, `${name} cannot be opened`);
        isOpen = true;
    });
    await waitFor(() => isOpen, `${name} does not open`);
    await playFrames(5);
    check(machine()?.isReady, `${name} is not ready`);
}

const visibleBoxes = () => machine().node.getComponentsInChildren('PickBox').filter(box => box.node.activeInHierarchy);

async function finishSpin()
{
    await waitFor(() =>
    {
        visibleBoxes().filter(box => !box.isOpen).forEach(box => press(box.node));
        return !machine().isBusy;
    }, 'the spin does not finish');
}

const visibleSymbols = (strip, stop, rows) => Array.from({ length: rows }, (_, row) => strip[(stop + row) % strip.length]);

/** Tries stops with a separate copy of the reels until the result is the wanted one. */
function forceResult(isWanted)
{
    const { reelStrips, rows, symbols } = machine().definition;
    for (let attempt = 0; attempt < 200000; attempt++)
    {
        const stops = reelStrips.map(strip => Math.floor(Math.random() * strip.length));
        const columns = stops.map((stop, reel) => visibleSymbols(reelStrips[reel], stop, rows).map(symbol => symbols[symbol].id));
        if (isWanted(columns))
        {
            machine().forceNextStops(stops);
            return;
        }
    }
    throw new Error('No such result was found');
}

const countSymbol = (columns, id) => columns.flat().filter(symbol => symbol === id).length;
const hasBonus = columns => [0, 2, 4].every(reel => columns[reel].includes('chest'));

function checkReelsShow(outcome)
{
    const { definition } = machine();
    for (let reel = 0; reel < definition.reels; reel++)
    {
        for (let row = 0; row < definition.rows; row++)
        {
            const expected = definition.symbols[outcome.grid.symbolAt(reel, row)].id;
            const shown = machine().symbolAt({ reel, row }).sprite.spriteFrame.name;
            check(shown === expected, `Reel ${reel}, row ${row} shows ${shown}, but the result is ${expected}`);
        }
    }
}

async function playNormalSpins()
{
    const owner = {};
    machine().winPaid.on(context => checkReelsShow(context.outcome), owner);
    for (let spin = 0; spin < SPINS_PER_SCENE; spin++)
    {
        press(machine().node.getChildByName('Spin Button'));
        check(machine().isBusy, 'The spin button does nothing');
        await finishSpin();
        check(creditsIn('Balance') === machine().session.wallet.balance, 'The balance label is wrong');
    }
    machine().winPaid.off(owner);
}

async function playFreeSpins()
{
    forceResult(columns => countSymbol(columns, 'star') === 3 && !hasBonus(columns));
    let freeSpins = 0;
    const owner = {};
    machine().spinStarted.on(context => (freeSpins += context.isFreeSpin ? 1 : 0), owner);
    machine().requestSpin();
    await finishSpin();
    machine().spinStarted.off(owner);
    check(freeSpins >= 8, `Only ${freeSpins} free spins were played`);
}

async function playBonusGame()
{
    forceResult(columns => hasBonus(columns) && countSymbol(columns, 'star') < 3);
    let outcome = null;
    const owner = {};
    machine().winPaid.on(context => (outcome = context.outcome), owner);
    machine().requestSpin();
    await waitFor(() => visibleBoxes().length === 9, 'the bonus game does not open');
    machine().winPaid.off(owner);
    check(creditsIn('Win') === outcome.visibleWin, 'The win label gives the prize away');
    await finishSpin();
    check(creditsIn('Win') === outcome.totalWin, 'The bonus prize is not in the win label');
}

async function removePartsDuringAWin()
{
    forceResult(columns => hasBonus(columns) && countSymbol(columns, 'star') < 3);
    machine().requestSpin();
    await waitFor(() => visibleBoxes().length === 9, 'the bonus game does not open');
    find('PickBonusView').node.destroy();
    find('WinPresenter').node.destroy();
    find('SlotSounds').node.destroy();
    await finishSpin();
    machine().requestSpin();
    await finishSpin();
}

function refuseSpinWithoutCredits()
{
    const { wallet } = machine().session;
    wallet.tryTake(wallet.balance);
    machine().requestSpin();
    check(textOf('Message') === 'Not enough credits', 'The refused spin is not explained');
    check(!machine().isBusy, 'The machine is stuck after a refused spin');
}

export async function playEverything()
{
    const errors = [];
    const onError = event => errors.push(event.message ?? String(event.reason));
    window.addEventListener('error', onError);
    window.addEventListener('unhandledrejection', onError);
    const passed = [];
    const run = async (name, test) =>
    {
        await test();
        passed.push(name);
    };

    try
    {
        while (!cc.director.getScene())
        {
            await new Promise(resolve => setTimeout(resolve, 100));
        }
        cc.game.pause();
        for (const scene of ['Classic 3x3', 'Fruit 5x3', 'Fruit 5x3 Bonus', 'Fruit 5x3 Bonus 3D'])
        {
            await run(`${scene}: opens`, () => openScene(scene));
            await run(`${scene}: normal spins`, playNormalSpins);
            if (scene.includes('Bonus'))
            {
                await run(`${scene}: free spins`, playFreeSpins);
                await run(`${scene}: bonus game`, playBonusGame);
                await run(`${scene}: remove parts during a win`, removePartsDuringAWin);
            }
            await run(`${scene}: no credits`, refuseSpinWithoutCredits);
        }
    }
    catch (problem)
    {
        errors.push(problem.message);
    }
    window.removeEventListener('error', onError);
    window.removeEventListener('unhandledrejection', onError);
    cc.game.resume();
    return { passed, errors };
}
