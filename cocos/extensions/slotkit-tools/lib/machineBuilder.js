'use strict';

// Puts a complete slot machine together from the normal parts, for any number of reels and rows.
// The result is made of ordinary nodes, so you can move, restyle or delete everything afterwards.
// The sizes are the same as in SlotMachineBuilder for Unity, for a design of 1920 x 1080.

const { UiMaker, color, SIMPLE, SLICED, GOLD } = require('./ui');

const SPARE_SYMBOLS = 2;
const REEL_WIDTH = 210;
const REEL_GAP = 10;
const ROW_HEIGHT = 185;
const SYMBOL_SIZE = 165;
const FRAME_BORDER = 28;
const WINDOW_Y = 30;
const BAR_Y = -435;
const TOP_Y = 455;
const SCREEN_WIDTH = 4000;
const SCREEN_HEIGHT = 1080;
const JACKPOT_WIDTH = 420;
const BOX_SIZE = 170;
const BOX_SPACE = 205;

class MachineBuilder
{
    /** machine is the checked definition; machineFile is the uuid of its JSON file. */
    constructor(assets, machine, machineFile, name, use3dReels)
    {
        this.assets = assets;
        this.ui = new UiMaker(assets);
        this.machine = machine;
        this.machineFile = machineFile;
        this.name = name;
        this.use3dReels = use3dReels;
    }

    /** Pass the camera only for 3D reels in a scene; a prefab cannot know the camera of its scene. */
    build(perspectiveCamera = null)
    {
        this.root = this.ui.box(this.name, 0, 0, 1920, SCREEN_HEIGHT);
        this.root.addChild(this.ui.image('Background', 0, 0, SCREEN_WIDTH, SCREEN_HEIGHT, 'ui/plain', SIMPLE, color(33, 20, 74)));
        const art = this.root.addChild(this.ui.box('Symbol Art', 0, 0, 0, 0));
        const symbolArt = this.addScript(art, 'machine/SymbolArt', {
            pictures: this.machine.symbols.map(symbol => this.assets.picture(`symbols/${symbol.id}`)),
        });
        const reels = this.buildReels();
        this.addScript(this.root, 'machine/SlotMachine', {
            machineFile: { __uuid__: this.machineFile, __expectedType__: 'cc.JsonAsset' },
            symbolArt,
            reels,
        });

        this.buildWinPresenter(perspectiveCamera);
        this.buildHud();
        this.buildSounds();
        this.buildAddOns();
        return this.root;
    }

    addScript(node, script, properties)
    {
        return node.addComponent(this.assets.script(script), properties);
    }

    buildReels()
    {
        const { reels, rows } = this.machine;
        const windowWidth = reels * REEL_WIDTH + (reels - 1) * REEL_GAP;
        const windowHeight = rows * ROW_HEIGHT;
        const frameWidth = windowWidth + 2 * FRAME_BORDER;
        const frame = this.ui.image('Reels', 0, WINDOW_Y, frameWidth, windowHeight + 2 * FRAME_BORDER, 'ui/panel', SLICED);
        this.root.addChild(frame);

        const views = [];
        for (let reel = 0; reel < reels; reel++)
        {
            const x = (reel - (reels - 1) / 2) * (REEL_WIDTH + REEL_GAP);
            const reelNode = frame.addChild(this.ui.image(`Reel ${reel + 1}`, x, 0, REEL_WIDTH, windowHeight, 'ui/reel', SLICED));
            views.push(this.buildReel(reelNode, windowHeight));
        }
        return views;
    }

    buildReel(reelNode, windowHeight)
    {
        // A mask draws its own shape, so it cannot be on the same node as the picture of the reel
        const window = reelNode.addChild(this.ui.box('Window', 0, 0, REEL_WIDTH, windowHeight));
        window.addComponent('cc.Graphics', { _fillColor: color(255, 255, 255, 0) });
        window.addComponent('cc.Mask', { _type: 0, _inverted: false });

        const symbolViews = [];
        for (let index = 0; index < this.machine.rows + SPARE_SYMBOLS; index++)
        {
            const symbol = window.addChild(this.ui.box(`Symbol ${index + 1}`, 0, 0, SYMBOL_SIZE, SYMBOL_SIZE));
            const sprite = this.ui.addSprite(symbol, null, SIMPLE);
            symbolViews.push(this.addScript(symbol, 'reels/SymbolView', { sprite }));
        }
        return this.addScript(reelNode, this.use3dReels ? 'reels/DrumReelView' : 'reels/FlatReelView', { symbolViews });
    }

