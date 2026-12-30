// Made by tools/make-content.mjs from assets/slotkit/rules. Do not edit.
var __defProp = Object.defineProperty;
var __getOwnPropDesc = Object.getOwnPropertyDescriptor;
var __getOwnPropNames = Object.getOwnPropertyNames;
var __hasOwnProp = Object.prototype.hasOwnProperty;
var __defNormalProp = (obj, key, value) => key in obj ? __defProp(obj, key, { enumerable: true, configurable: true, writable: true, value }) : obj[key] = value;
var __export = (target, all) => {
  for (var name in all)
    __defProp(target, name, { get: all[name], enumerable: true });
};
var __copyProps = (to, from, except, desc) => {
  if (from && typeof from === "object" || typeof from === "function") {
    for (let key of __getOwnPropNames(from))
      if (!__hasOwnProp.call(to, key) && key !== except)
        __defProp(to, key, { get: () => from[key], enumerable: !(desc = __getOwnPropDesc(from, key)) || desc.enumerable });
  }
  return to;
};
var __toCommonJS = (mod) => __copyProps(__defProp({}, "__esModule", { value: true }), mod);
var __publicField = (obj, key, value) => __defNormalProp(obj, typeof key !== "symbol" ? key + "" : key, value);

// assets/slotkit/rules/machine/MachineReader.ts
var MachineReader_exports = {};
__export(MachineReader_exports, {
  SUPPORTED_FORMAT_VERSION: () => SUPPORTED_FORMAT_VERSION,
  readMachine: () => readMachine
});
module.exports = __toCommonJS(MachineReader_exports);

// assets/slotkit/rules/machine/SymbolDefinition.ts
var SymbolDefinition = class {
  constructor(id, kind, multiplierByMatches) {
    this.id = id;
    this.kind = kind;
    this.multiplierByMatches = multiplierByMatches;
  }
  /**
   * How many times the bet this many matching symbols pay, or 0.
   * Scatters multiply the total bet; all other symbols multiply the line bet.
   */
  multiplierFor(matches) {
    return this.multiplierByMatches.get(matches) ?? 0;
  }
};

// assets/slotkit/rules/machine/AddOnSettingsReader.ts
var AddOnSettingsReader = class {
  constructor(data, machine, symbols, problems) {
    this.data = data;
    this.machine = machine;
    this.symbols = symbols;
    this.problems = problems;
  }
  readEverything() {
    this.readFreeSpins();
    this.readJackpot();
    this.readPickBonus();
  }
  readFreeSpins() {
    const freeSpins = this.data.freeSpins;
    if (!freeSpins?.awards?.length) {
      return;
    }
    if (this.machine.indexOfKind(2 /* Scatter */) < 0) {
      this.problems.push("freeSpins needs a symbol of the kind scatter.");
    }
    if (!(freeSpins.winMultiplier >= 1)) {
      this.problems.push("freeSpins.winMultiplier must be 1 or more.");
    }
    freeSpins.awards.forEach((award, awardIndex) => {
      if (!(award.scatters >= 1 && award.spins >= 1)) {
        this.problems.push(`freeSpins award ${awardIndex + 1} needs scatters and spins of 1 or more.`);
      }
    });
    this.machine.freeSpins = { awards: freeSpins.awards, winMultiplier: freeSpins.winMultiplier };
  }
  readJackpot() {
    const jackpot = this.data.jackpot;
    if (!jackpot?.tiers?.length) {
      return;
    }
    for (const tier of jackpot.tiers) {
      if (!(tier.symbolCount >= 1 && tier.startValue >= 1 && tier.contributionPercent >= 0)) {
        this.problems.push(`Jackpot "${tier.name}" needs a symbolCount and startValue of 1 or more.`);
      }
    }
    this.machine.jackpot = { symbol: this.symbols.find(jackpot.symbol, "jackpot.symbol"), tiers: jackpot.tiers };
  }
  readPickBonus() {
    const bonus = this.data.pickBonus;
    if (!bonus?.prizes?.length) {
      return;
    }
    if (!(bonus.picks >= 1 && bonus.boxes >= bonus.picks)) {
      this.problems.push("pickBonus needs at least 1 pick, and at least as many boxes as picks.");
    }
    const triggerReels = bonus.triggerReels ?? [];
    if (triggerReels.length === 0) {
      this.problems.push("pickBonus.triggerReels is empty.");
    }
    for (const reel of triggerReels.filter((triggerReel) => triggerReel < 0 || triggerReel >= this.data.reels)) {
      this.problems.push(`pickBonus uses reel ${reel}. Reels go from 0 (left) to ${this.data.reels - 1}.`);
    }
    bonus.prizes.forEach((prize, prizeIndex) => {
      if (!(prize.totalBets >= 1 && prize.weight >= 1)) {
        this.problems.push(`pickBonus prize ${prizeIndex + 1} needs totalBets and weight of 1 or more.`);
      }
    });
    this.machine.pickBonus = {
      triggerSymbol: this.symbols.find(bonus.triggerSymbol, "pickBonus.triggerSymbol"),
      triggerReels,
      boxes: bonus.boxes,
      picks: bonus.picks,
      prizes: bonus.prizes
    };
  }
};

