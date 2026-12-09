#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public class ShaderIntDrawer: BuiltinTypeDrawer
    {
        private readonly SaintsMaterialEditor _materialEditor;
        private MaterialProperty _property;
        private readonly string _name;
        private readonly string _displayName;
        private readonly IntegerField _field;

        private readonly FieldRowLockableElement _lock;
        // public readonly UnityEvent<object, object> OnValueChanged = new UnityEvent<object, object>();

        public ShaderIntDrawer(Init init)
        {
            _materialEditor = init.Editor;
            _property = init.Prop;
            MaterialProperty property = init.Prop;
            _name = property.name;
            _displayName = property.displayName;

            _field = new IntegerField(property.displayName)
            {
                value = property.intValue,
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

        private void OnFieldChanged(ChangeEvent<int> evt)
        {
            _property = MaterialEditor.GetMaterialProperty(_materialEditor.targets, _name);
            if (_property == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"Material Property {_name} is null, skip");
#endif
                return;
            }

            int newValue = evt.newValue;
            if (newValue == _property.intValue)
            {
                return;
            }

            _materialEditor.RegisterPropertyChangeUndo(_property.displayName);
            _property.intValue = newValue;
            // OnValueChanged.Invoke(evt.previousValue, newValue);
            _materialEditor.SaintsPropertiesChanged();
        }

        public override void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (!propsLookup.TryGetValue(_name, out _property))
            {
                return;
            }

            _field.SetValueWithoutNotify(_property.intValue);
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
