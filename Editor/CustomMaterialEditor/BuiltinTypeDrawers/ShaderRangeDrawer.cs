#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public class ShaderRangeDrawer: BuiltinTypeDrawer
    {
        private readonly SaintsMaterialEditor _materialEditor;
        private MaterialProperty _property;
        private readonly string _name;
        private readonly string _displayName;
        private readonly Slider _field;

        private readonly FieldRowLockableElement _lock;
        // public readonly UnityEvent<object, object> OnValueChanged = new UnityEvent<object, object>();

        public ShaderRangeDrawer(Init init)
        {
            _materialEditor = init.Editor;
            _property = init.Prop;
            MaterialProperty property = init.Prop;
            _name = property.name;
            _displayName = property.displayName;

            _field = new Slider(property.displayName, property.rangeLimits.x, property.rangeLimits.y)
            {
                value = property.floatValue,
                showInputField = true,
                style =
                {
                    marginRight = 0,
                    flexGrow = 1,
                },
            };
            SetSimpleFieldHorizontal(_field, false);
            _field.RegisterValueChangedCallback(OnFieldChanged);

            style.flexDirection = FlexDirection.Row;

            _lock = new FieldRowLockableElement();
            Add(_lock);
            Add(_field);

            _lock.SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
            _lock.LockButton.clicked += OnLockButtonClicked;
        }

        private void OnLockButtonClicked()
        {
            if(_property != null)
            {
                _lock.SetLockButton(Utils.ToggleLockedProperty(_materialEditor, _property));
            }
        }

        private void OnFieldChanged(ChangeEvent<float> evt)
        {
            _property = MaterialEditor.GetMaterialProperty(_materialEditor.targets, _name);
            if (_property == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"Material Property {_name} is null, skip");
#endif
                return;
            }

            float newValue = evt.newValue;
            // ReSharper disable once CompareOfFloatsByEqualityOperator
            if (newValue == _property.floatValue)
            {
                return;
            }

            _materialEditor.RegisterPropertyChangeUndo(_property.displayName);
            _property.floatValue = newValue;
            // OnValueChanged.Invoke(evt.previousValue, newValue);
            _materialEditor.SaintsPropertiesChanged();
        }


        public override void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (!propsLookup.TryGetValue(_name, out _property))
            {
                return;
            }

            _field.lowValue = _property.rangeLimits.x;
            _field.highValue = _property.rangeLimits.y;
            _field.SetValueWithoutNotify(_property.floatValue);
            _field.showMixedValue = _property.hasMixedValue;

            _lock.SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
        }

        public override void SetLabel(string xml)
        {
            SetRichLabel(_field.labelElement, xml, _displayName);
        }

        public override void SetInHorizontalLayout(bool inHorizontalLayout)
        {
            SetSimpleFieldHorizontal(_field, inHorizontalLayout);
        }
    }
}
#endif
