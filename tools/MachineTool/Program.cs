using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SlotKit.MachineTool
{
    // Works with machine files outside the game engines:
    //   check <file>                 lists the mistakes in a machine file
    //   payout <file> [spins]        measures what the machine pays back
    //   record <file> <output>       writes test spins that Unity and Cocos must both reproduce
    //   record-problems <file>       fills in the problems that each broken machine must report
    public static class Program
    {
        private const int DefaultPayoutSpins = 1000000;
        private const int SimulationsAtOnce = 4;

        public static int Main(string[] arguments)
        {
            if (arguments.Length < 2)
            {
                Console.WriteLine("Use: check <file> | payout <file> [spins] | record <file> <output> | record-problems <file>");
                return 1;
            }

            switch (arguments[0])
            {
                case "check":
                    return ReadMachine(arguments[1]) != null ? 0 : 1;
                case "payout":
                    int spins = arguments.Length > 2 ? int.Parse(arguments[2]) : DefaultPayoutSpins;
                    return ShowPayout(arguments[1], spins);
                case "record":
                    return Record(arguments[1], arguments[2]);
                case "record-problems":
                    return ProblemRecorder.Record(arguments[1]);
                default:
                    Console.WriteLine("Unknown command: " + arguments[0]);
                    return 1;
            }
        }

        private static MachineDefinition ReadMachine(string path)
        {
            MachineData data = JsonSerializer.Deserialize<MachineData>(File.ReadAllText(path), JsonFiles.Options);
            if (MachineReader.TryRead(data, out MachineDefinition machine, out List<string> problems))
            {
                Console.WriteLine(machine.Name + ": no problems found.");
                return machine;
            }

            foreach (string problem in problems)
            {
                Console.WriteLine("- " + problem);
            }

            return null;
        }

        private static int ShowPayout(string path, int spins)
        {
            MachineDefinition machine = ReadMachine(path);
            if (machine == null)
            {
                return 1;
            }

            // Jackpots do not grow in step with the bet, so the lowest and the highest bet can pay back differently
            ShowPayoutOfBet(machine, spins, 0);
            ShowPayoutOfBet(machine, spins, machine.LineBets.Length - 1);
            return 0;
        }

        // Several separate runs show how much the result moves by luck alone
        private static void ShowPayoutOfBet(MachineDefinition machine, int spins, int lineBetIndex)
        {
            var reports = new PayoutReport[SimulationsAtOnce];
            System.Threading.Tasks.Parallel.For(0, reports.Length, run =>
            {
                reports[run] = PayoutSimulator.Run(machine, spins / reports.Length, (uint)(run + 1), lineBetIndex);
            });

            var total = new PayoutReport();
            double lowest = double.MaxValue;
            double highest = 0;
            foreach (PayoutReport report in reports)
            {
                lowest = Math.Min(lowest, report.ReturnPercent);
                highest = Math.Max(highest, report.ReturnPercent);
                total.PaidSpins += report.PaidSpins;
                total.FreeSpins += report.FreeSpins;
                total.WinningSpins += report.WinningSpins;
                total.Wagered += report.Wagered;
                total.Returned += report.Returned;
            }

            Console.WriteLine($"  line bet {machine.LineBets[lineBetIndex]}: pays back {total.ReturnPercent:F2}% (runs from {lowest:F2}% to {highest:F2}%), wins on {total.HitPercent:F1}% of spins, {total.FreeSpins} free spins");
        }

        private static int Record(string path, string outputPath)
        {
            MachineDefinition machine = ReadMachine(path);
            if (machine == null)
            {
                return 1;
            }

            TestSpinsData recording = SpinRecorder.Record(machine, Path.GetFileNameWithoutExtension(path));
            File.WriteAllText(outputPath, JsonSerializer.Serialize(recording, JsonFiles.Options) + "\n");
            Console.WriteLine($"  recorded {recording.spins.Length} spins");
            return 0;
        }
    }

    internal static class JsonFiles
    {
        public static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            IncludeFields = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };
    }
}
