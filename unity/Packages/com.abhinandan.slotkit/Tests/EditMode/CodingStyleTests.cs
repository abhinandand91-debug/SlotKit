using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace SlotKit.Tests
{
    /// <summary>Keeps the code easy to read: every file follows the same simple rules.</summary>
    public sealed class CodingStyleTests
    {
        private const string PackageFolder = "Packages/com.abhinandan.slotkit";
        private const int MaximumFileLines = 330;

        private static readonly (string Rule, Regex Pattern)[] ForbiddenPatterns =
        {
            ("Put { on its own line", new Regex(@"^\s*(if|else|for|foreach|while|switch|using)\b.*\)\s*\{\s*$")),
            ("Use { } after if, for and while", new Regex(@"^\s*(if|for|foreach|while)\s*\(.*\)\s*[^\s{&|)].*;\s*$")),
            ("Write one statement per line", new Regex(@"^(?!\s*for\b|.*\{ get)[^""/]*;\s*[a-zA-Z_].*;\s*$")),
            ("Use a name instead of one letter", new Regex(@"\b(int|var|float|string|long)\s+[a-z]\s*[=;,)]")),
            ("Give Unity methods a normal body", new Regex(@"void (Awake|Start|Update|LateUpdate|OnEnable|OnDisable|OnDestroy)\(\)\s*=>")),
        };

        [Test]
        public void EveryFileFollowsTheRules()
        {
            var mistakes = new List<string>();
            string[] files = Directory.GetFiles(PackageFolder, "*.cs", SearchOption.AllDirectories);
            Assert.Greater(files.Length, 40);
            foreach (string file in files)
            {
                if (!file.EndsWith("CodingStyleTests.cs"))
                {
                    CheckFile(file, mistakes);
                }
            }

            CollectionAssert.IsEmpty(mistakes);
        }

        private static void CheckFile(string file, List<string> mistakes)
        {
            string[] lines = File.ReadAllLines(file);
            if (lines.Length > MaximumFileLines && !file.Contains("Tests"))
            {
                mistakes.Add($"{file}: {lines.Length} lines. Split it into smaller classes");
            }

            for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
            {
                foreach ((string rule, Regex pattern) in ForbiddenPatterns)
                {
                    if (pattern.IsMatch(lines[lineIndex]))
                    {
                        mistakes.Add($"{file}:{lineIndex + 1}: {rule}");
                    }
                }
            }
        }
    }
}
