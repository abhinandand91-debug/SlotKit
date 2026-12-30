using System.Collections.Generic;

namespace SlotKit
{
    /// <summary>Finds the number of a symbol by its id while a machine file is read, and reports unknown ids.</summary>
    internal sealed class SymbolLookup
    {
        private readonly Dictionary<string, int> indexById = new Dictionary<string, int>();
        private readonly List<string> problems;

        public SymbolLookup(List<string> problems)
        {
            this.problems = problems;
        }

        public void Add(string id, int symbolIndex)
        {
            if (string.IsNullOrEmpty(id))
            {
                problems.Add($"Symbol {symbolIndex + 1} has no id.");
            }
            else if (indexById.ContainsKey(id))
            {
                problems.Add($"Two symbols have the id \"{id}\".");
            }
            else
            {
                indexById.Add(id, symbolIndex);
            }
        }

        /// <summary>Returns the symbol's index. An unknown id is reported together with the place that uses it.</summary>
        public int Find(string id, string usedBy)
        {
            if (id != null && indexById.TryGetValue(id, out int symbolIndex))
            {
                return symbolIndex;
            }

            problems.Add($"{usedBy} uses the symbol \"{id}\", which is not in the symbols list.");
            return 0;
        }
    }
}
