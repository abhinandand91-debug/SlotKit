using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SlotKit.Tests
{
    /// <summary>Unity and Cocos both check the same recorded files, so they can never drift apart.</summary>
    public sealed class SharedResultTests
    {
        private const string DataFolder = "Packages/com.abhinandan.slotkit/Tests/Data/";
        private const string MachineFolder = "Packages/com.abhinandan.slotkit/Content/Machines/";
        private const long ExtraCredits = 10000000;
        private const int SpinsPerBet = 50;

#pragma warning disable 0649 // JsonUtility fills these fields
        [Serializable]
        private sealed class TestSpins
        {
            public uint seed;
            public TestSpin[] spins;
        }

        [Serializable]
        private sealed class TestSpin
        {
            public int[] stops;
            public bool isFreeSpin;
            public int lineWins;
            public long visibleWin;
            public long totalWin;
            public long balance;
            public int freeSpinsLeft;
            public long[] jackpots;
        }

        [Serializable]
        private sealed class BrokenMachines
        {
            public BrokenMachine[] cases;
        }

        [Serializable]
        private sealed class BrokenMachine
        {
            public string mistake;
            public string[] problems;
            public MachineData machine;
        }
#pragma warning restore 0649

        [TestCase("classic-3x3")]
        [TestCase("fruit-5x3")]
        [TestCase("fruit-5x3-bonus")]
        public void EveryRecordedSpinIsTheSame(string machineName)
        {
            var file = AssetDatabase.LoadAssetAtPath<TextAsset>(MachineFolder + machineName + ".json");
            Assert.IsTrue(MachineFile.TryRead(file, out MachineDefinition machine, out List<string> problems), string.Join("\n", problems));
            var recording = Load<TestSpins>(machineName);

            var session = new GameSession(machine);
            session.Wallet.Add(ExtraCredits);
            var random = new SeededRandom(recording.seed);
            var flow = new SpinFlow(session, new SpinEngine(machine, random));
            FreeSpinsFeature freeSpins = machine.FreeSpins != null ? new FreeSpinsFeature(machine) : null;
            JackpotFeature jackpot = machine.Jackpot != null ? new JackpotFeature(machine) : null;
            foreach (SlotFeature feature in new SlotFeature[] { freeSpins, jackpot, machine.PickBonus != null ? new PickBonusFeature(machine, random) : null })
            {
                if (feature != null)
                {
                    flow.Features.Add(feature);
                }
            }

            Assert.Greater(recording.spins.Length, 1000);
            for (int spinIndex = 0; spinIndex < recording.spins.Length; spinIndex++)
            {
                if (spinIndex % SpinsPerBet == 0)
                {
                    ChangeBet(session.Bet);
                }

                SpinContext context = flow.RequestSpin();
                flow.PayWin();
                TestSpin expected = recording.spins[spinIndex];
                string place = "spin " + spinIndex;
                CollectionAssert.AreEqual(expected.stops, context.Outcome.Stops, place);
                Assert.AreEqual(expected.isFreeSpin, context.IsFreeSpin, place);
                Assert.AreEqual(expected.lineWins, context.Outcome.LineWins.Count, place);
                Assert.AreEqual(expected.visibleWin, context.Outcome.VisibleWin, place);
                Assert.AreEqual(expected.totalWin, context.Outcome.TotalWin, place);
                Assert.AreEqual(expected.balance, session.Wallet.Balance, place);
                Assert.AreEqual(expected.freeSpinsLeft, freeSpins != null ? freeSpins.Remaining : 0, place);
                for (int tierIndex = 0; tierIndex < expected.jackpots.Length; tierIndex++)
                {
                    Assert.AreEqual(expected.jackpots[tierIndex], jackpot.ValueOfTier(tierIndex), place);
                }

                flow.Finish();
            }
        }

        [Test]
        public void EveryBrokenMachineIsExplained()
        {
            foreach (BrokenMachine broken in Load<BrokenMachines>("broken-machines").cases)
            {
                MachineReader.TryRead(broken.machine, out _, out List<string> problems);
                CollectionAssert.AreEqual(broken.problems, problems, broken.mistake);
            }
        }

        private static T Load<T>(string fileName)
        {
            return JsonUtility.FromJson<T>(AssetDatabase.LoadAssetAtPath<TextAsset>(DataFolder + fileName + ".json").text);
        }

        private static void ChangeBet(Bet bet)
        {
            if (bet.CanIncrease)
            {
                bet.Increase();
                return;
            }

            bet.Select(0);
        }
    }
}
