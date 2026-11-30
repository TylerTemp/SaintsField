using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public class ShaderIntDrawer: FieldRowLockableElement
    {
        private readonly MaterialEditor _materialEditor;
        private MaterialProperty _property;
        private readonly string _name;
        private readonly IntegerField _field;

        public readonly UnityEvent<object, object> OnValueChanged = new UnityEvent<object, object>();

        public ShaderIntDrawer(MaterialEditor editor, MaterialProperty property)
        {
            _materialEditor = editor;
            _property = property;
            _name = property.name;

            _field = new IntegerField(property.displayName)
            {
                value = property.intValue,
            };
            _field.RegisterValueChangedCallback(OnFieldChanged);

            Add(_field);

            SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
            LockButton.clicked += OnLockButtonClicked;
        }

        private void OnLockButtonClicked()
        {
            if(_property != null)
            {
                SetLockButton(Utils.ToggleLockedProperty(_materialEditor, _property));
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
            OnValueChanged.Invoke(evt.previousValue, newValue);
            _materialEditor.PropertiesChanged();
        }

        public override void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (!propsLookup.TryGetValue(_name, out _property))
            {
                return;
            }

            _field.SetValueWithoutNotify(_property.intValue);
            _field.showMixedValue = _property.hasMixedValue;

            SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
        }

        public override void SetLabel(string xml)
        {

        }
    }
}
