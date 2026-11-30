using UnityEditor;
using UnityEngine;

namespace SaintsField.Samples.MaterialTest.Editor
{
    /// <summary>
    /// Minimal custom material DECORATOR, used by `[SaintsMaterialNote(...)]` in
    /// MaterialIntegerTest.shader.
    ///
    /// Structurally identical to a drawer: same MaterialPropertyDrawer base, same two
    /// overrides. The ONLY thing making this a decorator is the class name ending in
    /// "Decorator" - see `isDecorator = klass.Name.EndsWith("Decorator")`
    /// (MaterialPropertyDrawer.cs:155). Rename this to ...Drawer and it would suppress
    /// the field instead of drawing above it.
    ///
    /// Consequences of being a decorator:
    ///  - many are allowed per property, drawn in declaration order
    ///  - it does NOT suppress the default field UI (only a drawer does)
    /// </summary>
    public class SaintsMaterialNoteDecorator : MaterialPropertyDrawer
    {
        private readonly string _note;

        // Shader attribute args are parsed as float-or-string only
        // (MaterialPropertyDrawer.cs:106-121), so a numeric arg arrives as float and
        // needs its own overload - exactly what MaterialHeaderDecorator does.
        public SaintsMaterialNoteDecorator(string note) => _note = note;
        public SaintsMaterialNoteDecorator(float noteAsNumber) => _note = noteAsNumber.ToString();

        // height is reserved for the decorator and subtracted from what the
        // field below receives: MaterialPropertyHandler.OnGUI
        public override float GetPropertyHeight(MaterialProperty prop, string label, MaterialEditor editor) => 20f;

        public override void OnGUI(Rect position, MaterialProperty prop, string label, MaterialEditor editor)
        {
            EditorGUI.DrawRect(position, new Color(0.2f, 0.4f, 0.2f, 0.25f));
            GUI.Label(EditorGUI.IndentedRect(position), $"[decorator] {_note}", EditorStyles.miniBoldLabel);
        }
    }
}
