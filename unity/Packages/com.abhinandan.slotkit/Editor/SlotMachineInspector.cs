using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SlotKit.Editor
{
    /// <summary>Adds a check of the setup and a payout test below the normal fields of a Slot Machine.</summary>
    [CustomEditor(typeof(SlotMachine))]
    public sealed class SlotMachineInspector : UnityEditor.Editor
    {
        private const int PayoutSpins = 300000;
        private const uint PayoutSeed = 1;

        private List<string> problems = new List<string>();
        private string payoutResult = "";

        //--------- Unity Methods ------
        private void OnEnable()
        {
            CheckSetup();
        }
        //--------- Unity Methods ------

        public override void OnInspectorGUI()
        {
            EditorGUI.BeginChangeCheck();
            DrawDefaultInspector();
            if (EditorGUI.EndChangeCheck())
            {
                payoutResult = "";
                CheckSetup();
            }

            EditorGUILayout.Space();
            DrawProblems();
            DrawButtons();
        }

        private void DrawProblems()
        {
            if (problems.Count == 0)
            {
                EditorGUILayout.HelpBox("Everything is set up correctly.", MessageType.Info);
                return;
            }

            foreach (string problem in problems)
            {
                EditorGUILayout.HelpBox(problem, MessageType.Error);
            }
        }

        private void DrawButtons()
        {
            if (GUILayout.Button("Check Again"))
            {
                CheckSetup();
            }

            if (GUILayout.Button($"Measure Payout ({PayoutSpins:N0} spins)"))
            {
                MeasurePayout();
            }

            if (payoutResult.Length > 0)
            {
                EditorGUILayout.HelpBox(payoutResult, MessageType.None);
            }
        }

        private void CheckSetup()
        {
            problems = SetupChecker.FindProblems((SlotMachine)target);
        }

        private void MeasurePayout()
        {
            if (!MachineFile.TryRead(((SlotMachine)target).MachineFileAsset, out MachineDefinition machine, out _))
            {
                payoutResult = "Fix the machine file first.";
                return;
            }

            int highestBet = machine.LineBets.Length - 1;
            payoutResult = Describe(machine, 0) + "\n" + Describe(machine, highestBet)
                + "\nThe real value can be about one percent higher or lower.";
        }

        private static string Describe(MachineDefinition machine, int lineBetIndex)
        {
            PayoutReport report = PayoutSimulator.Run(machine, PayoutSpins, PayoutSeed, lineBetIndex);
            return $"Line bet {machine.LineBets[lineBetIndex]}: pays back {report.ReturnPercent:F1}% of all bets and wins on {report.HitPercent:F1}% of the spins.";
        }
    }
}
