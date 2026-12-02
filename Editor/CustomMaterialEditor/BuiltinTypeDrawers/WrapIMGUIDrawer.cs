#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public class WrapIMGUIDrawer: BuiltinTypeDrawer
    {
        private const float LockIconGutter = 27f;

        private readonly MaterialEditor _materialEditor;
        private string _label;

        public readonly UnityEvent<object, object> OnValueChanged = new UnityEvent<object, object>();


        public WrapIMGUIDrawer(MaterialEditor editor, MaterialProperty property, Type drawerType, string attrArgs)
        {
            _materialEditor = editor;
            string name1 = property.name;
            _label = property.displayName;

            MaterialPropertyDrawer decorator = Utils.CreateDrawer(drawerType, attrArgs);

            IMGUIContainer field = new IMGUIContainer(() =>
            {
                MaterialProperty live = MaterialEditor.GetMaterialProperty(editor.targets, name1);
                if (live == null)
                {
                    return;
                }

                editor.SetDefaultGUIWidths();
                float height = decorator.GetPropertyHeight(live, _label, editor);
                Rect rect = EditorGUILayout.GetControlRect(true, height, EditorStyles.layerMaskField);

                float oldLabelWidth = EditorGUIUtility.labelWidth;
                float oldFieldWidth = EditorGUIUtility.fieldWidth;
                decorator.OnGUI(rect, live, new GUIContent(_label), editor);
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
