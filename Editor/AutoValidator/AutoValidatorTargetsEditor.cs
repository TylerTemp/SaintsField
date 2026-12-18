using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.AutoValidator
{
    [CustomEditor(typeof(AutoValidatorTargets))]
    public class AutoValidatorTargetsEditor: SaintsEditor
    {
        public override VisualElement CreateInspectorGUI()
        {
            EditorShowMonoScript = false;
            VisualElement root = new VisualElement();

            root.Add(base.CreateInspectorGUI());  // fill the default fields

            root.Add(new AutoValidatorTargetsElement((AutoValidatorTargets) target));

            return root;
        }
    }
}