// assets/slotkit/rules/machine/MachineDefinition.ts
var MachineDefinition = class {
  constructor() {
    __publicField(this, "name", "");
    __publicField(this, "reels", 0);
    __publicField(this, "rows", 0);
    __publicField(this, "symbols", []);
    /** One strip of symbol indices per reel. A reel shows `rows` symbols in a row from its strip. */
    __publicField(this, "reelStrips", []);
    /** For each payline, the row it crosses on each reel. Row 0 is the top row. */
    __publicField(this, "paylines", []);
    __publicField(this, "lineBets", []);
    __publicField(this, "defaultLineBetIndex", 0);
    __publicField(this, "startBalance", 0);
    // A win of this many total bets counts as big, mega or epic
    __publicField(this, "bigWinMultiplier", 0);
    __publicField(this, "megaWinMultiplier", 0);
    __publicField(this, "epicWinMultiplier", 0);
    // Add-on settings; null when the machine file does not have them
    __publicField(this, "freeSpins", null);
    __publicField(this, "jackpot", null);
    __publicField(this, "pickBonus", null);
  }
  /** The index of the symbol with this id, or -1. */
  indexOfSymbol(id) {
    return this.symbols.findIndex((symbol) => symbol.id === id);
  }
  /** The index of the first symbol of this kind, or -1. */
  indexOfKind(kind) {
    return this.symbols.findIndex((symbol) => symbol.kind === kind);
  }
  winLevelOf(win, totalBet) {
    if (win <= 0) {
      return 0 /* None */;
    }
    if (win >= totalBet * this.epicWinMultiplier) {
      return 4 /* Epic */;
    }
    if (win >= totalBet * this.megaWinMultiplier) {
      return 3 /* Mega */;
    }
    return win >= totalBet * this.bigWinMultiplier ? 2 /* Big */ : 1 /* Normal */;
  }
};

// assets/slotkit/rules/machine/SymbolLookup.ts
var SymbolLookup = class {
  constructor(problems) {
    this.problems = problems;
    __publicField(this, "indexById", /* @__PURE__ */ new Map());
  }
  add(id, symbolIndex) {
    if (!id) {
      this.problems.push(`Symbol ${symbolIndex + 1} has no id.`);
    } else if (this.indexById.has(id)) {
      this.problems.push(`Two symbols have the id "${id}".`);
    } else {
      this.indexById.set(id, symbolIndex);
    }
  }
  /** Returns the symbol's index. An unknown id is reported together with the place that uses it. */
  find(id, usedBy) {
    const symbolIndex = this.indexById.get(id);
    if (symbolIndex === void 0) {
      this.problems.push(`${usedBy} uses the symbol "${id}", which is not in the symbols list.`);
      return 0;
    }
    return symbolIndex;
  }
};

