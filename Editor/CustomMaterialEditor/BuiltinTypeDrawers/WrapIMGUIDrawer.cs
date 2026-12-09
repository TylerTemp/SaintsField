#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public class WrapIMGUIDrawer: BuiltinTypeDrawer
    {
        private const float LockIconGutter = 27f;

        private readonly string _displayName;

        private string _label;

        private string _labelXml;
        private bool _inHorizontalLayout;

        private readonly Label _labelElement;

        private int _probe;
        private bool _selfLabelled;
        private bool _selfBare;
        private bool _selfSplit;

        // public readonly UnityEvent<object, object> OnValueChanged = new UnityEvent<object, object>();


        public WrapIMGUIDrawer(SaintsMaterialEditor editor, MaterialProperty property, Type drawerType, string attrArgs)
        {
            string propName = property.name;
            _displayName = property.displayName;
            _label = property.displayName;

            MaterialPropertyDrawer decorator = Utils.CreateDrawer(drawerType, attrArgs);

            _labelElement = new Label
            {
                style =
                {
                    display = DisplayStyle.None,
                },
            };
            Add(_labelElement);

            IMGUIContainer field = new IMGUIContainer(() =>
            {
                MaterialProperty live = MaterialEditor.GetMaterialProperty(editor.targets, propName);
                if (live == null)
                {
                    return;
                }

                editor.SetDefaultGUIWidths();

                using(new ImGuiFoldoutStyleRichTextScoop())
                using(new ImGuiLabelStyleRichTextScoop())
                {
                    float height = decorator.GetPropertyHeight(live, _label, editor);
                    Rect rect = EditorGUILayout.GetControlRect(true, height, EditorStyles.layerMaskField);

                    float oldLabelWidth = EditorGUIUtility.labelWidth;
                    float oldFieldWidth = EditorGUIUtility.fieldWidth;

                    rect.xMin += LockIconGutter;
                    EditorGUIUtility.labelWidth -= LockIconGutter;

                    using(EditorGUI.ChangeCheckScope changed = new EditorGUI.ChangeCheckScope())
                    using(new ImGuiFoldoutStyleRichTextScoop())
                    using(new ImGuiLabelStyleRichTextScoop())
                    {
                        decorator.OnGUI(rect, live, new GUIContent(_label), editor);

                        if (changed.changed)
                        {
                            editor.SaintsPropertiesChanged();
                        }
                    }

                    EditorGUIUtility.labelWidth = oldLabelWidth;
                    EditorGUIUtility.fieldWidth = oldFieldWidth;
                }
            })
            {
                style =
                {
                    marginLeft = -9,
                    overflow = Overflow.Hidden,
                },
            };

            Add(field);
        }

        public override void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
        }

        public override void SetLabel(string xml)
        {
            _labelXml = xml;
            RefreshLabel();
        }

        public override void SetInHorizontalLayout(bool inHorizontalLayout)
        {
            _inHorizontalLayout = inHorizontalLayout;
            RefreshLabel();
        }

        private void RefreshLabel()
        {
            string xml = _labelXml;

            if (_inHorizontalLayout)
            {
                _label = "";
                SetRichLabel(_labelElement, xml ?? _displayName, _displayName);
                _labelElement.style.display = DisplayStyle.Flex;
                return;
            }

            _labelElement.style.display = DisplayStyle.None;
            _label = xml == null ? _displayName : Utils.XmlToUnityRichText(xml, _displayName);
        }
    }
}
#endif