    buildWinPresenter(perspectiveCamera)
    {
        const lineNode = this.root.addChild(this.ui.box('Payline', 0, 0, 1920, SCREEN_HEIGHT));
        const line = lineNode.addComponent('cc.Graphics', { _lineWidth: 12, _strokeColor: GOLD, _lineJoin: 1, _lineCap: 1 });
        const paylineView = this.addScript(lineNode, 'wins/PaylineView', { line, perspectiveCamera });
        const presenter = this.root.addChild(this.ui.box('Win Presenter', 0, 0, 0, 0));
        this.addScript(presenter, 'wins/WinPresenter', { paylineView });
    }

    buildHud()
    {
        if (!this.machine.jackpot)
        {
            this.root.addChild(this.ui.text('Title', 0, TOP_Y, 1200, this.name.toUpperCase(), 64, GOLD).node);
        }
        this.root.addChild(this.ui.image('Bar', -130, BAR_Y, 1400, 130, 'ui/panel', SLICED));

        const balance = this.buildValue('Balance', 'BALANCE', -650);
        this.addScript(balance.node, 'hud/BalanceLabel', { balanceText: balance.label });
        const win = this.buildValue('Win', 'WIN', 330);
        this.addScript(win.node, 'hud/WinLabel', { winText: win.label });
        this.buildBetSelector();

        const spin = this.ui.button('Spin Button', 740, -390, 250, 250, 'ui/spin-button', SIMPLE, 'SPIN', 62);
        this.root.addChild(spin.node);
        this.addScript(spin.node, 'hud/SpinButton', { button: spin.button });

        const message = this.ui.text('Message', 0, -316, 1200, '', 42);
        this.root.addChild(message.node);
        this.addScript(message.node, 'hud/MessageLabel', { messageText: message.label });
    }

    buildValue(name, caption, x)
    {
        this.root.addChild(this.ui.text(`${name} Caption`, x, BAR_Y + 32, 300, caption, 26, GOLD).node);
        const value = this.ui.text(name, x, BAR_Y - 14, 300, '0', 48);
        this.root.addChild(value.node);
        return value;
    }

    buildBetSelector()
    {
        const x = -165;
        const bet = this.buildValue('Total Bet', 'TOTAL BET', x);
        const lower = this.ui.button('Lower Bet', x - 165, BAR_Y, 84, 84, 'ui/button', SLICED, '-', 60);
        const raise = this.ui.button('Raise Bet', x + 165, BAR_Y, 84, 84, 'ui/button', SLICED, '+', 60);
        this.root.addChild(lower.node);
        this.root.addChild(raise.node);
        this.addScript(bet.node, 'hud/BetSelector', { raiseButton: raise.button, lowerButton: lower.button, betText: bet.label });
    }

    buildSounds()
    {
        const sounds = this.root.addChild(this.ui.box('Sounds', 0, 0, 0, 0));
        const audioSource = sounds.addComponent('cc.AudioSource', { _clip: null, _loop: false, _playOnAwake: false, _volume: 1 });
        this.addScript(sounds, 'wins/SlotSounds', {
            audioSource,
            spin: this.assets.sound('spin'),
            reelStop: this.assets.sound('reel-stop'),
            win: this.assets.sound('win'),
            bigWin: this.assets.sound('big-win'),
            refused: this.assets.sound('refused'),
        });
    }

    buildAddOns()
    {
        if (this.machine.freeSpins)
        {
            const freeSpins = this.addAddOn('Free Spins Add-on', 'add-ons/FreeSpinsAddOn');
            const text = this.ui.text('Free Spins', 0, 372, 1200, '', 36);
            this.root.addChild(text.node);
            this.addScript(text.node, 'add-ons/FreeSpinsLabel', { freeSpins, label: text.label });
        }
        if (this.machine.jackpot)
        {
            this.buildJackpots();
        }
        if (this.machine.pickBonus)
        {
            this.buildPickBonus();
        }
    }

