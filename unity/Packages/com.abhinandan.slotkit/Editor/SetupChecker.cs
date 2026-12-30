using System.Collections.Generic;

namespace SlotKit.Editor
{
    /// <summary>Finds mistakes in a slot machine before you press Play.</summary>
    public static class SetupChecker
    {
        public static List<string> FindProblems(SlotMachine machine)
        {
            List<string> problems = machine.FindProblems();
            if (MachineFile.TryRead(machine.MachineFileAsset, out MachineDefinition definition, out _))
            {
                CheckAddOn<FreeSpinsAddOn>(machine, definition.FreeSpins != null, "freeSpins", "Free Spins", problems);
                CheckAddOn<JackpotAddOn>(machine, definition.Jackpot != null, "jackpot", "Jackpot", problems);
                CheckAddOn<PickBonusAddOn>(machine, definition.PickBonus != null, "pickBonus", "Pick Bonus", problems);
            }

            return problems;
        }

        // Settings without their add-on are easy to miss: the game runs, but it pays back less than planned
        private static void CheckAddOn<T>(SlotMachine machine, bool hasSettings, string settingsName, string addOnName, List<string> problems) where T : SlotPart
        {
            bool hasAddOn = machine.GetComponentInChildren<T>(true) != null;
            if (hasSettings && !hasAddOn)
            {
                problems.Add($"The machine file has {settingsName} settings, but there is no {addOnName} add-on under this object. The machine will pay back less.");
            }
            else if (!hasSettings && hasAddOn)
            {
                problems.Add($"There is a {addOnName} add-on, but the machine file has no {settingsName} settings.");
            }
        }
    }
}
