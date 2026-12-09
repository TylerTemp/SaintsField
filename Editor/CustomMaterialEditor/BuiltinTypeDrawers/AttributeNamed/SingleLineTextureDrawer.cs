#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers.AttributeNamed
{
    [SaintsMaterial("SingleLine")]
    // ReSharper disable once UnusedType.Global
    public class SingleLineTextureDrawer: BuiltinTypeDrawer
    {
        private readonly SaintsMaterialEditor _materialEditor;
        private MaterialProperty _property;
        private readonly string _name;
        private readonly string _displayName;

        private readonly Image _preview;
        private readonly Label _label;
        private readonly ObjectField _objectField;
        private readonly FieldRowLockableElement _lock;

        private readonly VisualElement _normalFixContainer;
        private readonly bool _hintIfNormal;
        private bool _normalFixShown;

        private bool _hasPreviewSynced;
        private bool _lastMixedValue;
        private Texture _lastPreviewTexture;
        private IVisualElementScheduledItem _previewPolling;

        // public readonly UnityEvent<Texture, Texture> OnValueChanged = new UnityEvent<Texture, Texture>();

        public SingleLineTextureDrawer(Init init)
        {
            _materialEditor = init.Editor;
            _property = init.Prop;
            MaterialProperty property = init.Prop;
            _name = property.name;
            _displayName = property.displayName;

            _hintIfNormal = (property.propertyFlags & ShaderPropertyFlags.Normal) != 0;

            #region tree

            VisualTreeAsset tree = SaintsField.Editor.Utils.Util.LoadResource<VisualTreeAsset>(
                "UIToolkit/MaterialEditor/TextureSingleLine/TextureSingleLine.uxml");
            VisualElement root = tree.CloneTree();
            Add(root);

            _lock = root.Q<FieldRowLockableElement>("texture-lock");
            _preview = root.Q<Image>("preview");
            _label = root.Q<Label>("pickerLabel");
            _objectField = root.Q<ObjectField>();

            _label.text = property.displayName;

            _objectField.objectType = GetTextureType(property.textureDimension);
            _objectField.allowSceneObjects = false;
            _objectField.SetValueWithoutNotify(property.textureValue);
            _objectField.showMixedValue = property.hasMixedValue;
            _objectField.RegisterValueChangedCallback(OnFieldChanged);

            UpdatePreview(property.textureValue, property.hasMixedValue);

            #endregion

            #region normal map fix

            _normalFixContainer = root.Q<VisualElement>("normal-fix-container");
            root.Q<Button>("normal-fix-button").clicked += OnNormalFixClicked;

            RefreshNormalFix();

            #endregion

            if ((property.propertyFlags & ShaderPropertyFlags.NonModifiableTextureData) != 0)
            {
                _objectField.SetEnabled(false);
            }

            _lock.SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
            _lock.LockButton.clicked += OnLockButtonClicked;

            RegisterCallback<DetachFromPanelEvent>(_ => StopPreviewPolling());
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
            if (_property != null)
            {
                _lock.SetLockButton(Utils.ToggleLockedProperty(_materialEditor, _property));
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
            _objectField.showMixedValue = false;
            UpdatePreview(newValue, false);

            if (newValue == _property.textureValue && !_property.hasMixedValue)
            {
                return;
            }

            _materialEditor.RegisterPropertyChangeUndo(_property.displayName);
            _property.textureValue = newValue;
            // OnValueChanged.Invoke(evt.previousValue as Texture, newValue);
            _materialEditor.SaintsPropertiesChanged();

            RefreshNormalFix();
        }

        private void UpdatePreview(Texture newValue, bool hasMixedValue)
        {
            if (_hasPreviewSynced && _lastMixedValue == hasMixedValue && ReferenceEquals(_lastPreviewTexture, newValue))
            {
                return;
            }

            _hasPreviewSynced = true;
            _lastMixedValue = hasMixedValue;
            _lastPreviewTexture = newValue;

            StopPreviewPolling();

            if (hasMixedValue || !newValue)
            {
                _preview.image = null;
                return;
            }

            if (newValue is Texture2D || (newValue is RenderTexture renderTexture && renderTexture.dimension == TextureDimension.Tex2D))
            {
                _preview.image = newValue;
                return;
            }

            if (TryApplyAssetPreview(newValue))
            {
                return;
            }

            _preview.image = AssetPreview.GetMiniThumbnail(newValue);

            if (!IsLoadingPreview(newValue))
            {
                return;
            }

            _previewPolling = schedule.Execute(() =>
            {
                if (_lastMixedValue
                    || !ReferenceEquals(_lastPreviewTexture, newValue)
                    || TryApplyAssetPreview(newValue)
                    || !IsLoadingPreview(newValue))
                {
                    StopPreviewPolling();
                }
            }).Every(100);
        }

        private void StopPreviewPolling()
        {
            _previewPolling?.Pause();
            _previewPolling = null;
        }

        private bool TryApplyAssetPreview(Object target)
        {
            Texture2D preview;
            try
            {
                preview = AssetPreview.GetAssetPreview(target);
            }
            catch (AssertionException)
            {
                return false;
            }

            if (preview == null || IsLoadingPreview(target))
            {
                return false;
            }

            _preview.image = preview;
            return true;
        }

        private static bool IsLoadingPreview(Object target) => target && AssetPreview.IsLoadingAssetPreview(target.
#if UNITY_6000_4_OR_NEWER
            GetEntityId
#else
            GetInstanceID
#endif
                ());

        public override void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (!propsLookup.TryGetValue(_name, out _property))
            {
                return;
            }

            Texture currentTexture = _property.textureValue;
            bool hasMixedValue = _property.hasMixedValue;

            _objectField.SetValueWithoutNotify(currentTexture);
            _objectField.showMixedValue = hasMixedValue;
            UpdatePreview(currentTexture, hasMixedValue);

            RefreshNormalFix();

            _lock.SetLockButton(Utils.IsLockedProperty(_materialEditor, _property));
        }

        public override void SetLabel(string xml)
        {
            SetRichLabel(_label, xml, _displayName);
        }

        public override void SetInHorizontalLayout(bool inHorizontalLayout)
        {
        }
    }
}
#endif
