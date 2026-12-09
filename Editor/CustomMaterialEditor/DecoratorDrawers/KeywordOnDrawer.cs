#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using System.Linq;
using SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("KeywordOn")]
    public class KeywordOnDrawer: ISaintsMaterialDecorator
    {
        public bool IsBelow() => true;
        protected virtual bool Reverse => false;

        // private readonly BuiltinTypeDrawer _drawer;
        private readonly SaintsMaterialEditor _editor;
        private readonly bool _initError;
        private readonly string _initErrorMessage;
        private readonly string _keyword;

        private readonly string _propName;

        protected KeywordOnDrawer(Init init)
        {
            _editor = init.Editor;

            ShaderTextureDrawer textDrawer =
                // _drawer = init.Drawer;
                init.Drawer as ShaderTextureDrawer;
            _initError = textDrawer == null;
            _initErrorMessage = _initError ? "Target is not a Texture type" : "";
            _propName = init.Prop.name;
            _keyword = ShaderAttributeArgs.Parse(init.AttrArgs).FirstOrDefault();

            // ReSharper disable once ConvertIfStatementToSwitchStatement
            if (!_initError && string.IsNullOrWhiteSpace(_keyword))
            {
                _initError = true;
                _initErrorMessage = "KeywordOn requires a keyword argument";
            }

            if (!_initError)
            {
                UpdatePropStatus(init.Prop);
            }
        }

        private HelpBox _helpBox;

        public VisualElement CreateElement()
        {
            _helpBox = new HelpBox("", HelpBoxMessageType.Error);
            UIToolkitUtils.SetHelpBox(_helpBox, _initErrorMessage);
            return _helpBox;
        }

        public void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (_initError)
            {
                return;
            }

            if (propsLookup.TryGetValue(_propName, out MaterialProperty prop))
            {
                UpdatePropStatus(prop);
            }
        }

        private void UpdatePropStatus(MaterialProperty prop)
        {
            if (_initError || string.IsNullOrWhiteSpace(_keyword))
            {
                return;
            }

            foreach (Object target in prop.targets)
            {
                if (target is not Material material)
                {
                    continue;
                }

                bool hasTexture = material.GetTexture(prop.name) != null;
                bool shouldOn = Reverse ? !hasTexture : hasTexture;
                if (material.IsKeywordEnabled(_keyword) == shouldOn)
                {
                    continue;
                }

                if (shouldOn)
                {
                    material.EnableKeyword(_keyword);
                }
                else
                {
                    material.DisableKeyword(_keyword);
                }

                EditorUtility.SetDirty(material);
                _editor.SaintsPropertiesChanged();

            }
        }
    }
}
#endif
