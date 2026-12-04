#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using SaintsField.Editor.Utils;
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
        private readonly string _displayName;

        private string _label;

        private string _labelXml;
        private bool _inHorizontalLayout;

        private readonly Label _labelElement;

        public readonly UnityEvent<object, object> OnValueChanged = new UnityEvent<object, object>();


        public FallbackIMGUIDrawer(Init init)
        {
            MaterialEditor editor = init.Editor;
            MaterialProperty property = init.Prop;
            _materialEditor = editor;
            _property = property;
            _name = property.name;
            _displayName = property.displayName;
            _label = property.displayName;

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
                MaterialProperty live = MaterialEditor.GetMaterialProperty(editor.targets, _name);
                if (live == null)
                {
                    return;
                }

                editor.SetDefaultGUIWidths();

                using(new ImGuiFoldoutStyleRichTextScoop())
                using(new ImGuiLabelStyleRichTextScoop())
                {
                    float oldLabelWidth = EditorGUIUtility.labelWidth;
                    float oldFieldWidth = EditorGUIUtility.fieldWidth;

                    float height = editor.GetPropertyHeight(live, _label);
                    Rect rect = EditorGUILayout.GetControlRect(true, height, EditorStyles.layerMaskField);
                    rect.xMin += LockIconGutter;
                    EditorGUIUtility.labelWidth -= LockIconGutter;

                    using(EditorGUI.ChangeCheckScope changed = new EditorGUI.ChangeCheckScope())
                    using(new ImGuiFoldoutStyleRichTextScoop())
                    using(new ImGuiLabelStyleRichTextScoop())
                    {
                        editor.ShaderProperty(rect, live, _label);
                        if (changed.changed)
                        {
                            editor.PropertiesChanged();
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
