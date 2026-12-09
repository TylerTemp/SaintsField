#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using SaintsField.Editor.UIToolkitElements.PreviewObjElement;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public class ShaderTextureDrawer: BuiltinTypeDrawer
    {
        private readonly SaintsMaterialEditor _materialEditor;
        private MaterialProperty _property;
        private readonly string _name;
        private readonly string _displayName;
        private readonly PreviewUnityObjectElement _field;
        private readonly Label _label;

        private readonly FieldRowLockableElement _textureLock;
        private readonly FieldRowLockableElement _scaleOffsetLock;

        private readonly Vector2Field _tilingField;
        private readonly Vector2Field _offsetField;

        private readonly VisualElement _normalFixContainer;
        private readonly bool _hintIfNormal;
        private bool _normalFixShown;

        // public readonly UnityEvent<ShaderTextureChanged, ShaderTextureChanged> OnValueChanged = new UnityEvent<ShaderTextureChanged, ShaderTextureChanged>();

        public ShaderTextureDrawer(Init init)
        {
            _materialEditor = init.Editor;
            _property = init.Prop;
            MaterialProperty property = init.Prop;
            _name = property.name;
            _displayName = property.displayName;

            _hintIfNormal = (property.propertyFlags & ShaderPropertyFlags.Normal) != 0;

            #region tree

            VisualTreeAsset tree = SaintsField.Editor.Utils.Util.LoadResource<VisualTreeAsset>(
                "UIToolkit/ShaderTextureField/ShaderTextureField.uxml");
            // VisualElement root = tree.CloneTree();
            // Add(root);
            tree.CloneTree(this);

            _textureLock = this.Q<FieldRowLockableElement>("texture-lock");
            _scaleOffsetLock = this.Q<FieldRowLockableElement>("scale-offset-lock");

            _label = this.Q<Label>("property-label");
            _label.text = property.displayName;

            _field = this.Q<PreviewUnityObjectElement>("preview");
            _field.type = GetTextureType(property.textureDimension);
            _field.SetValueWithoutNotify(property.textureValue);
            _field.RegisterValueChangedCallback(OnFieldChanged);

            #endregion

            #region tiling/offset

            Vector4 scaleOffset = property.textureScaleAndOffset;

            VisualElement scaleOffsetContainer = this.Q<VisualElement>("scale-offset-container");
            scaleOffsetContainer.style.display = (property.propertyFlags & ShaderPropertyFlags.NoScaleOffset) != 0
                ? DisplayStyle.None
                : DisplayStyle.Flex;

            _tilingField = this.Q<Vector2Field>("tiling-field");
            SetCompositeFieldHorizontal(_tilingField, false);
            _tilingField.SetValueWithoutNotify(new Vector2(scaleOffset.x, scaleOffset.y));
            _tilingField.RegisterValueChangedCallback(OnTilingChanged);

            _offsetField = this.Q<Vector2Field>("offset-field");
            SetCompositeFieldHorizontal(_offsetField, false);
            _offsetField.SetValueWithoutNotify(new Vector2(scaleOffset.z, scaleOffset.w));
            _offsetField.RegisterValueChangedCallback(OnOffsetChanged);

            #endregion

            #region normal map fix

            _normalFixContainer = this.Q<VisualElement>("normal-fix-container");
            this.Q<Button>("normal-fix-button").clicked += OnNormalFixClicked;

            RefreshNormalFix();

            #endregion

            if ((property.propertyFlags & ShaderPropertyFlags.NonModifiableTextureData) != 0)
            {
                _field.SetEnabled(false);
            }

            SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
            _textureLock.LockButton.clicked += OnLockButtonClicked;
            _scaleOffsetLock.LockButton.clicked += OnLockButtonClicked;
        }

        private void SetLockButton(bool on)
        {
            _textureLock.SetLockButton(on);
            _scaleOffsetLock.SetLockButton(on);
        }

        private static System.Type GetTextureType(TextureDimension dimension)
        {
            switch (dimension)
            {
                case TextureDimension.Tex3D:
                    return typeof(Texture3D);
                case TextureDimension.Cube:
                    return typeof(Cubemap);
                case TextureDimension.Tex2DArray:
                    return typeof(Texture2DArray);
                case TextureDimension.CubeArray:
                    return typeof(CubemapArray);
                default:
                    return typeof(Texture);
            }
        }

        private bool NeedsNormalFix(MaterialProperty property)
        {
            foreach (Object target in property.targets)
            {
                if (target is Material material
                    && InternalEditorUtility.BumpMapTextureNeedsFixingInternal(material, _name, _hintIfNormal))
                {
                    return true;
                }
            }

            return false;
        }

        private void RefreshNormalFix()
        {
            SetNormalFixShown(NeedsNormalFix(_property));
        }

        private void SetNormalFixShown(bool on)
        {
            if (_normalFixShown == on)
            {
                return;
            }

            _normalFixShown = on;
            _normalFixContainer.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void OnNormalFixClicked()
        {
            _property = MaterialEditor.GetMaterialProperty(_materialEditor.targets, _name);
            if (_property == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"Material Property {_name} is null, skip");
#endif
                return;
            }

            foreach (Object target in _property.targets)
            {
                if (target is Material material)
                {
                    InternalEditorUtility.FixNormalmapTextureInternal(material, _name);
                }
            }

            RefreshNormalFix();
        }

        private void OnLockButtonClicked()
        {
            if(_property != null)
            {
                SetLockButton(Utils.ToggleLockedProperty(_materialEditor, _property));
            }
        }

        private void OnFieldChanged(ChangeEvent<Object> evt)
        {
            _property = MaterialEditor.GetMaterialProperty(_materialEditor.targets, _name);
            if (_property == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"Material Property {_name} is null, skip");
#endif
                return;
            }

            Texture newValue = evt.newValue as Texture;
            if (newValue == _property.textureValue)
            {
                return;
            }

            _materialEditor.RegisterPropertyChangeUndo(_property.displayName);
            _property.textureValue = newValue;
            // OnValueChanged.Invoke(evt.previousValue, newValue);
            OnChanged(evt.previousValue as Texture, newValue, _property.textureScaleAndOffset, _property.textureScaleAndOffset);

            RefreshNormalFix();
        }

        private void OnTilingChanged(ChangeEvent<Vector2> evt)
        {
            Vector2 newTiling = evt.newValue;
            ApplyScaleOffset(previous =>
                new Vector4(newTiling.x, newTiling.y, previous.z, previous.w), evt.previousValue, newTiling);
        }

        private void OnOffsetChanged(ChangeEvent<Vector2> evt)
        {
            Vector2 newOffset = evt.newValue;
            ApplyScaleOffset(previous =>
                new Vector4(previous.x, previous.y, newOffset.x, newOffset.y), evt.previousValue, newOffset);
        }

        // ReSharper disable UnusedParameter.Local
        private void OnChanged(Texture oldTexture, Texture newTexture, Vector4 oldV4, Vector4 newV4)
        // ReSharper enable UnusedParameter.Local
        {

            _materialEditor.SaintsPropertiesChanged();
            // OnValueChanged.Invoke(new ShaderTextureChanged(oldTexture, oldV4), new ShaderTextureChanged(newTexture, newV4));
        }

        private void ApplyScaleOffset(System.Func<Vector4, Vector4> combine, Vector4 previousValue, Vector4 newValue)
        {
            _property = MaterialEditor.GetMaterialProperty(_materialEditor.targets, _name);
            if (_property == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"Material Property {_name} is null, skip");
#endif
                return;
            }

            Vector4 current = _property.textureScaleAndOffset;
            Vector4 combined = combine(current);
            if (combined == current)
            {
                return;
            }

            _materialEditor.RegisterPropertyChangeUndo(_property.displayName);
            _property.textureScaleAndOffset = combined;
            OnChanged(_property.textureValue, _property.textureValue, previousValue, newValue);
            // _materialEditor.PropertiesChanged();
        }

        public override void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (!propsLookup.TryGetValue(_name, out _property))
            {
                return;
            }

            _field.SetValueWithoutNotify(_property.textureValue);

            Vector4 scaleOffset = _property.textureScaleAndOffset;
            _tilingField.SetValueWithoutNotify(new Vector2(scaleOffset.x, scaleOffset.y));
            _offsetField.SetValueWithoutNotify(new Vector2(scaleOffset.z, scaleOffset.w));

            RefreshNormalFix();

            SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
        }

        public readonly struct ShaderTextureChanged
        {
            public readonly Texture Texture;
            public readonly Vector4 ScaleOffset;

            public ShaderTextureChanged(Texture texture, Vector4 scaleOffset)
            {
                Texture = texture;
                ScaleOffset = scaleOffset;
            }
        }

        public override void SetLabel(string xml)
        {
            SetRichLabel(_label, xml, _displayName);
        }

        public override void SetInHorizontalLayout(bool inHorizontalLayout)
        {
            SetCompositeFieldHorizontal(_tilingField, inHorizontalLayout);
            SetCompositeFieldHorizontal(_offsetField, inHorizontalLayout);
        }
    }
}
#endif
