using System.Collections.Generic;
using System.IO;
using SlotKit.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SlotKit.Demo
{
    // For the makers of SlotKit: creates the ready-made prefabs and the demo scenes again from the shared files
    public static class ContentMaker
    {
        private const string SceneFolder = "Assets/Demo/Scenes";

        [MenuItem("Tools/SlotKit/For Maintainers/Make Prefabs and Demo Scenes")]
        public static void MakeEverything()
        {
            SetUpSprites();
            SymbolArt art = MakeSymbolArt();
            var scenes = new List<EditorBuildSettingsScene>
            {
                MakeMachine("Classic 3x3", "classic-3x3", art, false),
                MakeMachine("Fruit 5x3", "fruit-5x3", art, false),
                MakeMachine("Fruit 5x3 Bonus", "fruit-5x3-bonus", art, false),
                MakeMachine("Fruit 5x3 Bonus 3D", "fruit-5x3-bonus", art, true),
            };
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("[SlotKit] Prefabs and demo scenes are ready.");
        }

        private static void SetUpSprites()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { SampleContent.Folder + "/Art" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.spriteBorder = BorderOf(Path.GetFileNameWithoutExtension(path));

                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
        }

        // The border keeps its size when the picture is stretched
        private static Vector4 BorderOf(string spriteName)
        {
            switch (spriteName)
            {
                case "panel":
                case "button":
                    return Vector4.one * 32f;
                case "reel":
                    return new Vector4(12f, 0f, 12f, 0f);
                default:
                    return Vector4.zero;
            }
        }

        private static SymbolArt MakeSymbolArt()
        {
            var pictures = new List<SymbolPicture>();
            foreach (string guid in AssetDatabase.FindAssets("t:Sprite", new[] { SampleContent.Folder + "/Art/symbols" }))
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guid));
                pictures.Add(new SymbolPicture { symbolId = sprite.name, sprite = sprite });
            }

            var art = AssetDatabase.LoadAssetAtPath<SymbolArt>(SampleContent.SymbolArtPath);
            if (art == null)
            {
                art = ScriptableObject.CreateInstance<SymbolArt>();
                AssetDatabase.CreateAsset(art, SampleContent.SymbolArtPath);
            }

            art.SetPictures(pictures.ToArray());
            EditorUtility.SetDirty(art);
            return art;
        }

        private static EditorBuildSettingsScene MakeMachine(string name, string machineFile, SymbolArt art, bool use3dReels)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            SlotMachine machine = SlotMachineBuilder.Build(new SlotMachineRecipe
            {
                Name = name,
                MachineFile = SampleContent.LoadMachineFile(machineFile),
                SymbolArt = art,
                Use3dReels = use3dReels,
            });
            PrefabUtility.SaveAsPrefabAssetAndConnect(machine.gameObject, $"{SampleContent.Folder}/Prefabs/{name}.prefab", InteractionMode.AutomatedAction);

            string scenePath = $"{SceneFolder}/{name}.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            return new EditorBuildSettingsScene(scenePath, true);
        }
    }
}
