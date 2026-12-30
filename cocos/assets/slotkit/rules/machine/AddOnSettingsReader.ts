import { type MachineData } from './MachineData';
import { type MachineDefinition } from './MachineDefinition';
import { SymbolKind } from './SymbolDefinition';
import { type SymbolLookup } from './SymbolLookup';

/** Reads the optional parts of a machine file: free spins, jackpots and the bonus game. */
export class AddOnSettingsReader
{
    public constructor(
        private readonly data: MachineData,
        private readonly machine: MachineDefinition,
        private readonly symbols: SymbolLookup,
        private readonly problems: string[],
    )
    {}

    public readEverything(): void
    {
        this.readFreeSpins();
        this.readJackpot();
        this.readPickBonus();
    }

    private readFreeSpins(): void
    {
        const freeSpins = this.data.freeSpins;
        if (!freeSpins?.awards?.length)
        {
            return;
        }
        if (this.machine.indexOfKind(SymbolKind.Scatter) < 0)
        {
            this.problems.push('freeSpins needs a symbol of the kind scatter.');
        }
        if (!(freeSpins.winMultiplier >= 1))
        {
            this.problems.push('freeSpins.winMultiplier must be 1 or more.');
        }
        freeSpins.awards.forEach((award, awardIndex) =>
        {
            if (!(award.scatters >= 1 && award.spins >= 1))
            {
                this.problems.push(`freeSpins award ${awardIndex + 1} needs scatters and spins of 1 or more.`);
            }
        });
        this.machine.freeSpins = { awards: freeSpins.awards, winMultiplier: freeSpins.winMultiplier };
    }

    private readJackpot(): void
    {
        const jackpot = this.data.jackpot;
        if (!jackpot?.tiers?.length)
        {
            return;
        }
        for (const tier of jackpot.tiers)
        {
            if (!(tier.symbolCount >= 1 && tier.startValue >= 1 && tier.contributionPercent >= 0))
            {
                this.problems.push(`Jackpot "${tier.name}" needs a symbolCount and startValue of 1 or more.`);
            }
        }
        this.machine.jackpot = { symbol: this.symbols.find(jackpot.symbol, 'jackpot.symbol'), tiers: jackpot.tiers };
    }

    private readPickBonus(): void
    {
        const bonus = this.data.pickBonus;
        if (!bonus?.prizes?.length)
        {
            return;
        }
        if (!(bonus.picks >= 1 && bonus.boxes >= bonus.picks))
        {
            this.problems.push('pickBonus needs at least 1 pick, and at least as many boxes as picks.');
        }

        const triggerReels = bonus.triggerReels ?? [];
        if (triggerReels.length === 0)
        {
            this.problems.push('pickBonus.triggerReels is empty.');
        }
        for (const reel of triggerReels.filter(triggerReel => triggerReel < 0 || triggerReel >= this.data.reels))
        {
            this.problems.push(`pickBonus uses reel ${reel}. Reels go from 0 (left) to ${this.data.reels - 1}.`);
        }

        bonus.prizes.forEach((prize, prizeIndex) =>
        {
            if (!(prize.totalBets >= 1 && prize.weight >= 1))
            {
                this.problems.push(`pickBonus prize ${prizeIndex + 1} needs totalBets and weight of 1 or more.`);
            }
        });
        this.machine.pickBonus = {
            triggerSymbol: this.symbols.find(bonus.triggerSymbol, 'pickBonus.triggerSymbol'),
            triggerReels,
            boxes: bonus.boxes,
            picks: bonus.picks,
            prizes: bonus.prizes,
        };
    }
}
