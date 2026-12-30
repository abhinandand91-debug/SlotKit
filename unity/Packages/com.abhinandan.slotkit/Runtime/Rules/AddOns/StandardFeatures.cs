namespace SlotKit
{
    /// <summary>Adds every feature that the machine file has settings for.</summary>
    public static class StandardFeatures
    {
        public static void AddTo(FeatureList features, MachineDefinition machine, IRandom random)
        {
            if (machine.FreeSpins != null)
            {
                features.Add(new FreeSpinsFeature(machine));
            }

            if (machine.PickBonus != null)
            {
                features.Add(new PickBonusFeature(machine, random));
            }

            if (machine.Jackpot != null)
            {
                features.Add(new JackpotFeature(machine));
            }
        }
    }
}
