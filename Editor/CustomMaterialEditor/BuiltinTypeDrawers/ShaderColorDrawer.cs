using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public class ShaderColorDrawer: FieldRowLockableElement
    {
        private readonly MaterialEditor _materialEditor;
        private MaterialProperty _property;
        private readonly string _name;
        private readonly ColorField _field;

        public readonly UnityEvent<object, object> OnValueChanged = new UnityEvent<object, object>();

        public ShaderColorDrawer(MaterialEditor editor, MaterialProperty property)
        {
            _materialEditor = editor;
            _property = property;
            _name = property.name;

            _field = new ColorField(property.displayName)
            {
                value = property.colorValue,
                hdr = (property.propertyFlags & ShaderPropertyFlags.HDR) != 0,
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

        private void OnFieldChanged(ChangeEvent<Color> evt)
        {
            _property = MaterialEditor.GetMaterialProperty(_materialEditor.targets, _name);
            if (_property == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"Material Property {_name} is null, skip");
#endif
                return;
            }

            Color newValue = evt.newValue;
            if (newValue == _property.colorValue)
            {
                return;
            }

            _materialEditor.RegisterPropertyChangeUndo(_property.displayName);
            _property.colorValue = newValue;
            OnValueChanged.Invoke(evt.previousValue, newValue);
            _materialEditor.PropertiesChanged();
        }


        public override void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (!propsLookup.TryGetValue(_name, out _property))
            {
                return;
            }

            _field.SetValueWithoutNotify(_property.colorValue);
            _field.showMixedValue = _property.hasMixedValue;

            SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
        }

        public override void SetLabel(string xml)
        {

        }
    }
}
