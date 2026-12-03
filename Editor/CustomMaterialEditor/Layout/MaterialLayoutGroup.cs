#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using System.Linq;
using SaintsField.Editor.Core;
using SaintsField.Editor.CustomMaterialEditor.Conditions;
using SaintsField.Editor.Linq;
using SaintsField.Editor.Playa.RendererGroup.TabGroup;
using SaintsField.Editor.Utils;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.CustomMaterialEditor.Layout
{
    public class MaterialMockBaseField : BaseField<Object>
    {
        public readonly VisualElement Body;

        private MaterialMockBaseField(string label, VisualElement visualInput) : base(label, visualInput)
        {
            Body = visualInput;
            AddToClassList(alignedFieldUssClassName);
        }

        public MaterialMockBaseField() : this(" ", new VisualElement
        {
            style =
            {
                marginLeft = -3,
                paddingRight = 2,
            },
        })
        {
        }

        public void BulkAdd(VisualElement rawBody)
        {
            foreach ((VisualElement visualElement, int index) in rawBody.Children().ToArray().WithIndex())
            {
                VisualElement target = index == 0 ? labelElement : Body;
                target.Add(visualElement);
                visualElement.style.flexGrow = 0;
            }
        }
    }

    public class MaterialLayoutGroup : IMaterialLayoutRenderer
    {
        public class Config
        {
            public EMaterialLayout ELayout;
            public float MarginTop = -1f;
            public float MarginBottom = -1f;
            public float PaddingLeft;
            public float PaddingRight;
        }

        public static readonly Color FancyBgColor = new Color(0.2509804f, 0.2509804f, 0.2509804f);
        private static readonly Color FancyBorderColor = EColor.MidnightAsh.GetColor();

        private static Texture2D _dropdownIcon;
        private static Texture2D _dropdownRightIcon;

        public bool InAnyHorizontalLayout { get; set; }
        public bool InDirectHorizontalLayout { get; set; }

        private readonly string _name;
        private readonly string _absPath;
        private readonly string _shaderName;
        private readonly Config _config;
        private readonly EMaterialLayout _eLayout;

        private readonly Material _material;
        private readonly IReadOnlyList<MaterialConditionAttr> _conditions;
        private readonly ICollection<IMaterialTickable> _tickables;

        private readonly Dictionary<string, List<IMaterialLayoutRenderer>> _groupIdToRenderer =
            new Dictionary<string, List<IMaterialLayoutRenderer>>();
        private readonly List<(string groupId, IMaterialLayoutRenderer renderer)> _renderers =
            new List<(string groupId, IMaterialLayoutRenderer renderer)>();

        private readonly List<string> _orderedKeys = new List<string>();

        private bool _foldout;

        private VisualElement _root;
        private VisualElement _body;
        private Dictionary<string, List<VisualElement>> _fieldToVisualElement;
        private TabToolbar _tabToolbar;

        private RichTextDrawer _richTextDrawer;

        public MaterialLayoutGroup(string name, string absPath, Config config, string shaderName,
            Material material, IReadOnlyList<MaterialConditionAttr> conditions,
            ICollection<IMaterialTickable> tickables)
        {
            _material = material;
            _conditions = conditions;
            _tickables = tickables;
            _name = name;
            _absPath = absPath;
            _shaderName = shaderName;
            _config = config;
            _eLayout = config.ELayout;
            _foldout = MaterialLayoutSessionState.GetFoldout(shaderName, absPath,
                !config.ELayout.HasFlagFast(EMaterialLayout.Collapse));
        }

        internal VisualElement ToggleBodyContainer =>
            _eLayout.HasFlagFast(EMaterialLayout.LabelField) ? ((MaterialMockBaseField)_root).Body : _body;

        public void Add(string groupId, IMaterialLayoutRenderer renderer)
        {
            if (!_groupIdToRenderer.TryGetValue(groupId, out List<IMaterialLayoutRenderer> renderers))
            {
                _groupIdToRenderer[groupId] = renderers = new List<IMaterialLayoutRenderer>();
                _orderedKeys.Add(groupId);
            }

            renderers.Add(renderer);
            _renderers.Add((groupId, renderer));
        }

        public VisualElement CreateVisualElement()
        {
            _richTextDrawer ??= new RichTextDrawer();

            const int radius = 3;

            _dropdownIcon ??= Util.LoadResource<Texture2D>("classic-dropdown.png");
            _dropdownRightIcon ??= Util.LoadResource<Texture2D>("classic-dropdown-right.png");

            _fieldToVisualElement = new Dictionary<string, List<VisualElement>>();

            bool hasFoldout = _eLayout.HasFlagFast(EMaterialLayout.Foldout) || _eLayout.HasFlagFast(EMaterialLayout.Collapse);
            bool hasTitle = _eLayout.HasFlagFast(EMaterialLayout.Title) || _eLayout.HasFlagFast(EMaterialLayout.TitleOut);
            bool hasTab = _eLayout.HasFlagFast(EMaterialLayout.Tab);

            bool foldoutTitle = hasFoldout && (
                (hasTitle && hasTab)
                || hasTitle
                || !hasTab);
            bool titleOut = _eLayout.HasFlagFast(EMaterialLayout.TitleOut);
            bool isLabelField = _eLayout.HasFlagFast(EMaterialLayout.LabelField);
            bool fancy = titleOut && _eLayout.HasFlagFast(EMaterialLayout.Background);
            if (foldoutTitle && !fancy)
            {
                _root = new Foldout
                {
                    text = " ",
                    value = _foldout,
                    style =
                    {
                        width = new StyleLength(Length.Percent(100)),
                    },
                };
            }
            else if (isLabelField)
            {
                _root = new MaterialMockBaseField();
            }
            else
            {
                _root = new VisualElement
                {
                    style =
                    {
                        flexGrow = 1,
                        borderTopLeftRadius = radius,
                        borderTopRightRadius = radius,
                        borderBottomLeftRadius = radius,
                        borderBottomRightRadius = radius,
                        width = new StyleLength(Length.Percent(100)),
                    },
                };
            }
            _root.name = $"saints-material-group--{_absPath}";

            VisualElement titleRow = new VisualElement
            {
                style =
                {
                    flexGrow = InAnyHorizontalLayout ? 0 : 1,
                    display = DisplayStyle.None,
                },
                name = $"saints-material-group--title--{_absPath}",
            };

            bool inHorizontal = _eLayout.HasFlagFast(EMaterialLayout.Horizontal);
            float paddingLeft = _config.PaddingLeft;
            float paddingRight = _config.PaddingRight;

            VisualElement body = _body = new VisualElement
            {
                name = $"saints-material-group--body--{_absPath}",
                style =
                {
                    flexGrow = 1,
                    flexDirection = inHorizontal ? FlexDirection.Row : FlexDirection.Column,
                    paddingLeft = paddingLeft,
                    paddingRight = paddingRight,
                },
            };
            if (_eLayout.HasFlagFast(EMaterialLayout.Background))
            {
                body.style.paddingLeft = paddingLeft + 4;
                body.style.paddingRight = paddingRight + 4;
                body.style.paddingTop = 1;
                body.style.paddingBottom = 3;
            }

            if (!hasFoldout && hasTitle)
            {
                VisualElement title = new VisualElement
                {
                    style =
                    {
                        unityFontStyleAndWeight = FontStyle.Bold,
                        paddingLeft = 5,
                        paddingTop = 2,
                        paddingBottom = 2,
                        borderTopLeftRadius = radius,
                        borderTopRightRadius = radius,
                    },
                };

                UIToolkitUtils.SetLabelChildren(title, TitleChunks("  "), _richTextDrawer);

                title.RemoveFromClassList("unity-label");
                if (titleOut)
                {
                    if (_eLayout.HasFlagFast(EMaterialLayout.Background))
                    {
                        title.style.backgroundColor = new Color(53f / 255, 53f / 255, 53f / 255, 1f);
                        title.style.borderBottomColor = FancyBgColor;
                    }
                    else
                    {
                        title.style.borderBottomColor = EColor.EditorSeparator.GetColor();
                        title.style.paddingBottom = 1;
                        title.style.marginBottom = 2;
                    }

                    title.style.borderBottomWidth = 1f;
                }
                titleRow.Add(title);
                titleRow.style.display = DisplayStyle.Flex;
            }

            if (foldoutTitle)
            {
                if (fancy)
                {
                    const float imageSize = 16;

                    Button title = new Button
                    {
                        style =
                        {
                            flexDirection = FlexDirection.Row,

                            unityFontStyleAndWeight = FontStyle.Bold,
                            marginTop = 0,
                            marginLeft = 0,
                            marginRight = 0,
                            marginBottom = 0,
                            unityTextAlign = TextAnchor.MiddleLeft,
                            paddingLeft = imageSize,
                            paddingTop = 2,
                            paddingBottom = 2,
                            borderBottomLeftRadius = 0,
                            borderBottomRightRadius = 0,
                            backgroundColor = new Color(53f / 255, 53f / 255, 53f / 255, 1f),
                            borderBottomColor = FancyBorderColor,
                            borderLeftWidth = 0,
                            borderRightWidth = 0,
                            borderTopWidth = 0,
                            borderBottomWidth = 0,
                        },
                    };
                    titleRow.Add(title);
                    titleRow.style.display = DisplayStyle.Flex;

                    Image foldoutImage = new Image
                    {
                        image = _foldout ? _dropdownIcon : _dropdownRightIcon,
                        tintColor = Color.gray,
                        style =
                        {
                            width = imageSize,
                            height = imageSize,
                            marginLeft = -imageSize,
                        },
                    };
                    title.Add(foldoutImage);

                    VisualElement titleLabel = new VisualElement();
                    title.Add(titleLabel);
                    UIToolkitUtils.SetLabelChildren(titleLabel, TitleChunks("  "), _richTextDrawer);

                    body.style.display = _foldout ? DisplayStyle.Flex : DisplayStyle.None;
                    title.clicked += () =>
                    {
                        _foldout = !_foldout;
                        MaterialLayoutSessionState.SetFoldout(_shaderName, _absPath, _foldout);
                        body.style.display = _foldout ? DisplayStyle.Flex : DisplayStyle.None;
                        foldoutImage.image = _foldout ? _dropdownIcon : _dropdownRightIcon;
                    };
                }
                else
                {
                    Foldout foldout = (Foldout)_root;
                    Label foldoutLabel = foldout.Q<Toggle>().Q<Label>();
                    UIToolkitUtils.SetLabel(foldoutLabel, TitleChunks(""), _richTextDrawer);
                    if (titleOut)
                    {
                        if (_eLayout.HasFlagFast(EMaterialLayout.Background))
                        {
                            foldout.style.backgroundColor = new Color(53f / 255, 53f / 255, 53f / 255, 1f);
                        }

                        foldoutLabel.style.flexGrow = 1;
                        if (_foldout)
                        {
                            foldoutLabel.style.borderBottomWidth = 1f;
                        }
                        foldoutLabel.style.borderBottomColor = EColor.EditorSeparator.GetColor();
                    }

                    foldout.RegisterValueChangedCallback(e =>
                    {
                        _foldout = e.newValue;
                        MaterialLayoutSessionState.SetFoldout(_shaderName, _absPath, e.newValue);
                        if (titleOut)
                        {
                            foldoutLabel.style.borderBottomWidth = e.newValue ? 1f : 0f;
                        }
                        if (e.newValue)
                        {
                            UIToolkitUtils.CheckOutOfScoopFoldout(foldout, new HashSet<Toggle>());
                        }
                    });

                    _root = foldout;
                }
            }

            if (hasTab && _orderedKeys.Count > 0)
            {
                if (hasFoldout)
                {
                    body.Add(SetupTabToolbar(false));
                }
                else
                {
                    titleRow.Add(SetupTabToolbar(true));
                    titleRow.style.display = DisplayStyle.Flex;
                }
            }

            foreach ((string groupId, IMaterialLayoutRenderer renderer) in _renderers)
            {
                renderer.InAnyHorizontalLayout = InAnyHorizontalLayout || inHorizontal || isLabelField;
                renderer.InDirectHorizontalLayout = inHorizontal || isLabelField;

                VisualElement fieldElement = renderer.CreateVisualElement();
                if (fieldElement != null)
                {
                    if (!_fieldToVisualElement.TryGetValue(groupId, out List<VisualElement> visualElements))
                    {
                        _fieldToVisualElement[groupId] = visualElements = new List<VisualElement>();
                    }

                    if (inHorizontal)
                    {
                        fieldElement.style.flexBasis = 0;
                    }
                    visualElements.Add(fieldElement);
                    body.Add(fieldElement);
                }
            }

            #region IsFancyBox

            bool fancyBox = _eLayout.HasFlagFast(EMaterialLayout.Background)
                            || _eLayout.HasFlagFast(EMaterialLayout.Tab);
            #endregion
            if (fancyBox)
            {
                _root.style.backgroundColor = FancyBgColor;
                _root.style.borderTopWidth = 1;
                _root.style.borderLeftWidth = 1;
                _root.style.borderRightWidth = 1;
                _root.style.borderBottomWidth = 1;
                _root.style.borderLeftColor = FancyBorderColor;
                _root.style.borderRightColor = FancyBorderColor;
                _root.style.borderTopColor = FancyBorderColor;
                _root.style.borderBottomColor = FancyBorderColor;
            }

            if (isLabelField)
            {
                ((MaterialMockBaseField)_root).BulkAdd(body);
            }
            else
            {
                _root.Add(titleRow);
                _root.Add(body);
            }

            float marginTop = _config.MarginTop >= 0 ? _config.MarginTop : 2;
            float marginBottom = _config.MarginBottom >= 0 ? _config.MarginBottom : 0;

            _root.style.marginTop = marginTop;
            _root.style.marginBottom = marginBottom;

            if (_absPath.IndexOf(MaterialLayoutChain.Sep) >= 0
                && _eLayout.HasFlagFast(EMaterialLayout.Background)
                && _eLayout.HasFlagFast(EMaterialLayout.Title)
                && _eLayout.HasFlagFast(EMaterialLayout.TitleOut))
            {
                _root.style.marginLeft = 4;
            }

            #region NeedIndentCheck

            if (fancyBox
                || _eLayout.HasFlagFast(EMaterialLayout.Foldout)
                || _eLayout.HasFlagFast(EMaterialLayout.Collapse))
            {
                _root.RegisterCallback<AttachToPanelEvent>(_ => UIToolkitUtils.LoopCheckOutOfScoopFoldout(_root));
            }
            #endregion

            if (_conditions.Count > 0)
            {
                _tickables.Add(new MaterialConditionBinding(_conditions, _material, _root, ToggleBodyContainer));
            }

            return _root;

            IEnumerable<RichTextDrawer.RichTextChunk> TitleChunks(string suffix) =>
                RichTextDrawer.ParseRichXmlWithProvider(ShaderRichTextDsl.ToXml(_name) + suffix,
                    new RichTextDrawer.EmptyRichTextTagProvider(_name));

            TabToolbar SetupTabToolbar(bool hasExpand)
            {
                TabToolbar tabToolbar = _tabToolbar = new TabToolbar(_orderedKeys, hasExpand);

                tabToolbar.OnValueChangedAddListener(SetDisplayGroups);

                string saved = MaterialLayoutSessionState.GetTab(_shaderName, _absPath, "");
                string use = saved != "" && _orderedKeys.Contains(saved) ? saved : _orderedKeys[0];

                tabToolbar.SetValueWithoutNotification(use);
                UIToolkitUtils.OnAttachToPanelOnceWithEnsure(tabToolbar, () =>
                {
                    SetDisplayGroups(use);
                });
                return tabToolbar;
            }
        }

        private void SetDisplayGroups(string tab)
        {
            MaterialLayoutSessionState.SetTab(_shaderName, _absPath, tab ?? "");

            #region SetDisplayGroupsInternal

            _tabToolbar?.SetEnabled(true);
            foreach ((string groupId, List<VisualElement> visualElements) in _fieldToVisualElement)
            {
                bool display = tab == null || groupId == tab;
                visualElements.ForEach(visualElement =>
                    visualElement.style.display = display ? DisplayStyle.Flex : DisplayStyle.None);
            }
            #endregion
        }

        public override string ToString() => $"<MaterialLayoutGroup path={_absPath} layout={_eLayout}/>";
    }
}
#endif
