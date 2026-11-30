using System.Collections.Generic;
using UnityEditor;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public class FallbackIMGUIDrawer: BuiltinTypeDrawer
    {
        private readonly MaterialEditor _materialEditor;
        private MaterialProperty _property;
        private readonly string _name;
        private string _label;

        public readonly UnityEvent<object, object> OnValueChanged = new UnityEvent<object, object>();


        public FallbackIMGUIDrawer(MaterialEditor editor, MaterialProperty property)
        {
            _materialEditor = editor;
            _property = property;
            _name = property.name;
            _label = property.displayName;

            IMGUIContainer field = new IMGUIContainer(() =>
            {
                MaterialProperty live = MaterialEditor.GetMaterialProperty(editor.targets, _name);
                if (live == null)
                {
                    return;
                }

                editor.SetDefaultGUIWidths();
                EditorGUI.BeginChangeCheck();
                editor.ShaderProperty(live, _label);
                if (EditorGUI.EndChangeCheck())
                {
                    editor.PropertiesChanged();
                }
            });

            Add(field);
        }

        public override void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            // ignore
        }

        public override void SetLabel(string xml)
        {
            _label = xml;
        }
    }
}
