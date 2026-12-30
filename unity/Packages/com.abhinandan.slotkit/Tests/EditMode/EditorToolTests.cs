using System.Collections.Generic;
using NUnit.Framework;
using SlotKit.Editor;
using UnityEditor;
using UnityEngine;

namespace SlotKit.Tests
{
    public sealed class EditorToolTests
    {
        private const string TestMachineName = "SlotKit Test Machine";

        private GameObject created;

        [TearDown]
        public void RemoveTestFiles()
        {
            if (created != null)
            {
                Object.DestroyImmediate(created);
            }

            AssetDatabase.DeleteAsset(MachineProject.ParentFolder + "/" + TestMachineName);
            if (AssetDatabase.IsValidFolder(MachineProject.ParentFolder) && AssetDatabase.FindAssets("", new[] { MachineProject.ParentFolder }).Length == 0)
            {
                AssetDatabase.DeleteAsset(MachineProject.ParentFolder);
            }
        }

        [Test]
        public void ANewMachineHasNoProblems([Values("classic-3x3", "fruit-5x3", "fruit-5x3-bonus")] string template, [Values] bool use3dReels)
        {
            SlotMachine machine = MachineProject.Create(TestMachineName, SampleContent.LoadMachineFile(template), use3dReels);
            created = machine.gameObject;
            CollectionAssert.IsEmpty(SetupChecker.FindProblems(machine));
            StringAssert.Contains($"\"name\": \"{TestMachineName}\"", machine.MachineFileAsset.text);
            Assert.IsNotNull(MachineProject.FindNameProblem(TestMachineName), "The same name must not be used twice");
        }

        [Test]
        public void TheCheckerNoticesAMissingAddOn()
        {
            SlotMachine machine = Build("fruit-5x3-bonus");
            Object.DestroyImmediate(machine.GetComponentInChildren<JackpotAddOn>().gameObject);
            List<string> problems = SetupChecker.FindProblems(machine);
            Assert.AreEqual(1, problems.Count);
            StringAssert.Contains("no Jackpot add-on", problems[0]);
        }

        [Test]
        public void TheCheckerNoticesMissingArtAndReels()
        {
            SlotMachine machine = Build("classic-3x3");
            machine.Setup(machine.MachineFileAsset, ScriptableObject.CreateInstance<SymbolArt>(), new ReelView[2]);
            string problems = string.Join("\n", machine.FindProblems());
            StringAssert.Contains("The machine file has 3 reels, but the Reels list has 2.", problems);
            StringAssert.Contains("no picture for the symbol \"seven\"", problems);
        }

        [Test]
        public void ABrokenFileIsExplained()
        {
            Assert.IsFalse(MachineFile.TryRead(new TextAsset("{ \"name\": "), out _, out List<string> problems));
            StringAssert.Contains("is not correct JSON", problems[0]);
        }

        [TestCase("")]
        [TestCase("a/b")]
        [TestCase("say \"hi\"")]
        public void BadNamesAreRefused(string badName)
        {
            Assert.IsNotNull(MachineProject.FindNameProblem(badName));
        }

        private SlotMachine Build(string machineFile)
        {
            SlotMachine machine = SlotMachineBuilder.Build(new SlotMachineRecipe
            {
                Name = TestMachineName,
                MachineFile = SampleContent.LoadMachineFile(machineFile),
                SymbolArt = AssetDatabase.LoadAssetAtPath<SymbolArt>(SampleContent.SymbolArtPath),
            });
            created = machine.gameObject;
            return machine;
        }
    }
}
