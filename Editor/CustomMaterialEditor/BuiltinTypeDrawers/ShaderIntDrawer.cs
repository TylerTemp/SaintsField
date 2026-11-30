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
        }

        private void OnFieldChanged(ChangeEvent<int> evt)
        {
            MaterialProperty property = MaterialEditor.GetMaterialProperty(_materialEditor.targets, _name);
            if (property == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"Material Property {_name} is null, skip");
#endif
                return;
            }

            _property = property;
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

        public void UpdateMixedValueContent(bool showMixedValue)
        {
            _field.showMixedValue = showMixedValue;
        }


        public override void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (!propsLookup.TryGetValue(_name, out _property))
            {
                return;
            }

            _field.SetValueWithoutNotify(_property.intValue);
            _field.showMixedValue = _property.hasMixedValue;
        }

        public override void SetLabel(string xml)
        {

        }
    }
}
