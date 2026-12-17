using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SaintsField.Editor.AutoRunner;
using SaintsField.Playa;
using SaintsField.Utils;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.AutoValidator
{
    public class AutoValidatorMenu: SaintsEditorWindow
    {
        [MenuItem(RuntimeUtil.MenuRoot + "Auto Validator...")]
        public static void OpenWindow()
        {
            EditorWindow window = GetWindow<AutoValidatorMenu>(false, "SaintsField Auto Validator");
            window.Show();
        }

        [LayoutStart("Dropdown", ELayout.Horizontal)]
        [
            Dropdown(nameof(ShowDropdown)),
            OnValueChanged(nameof(TargetChanged)),
            NoLabel,
            // FieldBelowSeparator,
        ]
        public AutoValidatorTargets inspectTarget;

        [Button("Save"), ShowIf(nameof(EditorInlineInspectNoFile))]
        // ReSharper disable once UnusedMember.Local
        private void SaveToProject()
        {
            string defaultPath;
            AutoValidatorTargets existSo = GetAllSo().FirstOrDefault();
            if (existSo)
            {
                defaultPath = Path.GetDirectoryName(AssetDatabase.GetAssetPath(existSo));
            }
            else
            {
                defaultPath = Directory.Exists("Assets/Editor Default Resources")
                    ? "Assets/Editor Default Resources"
                    : "Assets";
            }

            string path = EditorUtility.SaveFilePanelInProject("Save Auto Runner", "AutoRunner", "asset", "Save Auto Runner", defaultPath);
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            AssetDatabase.CreateAsset(editorInlineInspect, path);
            AssetDatabase.SaveAssets();
            inspectTarget = editorInlineInspect = AssetDatabase.LoadAssetAtPath<AutoValidatorTargets>(path);
            EditorRefreshTarget();
        }

        [LayoutEnd]

        private bool EditorInlineInspectNoFile()
        {
            // Debug.Log(inspectTarget);

            // ReSharper disable once ConvertIfStatementToReturnStatement
            if (!editorInlineInspect)
            {
                return true;
            }

            // Debug.Log(string.IsNullOrEmpty(AssetDatabase.GetAssetPath(inspectTarget)));

            return string.IsNullOrEmpty(AssetDatabase.GetAssetPath(editorInlineInspect));
        }

        [WindowInlineEditor(typeof(AutoValidatorTargetsEditor))]
        public AutoValidatorTargets editorInlineInspect;

        private Dropdown<AutoValidatorTargets> ShowDropdown()
        {
            Dropdown<AutoValidatorTargets> down = new Dropdown<AutoValidatorTargets>();

            down.Add("New...", null);

            AutoValidatorTargets[] allSo = GetAllSo().ToArray();

            // ReSharper disable once InvertIf
            if(allSo.Length > 0)
            {
                down.AddSeparator();

                foreach (AutoValidatorTargets scriptableObject in allSo)
                {
                    down.Add(scriptableObject.name, scriptableObject);
                }
            }

            return down;
        }

        private static IEnumerable<AutoValidatorTargets> GetAllSo()
        {
            string[] guids = AssetDatabase.FindAssets($"t:{nameof(AutoValidatorTargets)}");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                AutoValidatorTargets autoRunner = AssetDatabase.LoadAssetAtPath<AutoValidatorTargets>(path);
                if(autoRunner != null)
                {
                    yield return autoRunner;
                }
            }
        }

        private void TargetChanged(AutoValidatorTargets so)
        {
            // Debug.Log($"changed to {so}");
            editorInlineInspect = so? so: CreateInstance<AutoValidatorTargets>();
            editorInlineInspect.hideFlags &= ~HideFlags.HideAndDontSave;
            titleContent = new GUIContent(!so? "Pick or Create Auto Runner": $"Auto Runner: {so.name}");
            EditorRefreshTarget();
        }

        public override Type EditorDrawerType => typeof(AutoRunnerEditor);

        public override void OnEditorEnable()
        {
            if (editorInlineInspect)
            {
                editorInlineInspect.hideFlags &= ~HideFlags.HideAndDontSave;
                return;
            }

            AutoValidatorTargets first = GetAllSo().FirstOrDefault(each => each);
            if (!first)
            {
                TargetChanged(null);
            }
            else
            {
                inspectTarget = editorInlineInspect = first;
            }

            EditorRefreshTarget();
        }
    }
}
