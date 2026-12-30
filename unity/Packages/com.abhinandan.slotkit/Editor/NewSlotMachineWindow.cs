using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SlotKit.Editor
{
    /// <summary>The window behind Tools > SlotKit > New Slot Machine.</summary>
    public sealed class NewSlotMachineWindow : EditorWindow
    {
        private static readonly string[] ReelChoices = { "Flat (2D)", "Turning drums (3D)" };

        private string machineName = "My Slot";
        private List<TextAsset> templates = new List<TextAsset>();
        private string[] templateNames = new string[0];
        private int templateIndex;
        private int reelChoice;

        [MenuItem("Tools/SlotKit/New Slot Machine...")]
        public static void Open()
        {
            GetWindow<NewSlotMachineWindow>(true, "New Slot Machine").minSize = new Vector2(420f, 190f);
        }

        //--------- Unity Methods ------
        private void OnEnable()
        {
            LoadTemplates();
        }

        private void OnGUI()
        {
            DrawChoices();
            DrawCreateButton();
        }
        //--------- Unity Methods ------

        private void LoadTemplates()
        {
            templates = SampleContent.LoadMachineFiles();
            templateNames = new string[templates.Count];
            for (int fileIndex = 0; fileIndex < templates.Count; fileIndex++)
            {
                templateNames[fileIndex] = templates[fileIndex].name;
            }
        }

        private void DrawChoices()
        {
            EditorGUILayout.Space();
            machineName = EditorGUILayout.TextField("Name", machineName);
            templateIndex = EditorGUILayout.Popup("Start From", templateIndex, templateNames);
            reelChoice = EditorGUILayout.Popup("Reels", reelChoice, ReelChoices);
            EditorGUILayout.Space();
        }

        private void DrawCreateButton()
        {
            string nameProblem = MachineProject.FindNameProblem(machineName);
            EditorGUILayout.HelpBox(nameProblem ?? $"Creates {MachineProject.ParentFolder}/{machineName} and puts the machine in the open scene.", nameProblem == null ? MessageType.Info : MessageType.Warning);
            using (new EditorGUI.DisabledScope(nameProblem != null || templates.Count == 0))
            {
                if (GUILayout.Button("Create", GUILayout.Height(32f)))
                {
                    CreateMachine();
                }
            }
        }

        private void CreateMachine()
        {
            SlotMachine machine = MachineProject.Create(machineName, templates[templateIndex], reelChoice == 1);
            Undo.RegisterCreatedObjectUndo(machine.gameObject, "New Slot Machine");
            Selection.activeGameObject = machine.gameObject;
            Close();
        }
    }
}
