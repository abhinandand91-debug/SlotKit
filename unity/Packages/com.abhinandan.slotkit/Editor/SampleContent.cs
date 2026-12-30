using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SlotKit.Editor
{
    /// <summary>Finds the machine files, pictures and sounds that come with SlotKit.</summary>
    public static class SampleContent
    {
        public const string Folder = "Packages/com.abhinandan.slotkit/Content";
        public const string SymbolArtPath = Folder + "/Art/FruitSymbolArt.asset";

        public static List<TextAsset> LoadMachineFiles()
        {
            var files = new List<TextAsset>();
            foreach (string guid in AssetDatabase.FindAssets("t:TextAsset", new[] { Folder + "/Machines" }))
            {
                files.Add(AssetDatabase.LoadAssetAtPath<TextAsset>(AssetDatabase.GUIDToAssetPath(guid)));
            }

            return files;
        }

        public static TextAsset LoadMachineFile(string fileName)
        {
            return Load<TextAsset>("Machines/" + fileName + ".json");
        }

        public static Sprite LoadUiSprite(string spriteName)
        {
            return Load<Sprite>("Art/ui/" + spriteName + ".png");
        }

        public static AudioClip LoadSound(string soundName)
        {
            return Load<AudioClip>("Sounds/" + soundName + ".wav");
        }

        private static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(Folder + "/" + path);
            if (asset == null)
            {
                throw new FileNotFoundException("SlotKit is missing a file: " + path);
            }

            return asset;
        }
    }
}
