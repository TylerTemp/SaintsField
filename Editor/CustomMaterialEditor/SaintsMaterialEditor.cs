using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor
{
#if SAINTSFIELD_MATERIAL_EDITOR_APPLY
    [CustomEditor(typeof(Material))]
#endif
    [CanEditMultipleObjects]
    public class SaintsMaterialEditor: MaterialEditor
    {
#if UNITY_2021_3_OR_NEWER && !SAINTSFIELD_UI_TOOLKIT_DISABLE

        private readonly HashSet<BuiltinDrawer> _syncs = new HashSet<BuiltinDrawer>();
        private string _allFieldId = "";

        private VisualElement _fieldsContainer;

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            _fieldsContainer = new VisualElement();
            root.Add(_fieldsContainer);

            RefreshFieldsContainer();

            root.Add(new IMGUIContainer(() =>
            {
                if (target == null)
                {
                    return;
                }

                SetDefaultGUIWidths();
                EditorGUILayout.Space();

                if (SupportedRenderingFeatures.active.editableMaterialRenderQueue)
                {
                    RenderQueueField();
                }

                EnableInstancingField();
                DoubleSidedGIField();
            }));

            root.schedule.Execute(Tick).Every(500);

            return root;
        }

        private (bool rebuild, IReadOnlyList<MaterialProperty> properties) RefreshFieldsContainer()
        {
            StringBuilder idBuilder = new StringBuilder();
            List<(MaterialProperty prop, string[] attributes)> results = new List<(MaterialProperty prop, string[] attributes)>();
            List<MaterialProperty> resultProps = new List<MaterialProperty>();

            foreach (MaterialProperty prop in GetMaterialProperties(targets))
            {
                if ((prop.propertyFlags & ShaderPropertyFlags.HideInInspector) != 0)
                {
                    continue;
                }

                Shader shader = ((Material)target).shader;
                int propIndex = shader.FindPropertyIndex(prop.name);
                if (propIndex < 0)
                {
                    continue;
                }

                string[] attributes = shader.GetPropertyAttributes(propIndex);
                Debug.Assert(attributes != null, prop.name);

                idBuilder.Append(prop.name);
                idBuilder.Append(":");
                idBuilder.Append(prop.propertyType.ToString());
                idBuilder.Append(":");
                // ReSharper disable once ForCanBeConvertedToForeach
                for (int index = 0; index < attributes.Length; index++)
                {
                    idBuilder.Append(attributes[index]);
                    idBuilder.Append("|");
                }
                idBuilder.Append(";");

                results.Add((prop, attributes));
                resultProps.Add(prop);
                // VisualElement element = MakePropertyField(prop, attributes);
                //
                // if(element != null)
                // {
                //     _fieldsContainer.Add(element);
                // }
            }

            string allFieldId = idBuilder.ToString();
            if (allFieldId == _allFieldId)
            {
                return (false, resultProps);
            }

            _fieldsContainer.Clear();
            _allFieldId = allFieldId;
            foreach ((MaterialProperty prop, string[] attributes)  in results)
            {
                VisualElement element = MakePropertyField(prop, attributes);

                if(element != null)
                {
                    #region native right click context menu

                    string propName = prop.name;
                    element.AddManipulator(new ContextualMenuManipulator(evt =>
                    {
                        MaterialProperty live = GetMaterialProperty(targets, propName);
                        if (live == null)
                        {
                            return;
                        }

                        using (new EventCurrentScoop(evt.imguiEvent))
                        using (new GUIEnabledScoop(element.enabledInHierarchy))
                        {
                            try
                            {
                                Utils.PopulateMaterialPropertyMenu(evt, live);
                            }
#pragma warning disable CS0168 // Variable is declared but never used
                            catch (Exception e)
#pragma warning restore CS0168 // Variable is declared but never used
                            {
                                // ignored
#if SAINTSFIELD_DEBUG
                                Debug.LogException(e);
#endif
                            }
                        }
                    }));

                    #endregion

                    _fieldsContainer.Add(element);
                }
            }

            return (true, resultProps);

        }

        private void Tick()
        {
            if (targets == null || targets.Length == 0 || _syncs.Count == 0)
            {
                return;
            }

            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (UnityEngine.Object t in targets)
            {
                if (t == null)  // GetMaterialProperties throws ArgumentException on null elements
                {
                    return;
                }
            }

            (bool rebuild, IReadOnlyList<MaterialProperty> properties) = RefreshFieldsContainer();
            if (rebuild)
            {
                return;
            }

            Dictionary<string, MaterialProperty> propsLookup = new Dictionary<string, MaterialProperty>();
            foreach (MaterialProperty materialProperty in properties)
            {
                propsLookup[materialProperty.name] = materialProperty;
            }

            foreach (BuiltinDrawer sync in _syncs)
            {
                sync.Tick(propsLookup);
            }
        }

        private VisualElement MakePropertyField(MaterialProperty prop, IReadOnlyList<string> attributes)
        {

            (IReadOnlyList<DecoratorInfo> decoratorInfos, Type drawerType) = TryResolveDrawers(attributes, prop.name);
            // bool resolved = TryResolveDrawers(shader, prop.name,
            //     out List<MaterialPropertyDrawer> decorators, out MaterialPropertyDrawer drawer);
            // Debug.Log(drawerType);

            if (drawerType != null)
            {
                return MakeIMGUIFallbackField(prop.name, prop.displayName);
            }

            VisualElement fieldElement = MakeFieldOnly(prop, prop.name, prop.displayName);
            if (decoratorInfos.Count == 0)
            {
                return fieldElement;
            }

            VisualElement wrap = new VisualElement();
            foreach (DecoratorInfo decorator in decoratorInfos)
            {
                wrap.Add(MakeDecoratorElement(decorator, prop.name, prop.displayName));
            }
            wrap.Add(fieldElement);
            return wrap;
        }

        private VisualElement MakeFieldOnly(MaterialProperty prop, string propName, string displayName)
        {
            switch (prop.propertyType)
            {
                case ShaderPropertyType.Int:
                {
                    ShaderIntDrawer result = new ShaderIntDrawer(this, prop);
                    _syncs.Add(result);
                    return result;
                }
                case ShaderPropertyType.Float:
                {
                    FloatField field = new FloatField(displayName) { value = prop.floatValue };
                    field.RegisterValueChangedCallback(evt =>
                        ApplyValue(propName, displayName, live => live.floatValue = evt.newValue));
                    return field;
                }
                case ShaderPropertyType.Range:
                {
                    Slider field = new Slider(displayName, prop.rangeLimits.x, prop.rangeLimits.y)
                    {
                        value = prop.floatValue,
                    };
                    field.RegisterValueChangedCallback(evt =>
                        ApplyValue(propName, displayName, live => live.floatValue = evt.newValue));
                    return field;
                }
                case ShaderPropertyType.Color:
                {
                    ColorField field = new ColorField(displayName)
                    {
                        value = prop.colorValue,
                        hdr = (prop.propertyFlags & ShaderPropertyFlags.HDR) != 0,
                    };
                    field.RegisterValueChangedCallback(evt =>
                        ApplyValue(propName, displayName, live => live.colorValue = evt.newValue));
                    return field;
                }
                case ShaderPropertyType.Vector:
                {
                    Vector4Field field = new Vector4Field(displayName) { value = prop.vectorValue };
                    field.RegisterValueChangedCallback(evt =>
                        ApplyValue(propName, displayName, live => live.vectorValue = evt.newValue));
                    return field;
                }
                // case ShaderPropertyType.Texture:
                //     return MakeTextureDemoField(propName, displayName);
                default:
                    return MakeIMGUIFallbackField(propName, displayName);
            }
        }

        // private VisualElement MakeTextureDemoField(string propName, string displayName)
        // {
        //     return new IMGUIContainer(() =>
        //     {
        //         MaterialProperty live = GetMaterialProperty(targets, propName);
        //         if (live == null)
        //         {
        //             return;
        //         }
        //
        //         SetDefaultGUIWidths();
        //         EditorGUI.BeginChangeCheck();
        //
        //         TexturePropertySingleLine(new GUIContent(displayName + " [single+1]"), live, live);
        //
        //         if (EditorGUI.EndChangeCheck())
        //         {
        //             PropertiesChanged();
        //         }
        //     });
        // }

        private void ApplyValue(string propName, string undoLabel, Action<MaterialProperty> setter)        {
            MaterialProperty live = GetMaterialProperty(targets, propName);
            if (live == null)
            {
                return;
            }

            RegisterPropertyChangeUndo(undoLabel);
            setter(live);
            PropertiesChanged();
        }

        private static readonly Regex ShaderAttributeRegex = new Regex(@"(\w+)\s*\((.*)\)");

        // public static IEnumerable<(string attrName, string attrArgs)> GetShaderPropertyAttributes(
        //     Shader shader, int propertyIndex, string propName)
        // {
        //
        //     if (attributes == null)
        //     {
        //         yield break;
        //     }
        //
        //     foreach (string attribute in attributes)
        //     {
        //         Match match = ShaderAttributeRegex.Match(attribute);
        //         yield return match.Success
        //             ? (match.Groups[1].Value, match.Groups[2].Value.Trim())
        //             : (attribute, string.Empty);
        //     }
        // }

        private readonly struct DecoratorInfo
        {
            public readonly string AttrName;
            public readonly string AttrArgs;
            public readonly Type MaterialPropertyDrawerType;

            public DecoratorInfo(string attrName, string attrArgs, Type drawer)
            {
                AttrName = attrName;
                AttrArgs = attrArgs;
                MaterialPropertyDrawerType = drawer;
            }
        }

        private static (IReadOnlyList<DecoratorInfo> decoratorInfos, Type drawerType) TryResolveDrawers(IReadOnlyList<string> attributes, string propName)
        {
            List<DecoratorInfo> decorators = new List<DecoratorInfo>();
            Type materialPropertyDrawerType = null;

            foreach (string attribute in attributes)
            {
                Match match = ShaderAttributeRegex.Match(attribute);
                string attrName;
                string attrArgs;
                if (match.Success)
                {
                    attrName = match.Groups[1].Value;
                    attrArgs = match.Groups[2].Value;
                }
                else
                {
                    attrName = attribute;
                    attrArgs = string.Empty;
                }

                Type klass = FindDrawerType(attrName);
                if (klass == null)
                {
                    continue;
                }

                if (klass.Name.EndsWith("Decorator", StringComparison.Ordinal))
                {
                    decorators.Add(new DecoratorInfo(
                        attrName,
                        attrArgs,
                        klass
                    ));
                }
                else
                {
                    materialPropertyDrawerType = klass;
                }
            }

            return (decorators, materialPropertyDrawerType);
        }

        private static Type FindDrawerType(string attrName)
        {
            foreach (Type klass in TypeCache.GetTypesDerivedFrom<MaterialPropertyDrawer>())
            {
                if (klass.Name == attrName
                    || klass.Name == attrName + "Drawer"
                    || klass.Name == "Material" + attrName + "Drawer"
                    || klass.Name == attrName + "Decorator"
                    || klass.Name == "Material" + attrName + "Decorator")
                {
                    return klass;
                }
            }

            return null;
        }

        private static MaterialPropertyDrawer CreateDrawer(Type klass, string attrArgs)
        {
            try
            {
                if (string.IsNullOrEmpty(attrArgs))
                {
                    return Activator.CreateInstance(klass) as MaterialPropertyDrawer;
                }

                string[] argStrings = attrArgs.Split(',');
                object[] args = new object[argStrings.Length];
                for (int i = 0; i < argStrings.Length; i++)
                {
                    string arg = argStrings[i].Trim();
                    args[i] = float.TryParse(arg, NumberStyles.Float,
                        CultureInfo.InvariantCulture.NumberFormat, out float f)
                        ? (object)f
                        : arg;
                }

                return Activator.CreateInstance(klass, args) as MaterialPropertyDrawer;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private VisualElement MakeDecoratorElement(DecoratorInfo decoratorInfo, string propName,
            string displayName)
        {
            MaterialPropertyDrawer decorator = CreateDrawer(decoratorInfo.MaterialPropertyDrawerType, decoratorInfo.AttrArgs);

            IMGUIContainer container = new IMGUIContainer(() =>
            {
                MaterialProperty live = GetMaterialProperty(targets, propName);
                if (live == null)
                {
                    return;
                }

                SetDefaultGUIWidths();
                float height = decorator.GetPropertyHeight(live, displayName, this);
                Rect rect = EditorGUILayout.GetControlRect(true, height, EditorStyles.layerMaskField);

                float oldLabelWidth = EditorGUIUtility.labelWidth;
                float oldFieldWidth = EditorGUIUtility.fieldWidth;
                decorator.OnGUI(rect, live, new GUIContent(displayName), this);
                EditorGUIUtility.labelWidth = oldLabelWidth;
                EditorGUIUtility.fieldWidth = oldFieldWidth;
            });
            return container;
        }

        private VisualElement MakeIMGUIFallbackField(string propName, string displayName)
        {
            return new IMGUIContainer(() =>
            {
                MaterialProperty live = GetMaterialProperty(targets, propName);
                if (live == null)
                {
                    return;
                }

                SetDefaultGUIWidths();
                EditorGUI.BeginChangeCheck();
                ShaderProperty(live, displayName);
                if (EditorGUI.EndChangeCheck())
                {
                    PropertiesChanged();
                }
            });
        }
#endif
    }
}
