using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace SlotKit.Editor
{
    /// <summary>Creates the files of a new slot machine: a copy of a sample machine file and its own Symbol Art.</summary>
    public static class MachineProject
    {
        public const string ParentFolder = "Assets/SlotMachines";

        /// <summary>Why this name cannot be used, or null when it can.</summary>
        public static string FindNameProblem(string machineName)
        {
            if (string.IsNullOrWhiteSpace(machineName))
            {
                return "Give your machine a name.";
            }

            if (machineName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || machineName.Contains("\"") || machineName.Contains("\\"))
            {
                return "Use only letters, numbers and spaces in the name.";
            }

            return AssetDatabase.IsValidFolder(FolderOf(machineName)) ? $"{FolderOf(machineName)} already exists. Choose another name." : null;
        }

        /// <summary>Creates the files and puts the finished machine in the open scene.</summary>
        public static SlotMachine Create(string machineName, TextAsset template, bool use3dReels)
        {
            string nameProblem = FindNameProblem(machineName);
            if (nameProblem != null)
            {
                throw new System.ArgumentException(nameProblem);
            }

            string folder = FolderOf(machineName);
            Directory.CreateDirectory(folder);
            string machinePath = $"{folder}/{machineName}.json";
            File.WriteAllText(machinePath, SetName(template.text, machineName));
            AssetDatabase.Refresh();

            string artPath = $"{folder}/{machineName} Art.asset";
            AssetDatabase.CopyAsset(SampleContent.SymbolArtPath, artPath);

            return SlotMachineBuilder.Build(new SlotMachineRecipe
            {
                Name = machineName,
                MachineFile = AssetDatabase.LoadAssetAtPath<TextAsset>(machinePath),
                SymbolArt = AssetDatabase.LoadAssetAtPath<SymbolArt>(artPath),
                Use3dReels = use3dReels,
            });
        }

        private static string FolderOf(string machineName)
        {
            return ParentFolder + "/" + machineName;
        }

        // The first "name" in a machine file is the name of the machine
        private static string SetName(string json, string machineName)
        {
            var namePattern = new Regex("\"name\": \"[^\"]*\"");
            return namePattern.Replace(json, "\"name\": \"" + machineName.Replace("$", "$$") + "\"", 1);
        }
    }
}
