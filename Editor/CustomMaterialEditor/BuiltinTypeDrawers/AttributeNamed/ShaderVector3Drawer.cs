#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers.AttributeNamed
{
    [SaintsMaterial("Vector3")]
    public class ShaderVector3Drawer: BuiltinTypeDrawer
    {
        private readonly SaintsMaterialEditor _materialEditor;
        private MaterialProperty _property;
        private readonly string _name;
        private readonly string _displayName;
        private readonly Vector3Field _field;

        private readonly FieldRowLockableElement _lock;
        // public readonly UnityEvent<object, object> OnValueChanged = new UnityEvent<object, object>();

        public ShaderVector3Drawer(Init init)
        {
            _materialEditor = init.Editor;
            _property = init.Prop;
            MaterialProperty property = init.Prop;
            _name = property.name;
            _displayName = property.displayName;

            _field = new Vector3Field(property.displayName)
            {
                value = property.vectorValue,
                style =
                {
                    marginRight = 0,
                    flexGrow = 1,
                },
            };
            SetCompositeFieldHorizontal(_field, false);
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

        private void OnFieldChanged(ChangeEvent<Vector3> evt)
        {
            _property = MaterialEditor.GetMaterialProperty(_materialEditor.targets, _name);
            if (_property == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"Material Property {_name} is null, skip");
#endif
                return;
            }

            Vector4 newValue = new Vector4(evt.newValue.x, evt.newValue.y, evt.newValue.z, 0f);
            if (newValue == _property.vectorValue)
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

            _field.SetValueWithoutNotify(_property.vectorValue);
            _field.showMixedValue = _property.hasMixedValue;

            _lock.SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
        }

        public override void SetLabel(string xml)
        {
            SetRichLabel(_field.labelElement, xml, _displayName);
        }

        public override void SetInHorizontalLayout(bool inHorizontalLayout)
        {
            SetCompositeFieldHorizontal(_field, inHorizontalLayout);
        }
    }
}
#endif
