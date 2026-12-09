#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using SaintsField.Editor.Drawers.MinMaxSliderDrawer;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers.AttributeNamed
{
    [SaintsMaterial("MinMaxSlider")]
    // ReSharper disable once UnusedType.Global
    public class ShaderMinMaxSliderDrawer: BuiltinTypeDrawer
    {
        private readonly SaintsMaterialEditor _materialEditor;
        private MaterialProperty _property;
        private readonly string _name;
        private readonly string _displayName;

        private readonly MinMaxSliderFieldFloat _field;
        private readonly FieldRowLockableElement _lock;
        private readonly HelpBox _helpBox;

        private readonly string _staticError;
        private readonly ShaderNumberSpec _minBound;
        private readonly ShaderNumberSpec _maxBound;

        // public readonly UnityEvent<Vector2, Vector2> OnValueChanged = new UnityEvent<Vector2, Vector2>();

        public ShaderMinMaxSliderDrawer(Init init)
        {
            _materialEditor = init.Editor;
            _property = init.Prop;
            MaterialProperty property = init.Prop;
            _name = property.name;
            _displayName = property.displayName;

            _helpBox = new HelpBox("", HelpBoxMessageType.Error)
            {
                style =
                {
                    display = DisplayStyle.None,
                },
            };

            if (property.propertyType != ShaderPropertyType.Vector)
            {
                _staticError = $"[MinMaxSlider] only supports Vector property, got {property.propertyType}";
                UIToolkitUtils.SetHelpBox(_helpBox, _staticError);
                Add(_helpBox);
                return;
            }

            List<string> args = ShaderAttributeArgs.Parse(init.AttrArgs);
            if (args.Count != 2 || string.IsNullOrEmpty(args[0]) || string.IsNullOrEmpty(args[1]))
            {
                _staticError = "[MinMaxSlider] requires exactly 2 arguments: [MinMaxSlider(min, max)]";
                UIToolkitUtils.SetHelpBox(_helpBox, _staticError);
                Add(_helpBox);
                return;
            }

            _minBound = ShaderNumberSpec.Parse(args[0]);
            _maxBound = ShaderNumberSpec.Parse(args[1]);

            _field = new MinMaxSliderFieldFloat(property.displayName, null)
            {
                style =
                {
                    marginRight = 0,
                    flexGrow = 1,
                },
            };
            SetSimpleFieldHorizontal(_field, false);
            _field.MinMaxSliderElementFloat.BindHelpBox(_helpBox);
            _field.RegisterValueChangedCallback(OnFieldChanged);

            _lock = new FieldRowLockableElement();

            VisualElement row = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                },
            };
            row.Add(_lock);
            row.Add(_field);

            Add(row);
            Add(_helpBox);

            _lock.SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
            _lock.LockButton.clicked += OnLockButtonClicked;
        }

        private void OnLockButtonClicked()
        {
            if (_property != null)
            {
                _lock.SetLockButton(Utils.ToggleLockedProperty(_materialEditor, _property));
            }
        }

        private void OnFieldChanged(ChangeEvent<Vector2> evt)
        {
            _property = MaterialEditor.GetMaterialProperty(_materialEditor.targets, _name);
            if (_property == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"Material Property {_name} is null, skip");
#endif
                return;
            }

            Vector4 original = _property.vectorValue;
            Vector4 newValue = new Vector4(evt.newValue.x, evt.newValue.y, original.z, original.w);
            if (newValue == original && !_property.hasMixedValue)
            {
                return;
            }

            _materialEditor.RegisterPropertyChangeUndo(_property.displayName);
            _property.vectorValue = newValue;
            // OnValueChanged.Invoke(evt.previousValue, evt.newValue);
            _materialEditor.SaintsPropertiesChanged();
        }

        public override void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (!propsLookup.TryGetValue(_name, out _property))
            {
                return;
            }

            _lock?.SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));

            if (!string.IsNullOrEmpty(_staticError) || _field == null)
            {
                return;
            }

            (bool minOk, float minValue, string minError) = _minBound.Resolve(propsLookup);
            if (!minOk)
            {
                UIToolkitUtils.SetHelpBox(_helpBox, minError);
                return;
            }

            (bool maxOk, float maxValue, string maxError) = _maxBound.Resolve(propsLookup);
            if (!maxOk)
            {
                UIToolkitUtils.SetHelpBox(_helpBox, maxError);
                return;
            }

            if (minValue > maxValue)
            {
                UIToolkitUtils.SetHelpBox(_helpBox, $"min {minValue} should not be greater than max {maxValue}");
                return;
            }

            UIToolkitUtils.SetHelpBox(_helpBox, "");
            _field.MinMaxSliderElementFloat.SetConfig(minValue, maxValue, 0f);
            Vector4 vec = _property.vectorValue;
            _field.SetValueWithoutNotify(new Vector2(vec.x, vec.y));
            _field.showMixedValue = _property.hasMixedValue;
        }

        public override void SetLabel(string xml)
        {
            if (_field != null)
            {
                SetRichLabel(_field.labelElement, xml, _displayName);
            }
        }

        public override void SetInHorizontalLayout(bool inHorizontalLayout)
        {
            if (_field != null)
            {
                SetSimpleFieldHorizontal(_field, inHorizontalLayout);
            }
        }
    }
}
#endif