// assets/slotkit/rules/machine/MachineReader.ts
var SUPPORTED_FORMAT_VERSION = 1;
function readMachine(data) {
  return new MachineReader().read(data);
}
var MachineReader = class {
  constructor() {
    __publicField(this, "problems", []);
    __publicField(this, "machine", new MachineDefinition());
    __publicField(this, "symbols", new SymbolLookup(this.problems));
  }
  read(data) {
    if (this.canRead(data)) {
      this.readSymbols(data);
      this.readReelStrips(data);
      this.readPaylines(data);
      this.readBets(data);
      this.readWinLevels(data);
      new AddOnSettingsReader(data, this.machine, this.symbols, this.problems).readEverything();
    }
    return { machine: this.problems.length === 0 ? this.machine : null, problems: this.problems };
  }
  canRead(data) {
    if (!data) {
      this.problems.push("The machine file is empty.");
      return false;
    }
    if (data.formatVersion !== SUPPORTED_FORMAT_VERSION) {
      this.problems.push(`formatVersion is ${data.formatVersion}, but this SlotKit reads version ${SUPPORTED_FORMAT_VERSION}.`);
      return false;
    }
    if (!(data.reels >= 1 && data.rows >= 1)) {
      this.problems.push("The machine needs at least 1 reel and 1 row.");
      return false;
    }
    this.machine.name = data.name;
    this.machine.reels = data.reels;
    this.machine.rows = data.rows;
    return true;
  }
  readSymbols(data) {
    const symbols = data.symbols ?? [];
    if (symbols.length === 0) {
      this.problems.push("The machine has no symbols.");
    }
    this.machine.symbols = symbols.map((symbol, symbolIndex) => this.readSymbol(symbol, symbolIndex));
  }
  readSymbol(symbol, symbolIndex) {
    this.symbols.add(symbol.id, symbolIndex);
    const multiplierByMatches = /* @__PURE__ */ new Map();
    for (const pay of symbol.pays ?? []) {
      if (pay.matches >= 1 && pay.multiplier >= 1) {
        multiplierByMatches.set(pay.matches, pay.multiplier);
      } else {
        this.problems.push(`Symbol "${symbol.id}" has a pay without matches or multiplier.`);
      }
    }
    return new SymbolDefinition(symbol.id, this.readKind(symbol), multiplierByMatches);
  }
  readKind(symbol) {
    switch (symbol.kind) {
      case "regular":
        return 0 /* Regular */;
      case "wild":
        return 1 /* Wild */;
      case "scatter":
        return 2 /* Scatter */;
      case "special":
        return 3 /* Special */;
      default:
        this.problems.push(`Symbol "${symbol.id}" has the kind "${symbol.kind}". Use regular, wild, scatter or special.`);
        return 0 /* Regular */;
    }
  }
  readReelStrips(data) {
    const strips = data.reelStrips ?? [];
    if (strips.length !== data.reels) {
      this.problems.push(`The machine has ${data.reels} reels, but reelStrips has ${strips.length}.`);
    }
    this.machine.reelStrips = strips.map((strip, reel) => {
      const symbolIds = strip.symbols ?? [];
      if (symbolIds.length < data.rows) {
        this.problems.push(
          `Reel ${reel + 1} has ${symbolIds.length} symbols, but needs at least ${data.rows}, one for each row.`
        );
      }
      return symbolIds.map((symbolId) => this.symbols.find(symbolId, `Reel ${reel + 1}`));
    });
  }
  readPaylines(data) {
    const paylines = data.paylines ?? [];
    if (paylines.length === 0) {
      this.problems.push("The machine has no paylines.");
    }
    this.machine.paylines = paylines.map((payline) => payline.rows ?? []);
    this.machine.paylines.forEach((rows, lineIndex) => {
      if (rows.length !== data.reels) {
        this.problems.push(`Payline ${lineIndex + 1} has ${rows.length} rows, but needs ${data.reels}, one for each reel.`);
      }
      for (const row of rows.filter((lineRow) => lineRow < 0 || lineRow >= data.rows)) {
        this.problems.push(`Payline ${lineIndex + 1} uses row ${row}. Rows go from 0 (top) to ${data.rows - 1}.`);
      }
    });
  }
  readBets(data) {
    this.machine.lineBets = data.lineBets ?? [];
    this.machine.startBalance = data.startBalance;
    if (this.machine.lineBets.length === 0) {
      this.problems.push("The machine has no lineBets.");
      return;
    }
    for (const lineBet of this.machine.lineBets.filter((bet) => bet < 1)) {
      this.problems.push(`The line bet ${lineBet} must be 1 or more.`);
    }
    this.machine.defaultLineBetIndex = this.machine.lineBets.indexOf(data.defaultLineBet);
    if (this.machine.defaultLineBetIndex < 0) {
      this.problems.push(`defaultLineBet is ${data.defaultLineBet}, which is not one of the lineBets.`);
    }
  }
  readWinLevels(data) {
    const levels = data.winLevels;
    if (!levels || levels.big < 1 || levels.mega <= levels.big || levels.epic <= levels.mega) {
      this.problems.push("winLevels needs big, mega and epic, each larger than the one before.");
      return;
    }
    this.machine.bigWinMultiplier = levels.big;
    this.machine.megaWinMultiplier = levels.mega;
    this.machine.epicWinMultiplier = levels.epic;
  }
};
