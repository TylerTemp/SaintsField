using UnityEditor;
using UnityEngine;

namespace SaintsField.Samples.MaterialTest.Editor
{
    /// <summary>
    /// Minimal custom material drawer, used by `[SaintsMaterialTest]` in
    /// MaterialIntegerTest.shader.
    ///
    /// There is no attribute type to declare: Unity resolves a shader attribute by
    /// matching the bracket name against class names derived from MaterialPropertyDrawer
    /// (MaterialPropertyDrawer.cs:139-152). `[SaintsMaterialTest]` finds this class via
    /// the `&lt;Name&gt;Drawer` shape. The match is on Name only - namespace is ignored.
    /// </summary>
    public class SaintsMaterialTestDrawer : MaterialPropertyDrawer
    {
        public override void OnGUI(Rect position, MaterialProperty prop, string label, MaterialEditor editor)
        {
            EditorGUI.DrawRect(position, new Color(0.6f, 0.2f, 0.2f, 0.25f));
            EditorGUI.LabelField(position, label, $"{prop.floatValue}");
        }

        // default is EditorGUI.kSingleLineHeight; doubled so the drawer is
        // unmistakable in the inspector.
        public override float GetPropertyHeight(MaterialProperty prop, string label, MaterialEditor editor) => 36f;
    }
}
