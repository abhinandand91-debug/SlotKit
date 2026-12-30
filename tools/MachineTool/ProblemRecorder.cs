using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace SlotKit.MachineTool
{
    public sealed class BrokenMachinesData
    {
        public BrokenMachineData[] cases;
    }

    public sealed class BrokenMachineData
    {
        public string mistake;
        public string[] problems;
        public MachineData machine;
    }

    // Fills in what MachineReader says about each broken machine. Read the messages after recording them!
    public static class ProblemRecorder
    {
        public static int Record(string path)
        {
            BrokenMachinesData broken = JsonSerializer.Deserialize<BrokenMachinesData>(File.ReadAllText(path), JsonFiles.Options);
            foreach (BrokenMachineData brokenCase in broken.cases)
            {
                MachineReader.TryRead(brokenCase.machine, out MachineDefinition _, out List<string> problems);
                brokenCase.problems = problems.ToArray();
                Console.WriteLine(brokenCase.mistake + " -> " + string.Join(" | ", problems));
            }

            var options = new JsonSerializerOptions(JsonFiles.Options)
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            };
            File.WriteAllText(path, JsonSerializer.Serialize(broken, options) + "\n");
            return 0;
        }
    }
}
