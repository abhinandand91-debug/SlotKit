using System.Collections.Generic;

namespace SlotKit
{
    /// <summary>Reads the optional parts of a machine file: free spins, jackpots and the bonus game.</summary>
    internal sealed class AddOnSettingsReader
    {
        private readonly MachineData data;
        private readonly MachineDefinition machine;
        private readonly SymbolLookup symbols;
        private readonly List<string> problems;

        public AddOnSettingsReader(MachineData data, MachineDefinition machine, SymbolLookup symbols, List<string> problems)
        {
            this.data = data;
            this.machine = machine;
            this.symbols = symbols;
            this.problems = problems;
        }

        public void ReadEverything()
        {
            ReadFreeSpins();
            ReadJackpot();
            ReadPickBonus();
        }

        private void ReadFreeSpins()
        {
            FreeSpinsData freeSpins = data.freeSpins;
            if (freeSpins == null || freeSpins.awards == null || freeSpins.awards.Length == 0)
            {
                return;
            }

            if (machine.IndexOfKind(SymbolKind.Scatter) < 0)
            {
                problems.Add("freeSpins needs a symbol of the kind scatter.");
            }

            if (freeSpins.winMultiplier < 1)
            {
                problems.Add("freeSpins.winMultiplier must be 1 or more.");
            }

            var awards = new FreeSpinAward[freeSpins.awards.Length];
            for (int awardIndex = 0; awardIndex < awards.Length; awardIndex++)
            {
                FreeSpinAwardData award = freeSpins.awards[awardIndex];
                if (award.scatters < 1 || award.spins < 1)
                {
                    problems.Add($"freeSpins award {awardIndex + 1} needs scatters and spins of 1 or more.");
                }

                awards[awardIndex] = new FreeSpinAward(award.scatters, award.spins);
            }

            machine.FreeSpins = new FreeSpinsSettings(awards, freeSpins.winMultiplier);
        }

        private void ReadJackpot()
        {
            JackpotData jackpot = data.jackpot;
            if (jackpot == null || jackpot.tiers == null || jackpot.tiers.Length == 0)
            {
                return;
            }

            var tiers = new JackpotTier[jackpot.tiers.Length];
            for (int tierIndex = 0; tierIndex < tiers.Length; tierIndex++)
            {
                JackpotTierData tier = jackpot.tiers[tierIndex];
                if (tier.symbolCount < 1 || tier.startValue < 1 || tier.contributionPercent < 0)
                {
                    problems.Add($"Jackpot \"{tier.name}\" needs a symbolCount and startValue of 1 or more.");
                }

                tiers[tierIndex] = new JackpotTier(tier.name, tier.symbolCount, tier.startValue, tier.contributionPercent);
            }

            machine.Jackpot = new JackpotSettings(symbols.Find(jackpot.symbol, "jackpot.symbol"), tiers);
        }

        private void ReadPickBonus()
        {
            PickBonusData bonus = data.pickBonus;
            if (bonus == null || bonus.prizes == null || bonus.prizes.Length == 0)
            {
                return;
            }

            if (bonus.picks < 1 || bonus.boxes < bonus.picks)
            {
                problems.Add("pickBonus needs at least 1 pick, and at least as many boxes as picks.");
            }

            int[] triggerReels = bonus.triggerReels ?? new int[0];
            if (triggerReels.Length == 0)
            {
                problems.Add("pickBonus.triggerReels is empty.");
            }

            foreach (int reel in triggerReels)
            {
                if (reel < 0 || reel >= data.reels)
                {
                    problems.Add($"pickBonus uses reel {reel}. Reels go from 0 (left) to {data.reels - 1}.");
                }
            }

            var prizes = new PickPrize[bonus.prizes.Length];
            for (int prizeIndex = 0; prizeIndex < prizes.Length; prizeIndex++)
            {
                PickPrizeData prize = bonus.prizes[prizeIndex];
                if (prize.totalBets < 1 || prize.weight < 1)
                {
                    problems.Add($"pickBonus prize {prizeIndex + 1} needs totalBets and weight of 1 or more.");
                }

                prizes[prizeIndex] = new PickPrize(prize.totalBets, prize.weight);
            }

            int triggerSymbol = symbols.Find(bonus.triggerSymbol, "pickBonus.triggerSymbol");
            machine.PickBonus = new PickBonusSettings(triggerSymbol, triggerReels, bonus.boxes, bonus.picks, prizes);
        }
    }
}
