#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers;
using SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers.AttributeNamed;
using SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers;
using SaintsField.Editor.CustomMaterialEditor.Layout;
using SaintsField.Editor.Utils;
using UnityEditor;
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
        private readonly HashSet<IMaterialTickable> _tickables = new HashSet<IMaterialTickable>();
        private string _allFieldId = "";

        private VisualElement _fieldsContainer;

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();

            _fieldsContainer = new VisualElement();
            root.Add(_fieldsContainer);
            RefreshFieldsContainer();

            root.Add(new VisualElement
            {
                name = "separator",
                style =
                {
                    height = 1,
                    backgroundColor = EColor.EditorSeparator.GetColor(),
                    marginTop = 3,
                },
            });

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

        private readonly HashSet<Type> _materialDrawerTypes = new HashSet<Type>();
        private readonly Dictionary<string, Type> _nameToSaintsMaterialDecType = new Dictionary<string, Type>();
        private readonly Dictionary<string, Type> _nameToSaintsMaterialDrawerType = new Dictionary<string, Type>();

        public override void OnEnable()
        {
            base.OnEnable();

            foreach (Type klass in TypeCache.GetTypesDerivedFrom<MaterialPropertyDrawer>())
            {
                _materialDrawerTypes.Add(klass);
            }

            foreach (Type klass in TypeCache.GetTypesWithAttribute<SaintsMaterialDecoratorAttribute>())
            {
                SaintsMaterialDecoratorAttribute attribute =
                    ReflectCache.GetTypeCustomAttributes<SaintsMaterialDecoratorAttribute>(klass, true).First();

                _nameToSaintsMaterialDecType[attribute.Name] = klass;
            }
            foreach (Type klass in TypeCache.GetTypesWithAttribute<SaintsMaterialAttribute>())
            {
                SaintsMaterialAttribute attribute =
                    ReflectCache.GetTypeCustomAttributes<SaintsMaterialAttribute>(klass, true).First();

                _nameToSaintsMaterialDrawerType[attribute.Name.ToLower(CultureInfo.InvariantCulture)] = klass;
            }

            if (!string.IsNullOrEmpty(_allFieldId) && _fieldsContainer == null)
            {
                _allFieldId = "";
            }
        }

        private (bool rebuild, IReadOnlyDictionary<string, MaterialProperty> propsLookup) RefreshFieldsContainer()
        {
            StringBuilder idBuilder = new StringBuilder();
            List<(MaterialProperty prop, string[] attributes, bool visible)> results = new List<(MaterialProperty prop, string[] attributes, bool visible)>();

            Dictionary<string, MaterialProperty> propsLookup = new Dictionary<string, MaterialProperty>();

            foreach (MaterialProperty prop in GetMaterialProperties(targets))
            {
                Shader shader = ((Material)target).shader;
                int propIndex = shader.FindPropertyIndex(prop.name);
                if (propIndex < 0)
                {
                    continue;
                }

                string[] attributes = shader.GetPropertyAttributes(propIndex);
                Debug.Assert(attributes != null, prop.name);

                bool visible = (prop.propertyFlags & ShaderPropertyFlags.HideInInspector) == 0;

                idBuilder.Append(prop.name);
                idBuilder.Append(":");
                idBuilder.Append(prop.propertyType.ToString());
                idBuilder.Append(":");
                idBuilder.Append(((int)prop.propertyFlags).ToString());
                idBuilder.Append(":");
                foreach (string attribute in attributes)
                {
                    idBuilder.Append(attribute);
                    idBuilder.Append("|");
                }
                idBuilder.Append(";");

                results.Add((prop, attributes, visible));
                propsLookup[prop.name] = prop;
            }

            string allFieldId = idBuilder.ToString();
            if (allFieldId == _allFieldId)
            {
                return (false, propsLookup);
            }

            _tickables.Clear();
            _fieldsContainer.Clear();
            _allFieldId = allFieldId;
            Material material = (Material)target;

            List<MaterialLayoutChain.Row> rows = new List<MaterialLayoutChain.Row>();
            foreach ((MaterialProperty prop, string[] attributes, bool visible)  in results)
            {
                (VisualElement element, BuiltinTypeDrawer coreField, IReadOnlyList<MaterialLayoutMarker> markers) = MakePropertyField(prop, attributes, visible);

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
#pragma warning disable CS0168
                            catch (Exception e)
#pragma warning restore CS0168
                            {
#if SAINTSFIELD_DEBUG
                                Debug.LogException(e);
#endif
                            }
                        }
                    }));

                    #endregion
                }

                rows.Add(new MaterialLayoutChain.Row(markers,
                    element == null ? null : new MaterialPropertyLeafRenderer(element, coreField, material, _tickables)));
            }

            string shaderName = material.shader.name;
            foreach (MaterialLayoutGroupInfo groupInfo in MaterialLayoutChain.Chain(rows))
            {
                VisualElement element = MaterialLayoutChain
                    .MakeRendererForGroupIfNeed(groupInfo, shaderName, material, _tickables)
                    .CreateVisualElement();
                if (element != null)
                {
                    _fieldsContainer.Add(element);
                }
            }

            #region initial sync

            foreach (IMaterialTickable tickable in _tickables)
            {
                tickable.Tick(propsLookup);
            }
            #endregion

            return (true, propsLookup);

        }

        private void Tick()
        {
            if (targets == null || targets.Length == 0 || _tickables.Count == 0)
            {
                return;
            }

            foreach (UnityEngine.Object t in targets)
            {
                if (t == null)
                {
                    return;
                }
            }

            (bool rebuild, IReadOnlyDictionary<string, MaterialProperty> propsLookup) = RefreshFieldsContainer();
            if (rebuild)
            {
                return;
            }

            foreach (IMaterialTickable tickable in _tickables)
            {
                tickable.Tick(propsLookup);
            }
        }

        private (VisualElement element, BuiltinTypeDrawer coreField, IReadOnlyList<MaterialLayoutMarker> markers) MakePropertyField(MaterialProperty prop, IReadOnlyList<string> attributes, bool visible)
        {
            List<DecoratorInfo> decoratorInfos = TryResolveDrawers(attributes).ToList();

            List<MaterialLayoutMarker> markers = new List<MaterialLayoutMarker>();
            for (int index = 0; index < decoratorInfos.Count; index++)
            {
                (bool matched, MaterialLayoutMarker marker) = MaterialLayoutMarker.Parse(decoratorInfos[index]);
                if (matched)
                {
                    markers.Add(marker);
                    decoratorInfos.RemoveAt(index--);
                }
            }

            if (!visible)
            {
                return (null, null, markers);
            }

            VisualElement root = new VisualElement
            {
                style =
                {
                    marginTop = 1,
                    marginBottom = 1,
                },
            };

            (BuiltinTypeDrawer coreField, DecoratorInfo fieldInfo) = MakeCoreField(prop, decoratorInfos);
            decoratorInfos.RemoveAll(each => each.AttrName == fieldInfo.AttrName);

            if ((prop.propertyFlags & ShaderPropertyFlags.PerRendererData) != 0)
            {
                coreField.SetEnabled(false);
            }

            List<VisualElement> preProperties = new List<VisualElement>();
            List<VisualElement> postProperties = new List<VisualElement>();

            foreach (DecoratorInfo decorator in decoratorInfos)
            {
                VisualElement decoratorElement = null;

                string attrName = decorator.AttrName;
                foreach (Type klass in _materialDrawerTypes)
                {
                    if (klass.Name == attrName
                        || klass.Name == attrName + "Drawer"
                        || klass.Name == "Material" + attrName + "Drawer"
                        || klass.Name == attrName + "Decorator"
                        || klass.Name == "Material" + attrName + "Decorator")
                    {
                        decoratorElement = new WrapIMGUIDrawer(this, prop, klass, decorator.AttrArgs);
                        break;
                    }
                }

                if (decoratorElement != null)
                {
                    preProperties.Add(decoratorElement);
                    continue;
                }

                if (_nameToSaintsMaterialDecType.TryGetValue(attrName, out Type drawerType))
                {
                    ISaintsMaterialDecorator obj = (ISaintsMaterialDecorator)
                        Activator.CreateInstance(drawerType, new Init(
                            decorator.AttrArgs,
                            this,
                            prop,
                            decoratorInfos,
                            coreField));
                    _tickables.Add(obj);
                    VisualElement element = obj.CreateElement();
                    if (element == null)
                    {
                        continue;
                    }

                    if (obj.IsBelow())
                    {
                        postProperties.Add(element);
                    }
                    else
                    {
                        preProperties.Add(element);
                    }
                }
            }

            foreach (VisualElement pre in preProperties)
            {
                root.Add(pre);
            }
            root.Add(coreField);
            foreach (VisualElement post in postProperties)
            {
                root.Add(post);
            }

            return (root, coreField, markers);
        }

        private (BuiltinTypeDrawer drawer, DecoratorInfo info) MakeCoreField(MaterialProperty prop, IReadOnlyList<DecoratorInfo> decoratorInfos)
        {
            DecoratorInfo matchedInfo = default;
            foreach (DecoratorInfo decoratorInfo in decoratorInfos)
            {
                string attrName = decoratorInfo.AttrName;

                foreach (Type klass in _materialDrawerTypes)
                {
                    if (klass.Name == attrName
                        || klass.Name == attrName + "Drawer"
                        || klass.Name == "Material" + attrName + "Drawer"
                        || klass.Name == attrName + "Decorator"
                        || klass.Name == "Material" + attrName + "Decorator")
                    {
                        return (new WrapIMGUIDrawer(this, prop, klass, decoratorInfo.AttrArgs), decoratorInfo);
                    }
                }

                string attrNameLow = attrName.ToLower(CultureInfo.InvariantCulture);
                if (_nameToSaintsMaterialDrawerType.TryGetValue(attrNameLow, out Type drawerType))
                {
                    BuiltinTypeDrawer result = (BuiltinTypeDrawer)Activator.CreateInstance(drawerType, this, prop);
                    _tickables.Add(result);
                    return (result, decoratorInfo);
                }
                // switch (attrNameLow)
                // {
                //     case "vector2":
                //     {
                //         ShaderVector2Drawer result = new ShaderVector2Drawer(this, prop);
                //         _tickables.Add(result);
                //         return (result, decoratorInfo);
                //     }
                //     case "vector3":
                //     {
                //         ShaderVector3Drawer result = new ShaderVector3Drawer(this, prop);
                //         _tickables.Add(result);
                //         return (result, decoratorInfo);
                //     }
                //     case "singleline":
                //     {
                //         SingleLineTextureDrawer result = new SingleLineTextureDrawer(this, prop);
                //         _tickables.Add(result);
                //         return (result, decoratorInfo);
                //     }
                // }

            }

            BuiltinTypeDrawer fieldElement = MakeWrappedField(prop);
            if (fieldElement == null)
            {
                return (new FallbackIMGUIDrawer(this, prop), default);
            }

            return (fieldElement, matchedInfo);
        }

        private BuiltinTypeDrawer MakeWrappedField(MaterialProperty prop)
        {
            switch (prop.propertyType)
            {
                case ShaderPropertyType.Int:
                {
                    ShaderIntDrawer result = new ShaderIntDrawer(this, prop);
                    _tickables.Add(result);
                    return result;
                }
                case ShaderPropertyType.Float:
                {
                    ShaderFloatDrawer result = new ShaderFloatDrawer(this, prop);
                    _tickables.Add(result);
                    return result;
                }
                case ShaderPropertyType.Range:
                {
                    ShaderRangeDrawer result = new ShaderRangeDrawer(this, prop);
                    _tickables.Add(result);
                    return result;
                }
                case ShaderPropertyType.Color:
                {
                    ShaderColorDrawer result = new ShaderColorDrawer(this, prop);
                    _tickables.Add(result);
                    return result;
                }
                case ShaderPropertyType.Vector:
                {
                    ShaderPropertyFlags flags = prop.propertyFlags;
                    if ((flags & ShaderPropertyFlags.Vector3) != 0)
                    {
                        ShaderVector3Drawer result = new ShaderVector3Drawer(this, prop);
                        _tickables.Add(result);
                        return result;
                    }

                    if ((flags & ShaderPropertyFlags.Vector2) != 0)
                    {
                        ShaderVector2Drawer result = new ShaderVector2Drawer(this, prop);
                        _tickables.Add(result);
                        return result;
                    }

                    {
                        ShaderVector4Drawer result = new ShaderVector4Drawer(this, prop);
                        _tickables.Add(result);
                        return result;
                    }
                }
                case ShaderPropertyType.Texture:
                {
                    ShaderTextureDrawer result = new ShaderTextureDrawer(this, prop);
                    _tickables.Add(result);
                    return result;
                }
                default:
                    return null;
            }
        }

        private static readonly Regex ShaderAttributeRegex = new Regex(@"^\s*(\w+)\s*(?:\((.*)\)\s*)?$", RegexOptions.Singleline);


        private static IEnumerable<DecoratorInfo> TryResolveDrawers(IReadOnlyList<string> attributes)
        {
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

                yield return new DecoratorInfo(
                    attrName,
                    attrArgs
                );
            }
        }
    }
}
#endif
