#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public class FallbackIMGUIDrawer: BuiltinTypeDrawer
    {
        private const float LockIconGutter = 27f;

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

                float oldLabelWidth = EditorGUIUtility.labelWidth;
                float oldFieldWidth = EditorGUIUtility.fieldWidth;

                float height = editor.GetPropertyHeight(live, _label);
                Rect rect = EditorGUILayout.GetControlRect(true, height, EditorStyles.layerMaskField);
                rect.xMin += LockIconGutter;
                EditorGUIUtility.labelWidth -= LockIconGutter;

                EditorGUI.BeginChangeCheck();
                editor.ShaderProperty(rect, live, _label);
                if (EditorGUI.EndChangeCheck())
                {
                    editor.PropertiesChanged();
                }

                EditorGUIUtility.labelWidth = oldLabelWidth;
                EditorGUIUtility.fieldWidth = oldFieldWidth;
            });

            Add(field);

            style.marginLeft = -9;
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
#endif