    addAddOn(name, script)
    {
        return this.addScript(this.root.addChild(this.ui.box(name, 0, 0, 0, 0)), script, {});
    }

    buildJackpots()
    {
        const jackpot = this.addAddOn('Jackpot Add-on', 'add-ons/JackpotAddOn');
        const tierCount = this.machine.jackpot.tiers.length;
        for (let tierIndex = 0; tierIndex < tierCount; tierIndex++)
        {
            const x = (tierIndex - (tierCount - 1) / 2) * (JACKPOT_WIDTH + 30);
            const panel = this.root.addChild(this.ui.image(`Jackpot ${tierIndex + 1}`, x, TOP_Y, JACKPOT_WIDTH, 96, 'ui/panel', SLICED));
            const name = this.ui.text('Name', 0, 22, JACKPOT_WIDTH, '', 26, GOLD);
            const value = this.ui.text('Value', 0, -14, JACKPOT_WIDTH, '', 44);
            panel.addChild(name.node);
            panel.addChild(value.node);
            this.addScript(panel, 'add-ons/JackpotLabel', { jackpot, tierIndex, nameText: name.label, valueText: value.label });
        }
    }

    buildPickBonus()
    {
        const pickBonus = this.addAddOn('Pick Bonus Add-on', 'add-ons/PickBonusAddOn');
        const view = this.root.addChild(this.ui.box('Pick Bonus', 0, 0, 0, 0));

        // The panel covers the whole screen, so the buttons behind it cannot be pressed
        const panel = view.addChild(this.ui.box('Panel', 0, 0, SCREEN_WIDTH, SCREEN_HEIGHT));
        panel.addComponent('cc.BlockInputEvents', {});

        // The dark layer has its own node, because in Cocos the children of a transparent picture are transparent too
        panel.addChild(this.ui.image('Dark Layer', 0, 0, SCREEN_WIDTH, SCREEN_HEIGHT, 'ui/plain', SIMPLE, color(0, 0, 0, 190)));
        panel.active = false;

        const boxCount = this.machine.pickBonus.boxes;
        const columns = Math.ceil(Math.sqrt(boxCount));
        const rows = Math.ceil(boxCount / columns);
        const width = Math.max(columns * BOX_SPACE + 80, 720);
        const height = rows * BOX_SPACE + 190;
        const frame = panel.addChild(this.ui.image('Frame', 0, 0, width, height, 'ui/panel', SLICED));
        const title = this.ui.text('Title', 0, height / 2 - 75, width, '', 56, GOLD);
        frame.addChild(title.node);

        const boxes = [];
        for (let boxIndex = 0; boxIndex < boxCount; boxIndex++)
        {
            const x = ((boxIndex % columns) - (columns - 1) / 2) * BOX_SPACE;
            const y = ((rows - 1) / 2 - Math.floor(boxIndex / columns)) * BOX_SPACE - 50;
            boxes.push(this.buildBox(frame, boxIndex, x, y));
        }
        this.addScript(view, 'add-ons/PickBonusView', { pickBonus, panel, titleText: title.label, boxes });
    }

    buildBox(frame, boxIndex, x, y)
    {
        const node = frame.addChild(this.ui.box(`Box ${boxIndex + 1}`, x, y, BOX_SIZE, BOX_SIZE));
        const picture = node.addChild(this.ui.image('Picture', 0, 0, BOX_SIZE, BOX_SIZE, 'ui/box', SIMPLE));
        const pictureOpacity = picture.addComponent('cc.UIOpacity', { _opacity: 255 });
        const prize = this.ui.text('Prize', 0, 0, BOX_SIZE, '', 52);
        node.addChild(prize.node);
        const prizeOpacity = prize.node.addComponent('cc.UIOpacity', { _opacity: 255 });
        const button = node.addComponent('cc.Button', { clickEvents: [], _interactable: true, _transition: 0, _target: node });
        return this.addScript(node, 'add-ons/PickBox', { button, picture: pictureOpacity, prizeText: prize.label, prizeOpacity });
    }
}

module.exports = { MachineBuilder };
