using System;
using System.Collections.Generic;
using UnityEngine;

namespace SlotKit
{
    /// <summary>Reads a machine file (JSON) that was added to the project.</summary>
    public static class MachineFile
    {
        /// <summary>Returns true and the machine, or false and what is wrong with the file.</summary>
        public static bool TryRead(TextAsset file, out MachineDefinition machine, out List<string> problems)
        {
            machine = null;
            if (file == null)
            {
                problems = new List<string> { "No machine file is chosen." };
                return false;
            }

            MachineData data;
            try
            {
                data = JsonUtility.FromJson<MachineData>(file.text);
            }
            catch (ArgumentException error)
            {
                problems = new List<string> { $"{file.name} is not correct JSON: {error.Message}" };
                return false;
            }

            return MachineReader.TryRead(data, out machine, out problems);
        }
    }
}
