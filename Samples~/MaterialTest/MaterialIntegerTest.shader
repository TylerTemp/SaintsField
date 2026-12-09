// Inspector test shader. The preview is green when _MY_CUSTOM_KEYWORD is enabled,
// and grey when it is disabled, multiplied by the texture, tint and intensity.
Shader "SaintsField/Samples/MaterialIntegerTest"
{
    Properties
    {
//        [InfoBox(_color.red.Check the tint_., warning)]
//        [LabelText(_color.FF8800._b..Tint_._. _size.10.r_, g_, b_, a_.)]
//        [AboveText(_i..Choose a color)]
//        [BelowText(Hi_, there)]
//        _Tint ("Tint", Color) = (1, 1, 1, 1)
//
//        [Tooltip(_color.yellow.Warning_. This changes the brightness)]
//        _Intensity ("Intensity", Float) = 1
//
//        [LabelText(_color.FF8800._b..Tint_._.)]
//        _Color ("Color", Color) = (1, 1, 1, 1)
//
//        [AboveText(_b..Choose a color_.)]
//        [BelowText(Hi_, there)]
//        _TintText ("Tint", Color) = (1, 1, 1, 1)
//
//
//        [InfoBox(_color.red.Check the tint_., warning)]
//        [BelowInfoBox(This color is multiplied with the texture, info)]
//        _TintBox ("Tint", Color) = (1, 1, 1, 1)
//
//        [Min(0)]
//        [Max(10)]
//        _IntensityMinMax ("Intensity", Float) = 1
//
//        _UpperBound ("Upper Bound", Float) = 5
//
//        [Min(_2.5)]
//        [Max(_UpperBound)]
//        _Value ("Value", Float) = 0
//
//        [Min(0)] [Max(1)]
//        [Min1(0)] [Max1(2)]
//        [Min2(0)] [Max2(3)]
//        [Min3(0)] [Max3(4)]
//        _Limits ("Limits", Vector) = (0, 0, 0, 0)
//
//        [MinMaxSlider(_5, 5)]
//        _Distance ("Distance", Vector) = (-2, 2, 0, 0)
//
//        _LowerBound ("Lower Bound", Float) = 0
//        _UpperBound2 ("Upper Bound", Float) = 10
//
//        [MinMaxSlider(_LowerBound, _UpperBound2)]
//        _DynamicDistance ("Dynamic Distance", Vector) = (2, 8, 0, 0)
//
//        [Vector2] _Offset ("Offset", Vector) = (0, 0, 0, 0)
//        [Vector3] _Direction ("Direction", Vector) = (0, 1, 0, 0)
//
//        [SingleLine]
//        _SingleBaseMap ("Base Map", 2D) = "white" {}
//

//        _PreValue ("Original Value", Float) = 0

        [FormerlySerializedAs(_PreValue)]
        _NewValue ("Updated Value", Float) = 0
//
//        _PreMap ("PreMap 2D (Texture)", 2D) = "white" {}
//
//        [FormerlySerializedAs(_PreMap)]
//        _NewMap ("NewMap 2D (Texture)", 2D) = "white" {}
//
//        _DetailMap ("Detail Map", 2D) = "" {}
//        [Toggle(_MY_CUSTOM_KEYWORD)] _UseDetail ("Use Detail", Float) = 0
//
//        [ShowIf(texture._DetailMap, keyword._MY_CUSTOM_KEYWORD)]
//        _DetailStrength ("Detail Strength", Range(0, 1)) = 1
//
//        [HideIf(texture._DetailMap)]
//        _FallbackColor ("Fallback Color", Color) = (1, 1, 1, 1)
//
//        [EnableIf(keyword._MY_CUSTOM_KEYWORD)]
//        _DetailScale ("Detail Scale", Float) = 1
//
//        [DisableIf(texture._DetailMap, keyword._MY_CUSTOM_KEYWORD)]
//        _FallbackStrength ("Fallback Strength", Float) = 1

//        [LayoutStart(Surface, TitleBox)]
//        _Tint ("Tint", Color) = (1, 1, 1, 1)
//
//        [LayoutStart(Details, FoldoutBox)]
//        _DetailMap ("Detail Map", 2D) = "" {}
//
//        [LayoutPop]
//        _Intensity ("Intensity", Float) = 1
//
//        [LayoutStart(Details)]
//        _DetailStrength ("Detail Strength", Float) = 1
//
//        [LayoutEnd]
//        _Outside ("Outside", Float) = 0

//        [LayoutStart(Settings, Horizontal.TitleBox)]
//        _Metallic ("Metallic", Range(0, 1)) = 0
//        _Smoothness ("Smoothness", Range(0, 1)) = 0.5
//
//        [LayoutEnd]
//        _Outside ("Outside", Float) = 0

//        [LayoutStart(Settings, Tab)]
//        [LayoutStart(_icon.AudioSpatializerMicrosoft Icon.Surface)]
//        _Tint ("Tint", Color) = (1, 1, 1, 1)
//
//        [LayoutPop]
//        [LayoutStart(_icon.d_AudioEchoFilter Icon.Details)]
//        _DetailMap ("Detail Map", 2D) = "" {}
//
//        [LayoutPop]
//        [LayoutStart(_icon.d_AudioRandomContainer Icon.More)]
//        _Metallic ("Metallic", Range(0, 1)) = 0
//        _Smoothness ("Smoothness", Range(0, 1)) = 0.5
//
//        [LayoutEnd]
//        _Outside ("Outside", Float) = 0

//        _DetailMap ("Detail Map", 2D) = "" {}
//        [Toggle(_DETAIL_ON)] _UseDetail ("Use Detail", Float) = 0
//
//        [LayoutShowIf(texture._DetailMap)]
//        [LayoutEnableIf(keyword._DETAIL_ON)]
//        [LayoutStart(Details, FoldoutBox)]
//        _DetailStrength ("Detail Strength", Range(0, 1)) = 1
//        _DetailScale ("Detail Scale", Float) = 1
//
//        [LayoutEnd]
//        _Outside ("Outside", Float) = 0

//        [Tooltip(_Color.yellow.Warning_. This this tipped)]
//        _TestTooltip ("Has Tooltip", Float) = 0

//        [KeywordOn(_MY_CUSTOM_KEYWORD)]
//        [Toggle(_MY_CUSTOM_KEYWORD)] _TestToggle ("Toggle (original)", Float) = 0
//
//        [KeywordOff(_MY_CUSTOM_KEYWORD)] _BaseMap ("Texture 2D (Texture)", 2D) = "white" {}
//        [EnableIf(keyword._MY_CUSTOM_KEYWORD)] _enableIfKeyword ("Float (Float)", Float) = 1.5

        // Tint is extraProperty1 (beside the texture); Intensity is extraProperty2 (below).
//        [SingleLine] _BaseMap ("Texture 2D (Texture)", 2D) = "white" {}
//
//        [Space(5)]

//        [LayoutStart(MarginLeft Positive, TitleBox, 16)]
//        _LMarginPos ("MarginLeft +16", Float) = 0
//        [LayoutEnd]
//
//        [LayoutStart(MarginLeft Negative, TitleBox, _10)]
//        _LMarginNeg ("MarginLeft -10", Float) = 0
//        [LayoutEnd]
//
//        [LayoutStart(MarginLeft NoLayout, .8)]
//        _LMarginNoLayout ("MarginLeft -8 (no layoutType)", Float) = 0
//        [HideInInspector] _Tint ("Tint", Color) = (1, 1, 1, 1)
//        [HideInInspector] _Intensity ("Intensity", Range(0, 4)) = 1

//        // ---- the six ShaderPropertyType members ----
//
//        [InfoBox(_color.red.Hi there_., warning)]
//        [BelowInfoBox(This is a long drive, for someone with nothing to think about)]
//        [LabelText(_color.red.Color_. _b..rich_.)]
//        [AboveText(_color.red.Hi text.)]
//        [BelowText(_color.green.Hi below text.)]
//        _ColorValue ("Color (Color)", Color) = (0.2, 0.6, 1, 1)
//
//        [Toggle(_MY_CUSTOM_KEYWORD)] _TestToggle ("Toggle (original)", Float) = 0
//
//        [LabelText(_color.FF8800._b..Tint_._. _size.10.r_, g_, b_, a_.)]
//        _LabelTextDsl ("Label Text DSL", Color) = (1, 1, 1, 1)
//
//        [InfoBox(Hi_, there_, my dear, info)]
//        _EscapedCommas ("Escaped Commas", Float) = 0
//
//        [InfoBox(_color.FF8800.hex_. then _MainTex and 3.14, error)]
//        _HexAndLiterals ("Hex And Literals", Float) = 0
//
//        [InfoBox(_b..bold_. plus _size.16.big_., none)]
//        _PassThroughTags ("Pass Through Tags", Float) = 0
//        _VectorValue ("Vector (Vector)", Vector) = (1, 2, 3, 4)
//        _FloatValue ("Float (Float)", Float) = 1.5
//        _RangeValue ("Range (Range)", Range(0, 10)) = 2.5
//        _IntValue ("Int (Int)", Integer) = 4
//        _IntValue2 ("Int2", Integer) = 9
//
//        _BaseMap ("Texture 2D (Texture)", 2D) = "white" {}
//
//        _Tex3D ("Texture 3D", 3D) = "" {}
//        _TexCube ("Texture Cube", Cube) = "" {}
//        _Tex2DArray ("Texture 2D Array", 2DArray) = "" {}
//        _TexCubeArray ("Texture Cube Array", CubeArray) = "" {}
//
//        // ---- attributes the compiler folds into ShaderPropertyFlags
//        //      (read via prop.propertyFlags, NOT via GetPropertyAttributes) ----
//
//        [Header(SomeTextHere)]
//        [HDR] _HdrColor ("HDR (flag: HDR)", Color) = (1, 1, 1, 1)
//        [Gamma] _GammaFloat ("Gamma (flag: Gamma)", Float) = 1
//        [NoScaleOffset] _NoTilingMap ("No Tiling (flag: NoScaleOffset)", 2D) = "white" {}
//        [Normal] _NormalMap ("Normal (flag: Normal)", 2D) = "bump" {}
//        [PerRendererData] _PerRenderer ("Per Renderer (flag: PerRendererData)", Color) = (1, 1, 1, 1)
//        // display hints: storage stays Vector4, inspector shows fewer components
//        [Vector2] _Vec2Value ("Vector2 (flag: Vector2)", Vector) = (1, 2, 0, 0)
//        [Vector3] _Vec3Value ("Vector3 (flag: Vector3)", Vector) = (1, 2, 3, 0)
//        // should be skipped entirely by the HideInInspector test
//        [HideInInspector] _HiddenValue ("Hidden (should NOT appear)", Float) = 0
//
//        // ---- a drawer resolved by name through GetPropertyAttributes ----
//
//        // NOTE: [LabelText] resolves to nothing. The lookup only searches types derived
//        // from MaterialPropertyDrawer, and SaintsField's LabelTextAttribute is not one,
//        // so this is silently ignored - no warning, no error.
//        [LabelText]
//        [SaintsMaterialTest] _DrawerValue ("Custom Drawer (Float)", Float) = 0.25
//
//        // ---- decorators: many allowed, drawn above the field, do NOT suppress it ----
//
//        // built-in decorators, for comparison
//        // NOTE: attribute args must be single tokens - a space or hyphen here
//        // is a shader parse error, so no "Built-in decorators".
//        [Header(BuiltInDecorators)]
//        [Space(10)]
//        _AfterHeader ("After Header+Space (Float)", Float) = 1
//
//        // our own decorator, declaration order = draw order, field still drawn below
//        [SaintsMaterialNote(first)]
//        [SaintsMaterialNote(second)]
//        _TwoNotes ("Two Decorators (Float)", Float) = 2
//
//        // decorator + drawer on one property: note draws above, then the drawer
//        // takes the remaining height and suppresses the default field
//        [SaintsMaterialNote(withDrawer)]
//        [SaintsMaterialTest] _NoteAndDrawer ("Decorator + Drawer (Float)", Float) = 3
//
//        // ---- Horizontal: the group lays its properties out as a row ----
//        [LayoutEnd]
//        [LayoutStart(Layout Horizontal, Horizontal)]
//        _LHorz1 ("Horizontal 1", Float) = 0
//        _LHorzTex3D ("Texture 3D", 3D) = "" {}
//
//
//        // ---- Horizontal with a title box around it ----
//        [LayoutEnd]
//        [LayoutStart(Layout HorizontalBox, Horizontal.TitleBox)]
//        _LHorzBox1 ("Box 1", Float) = 0
//        _LHorzBox2 ("Box 2", Float) = 0
//
//        // ---- Horizontal holding groups instead of properties: each child group
//        //      is a column, and stacks its own properties vertically ----
//        [LayoutEnd]
//        [LayoutStart(Layout Columns, Horizontal)]
//        [LayoutStart(ColLeft, TitleBox)]
//        _LColL1 ("Left 1", Float) = 0
//        _LColL2 ("Left 2", Float) = 0
//
//        [LayoutPop]
//        [LayoutStart(ColRight, TitleBox)]
//        _LColR1 ("Right 1", Float) = 0
//        _LColR2 ("Right 2", Float) = 0
//
//        // ---- Title: a bold title row above the body ----
//        [LayoutEnd]
//        [LayoutStart(L Title, Title)]
//        _LTitle1 ("Title 1", Float) = 0
//
//        // ---- TitleOut: Title plus a separator line under it ----
//        [LayoutEnd]
//        [LayoutStart(Layout TitleOut, Title.TitleOut)]
//        _LTitleOut1 ("TitleOut 1", Float) = 0
//
//        // ---- Background: a box around the body, no title ----
//        [LayoutEnd]
//        [LayoutStart(Layout Background, Background)]
//        _LBg1 ("Background 1", Float) = 0
//
//        // ---- Foldout: expanded by default ----
//        [LayoutEnd]
//        [LayoutStart(Layout Foldout, Foldout)]
//        _LFold1 ("Foldout 1", Float) = 0
//        _LFold2 ("Foldout 2", Float) = 0
//
//        // ---- Collapse: same as Foldout, but closed by default ----
//        [LayoutEnd]
//        [LayoutStart(Layout Collapse, Collapse)]
//        _LColl1 ("Collapse 1", Float) = 0
//
//        // ---- LabelField: the group renders as one field row, group name on the
//        //      left, children on the right ----
//        [LayoutEnd]
//        [LayoutStart(Layout LabelField, LabelField)]
//        _LLabel1 ("x", Float) = 0
//        _LLabel2 ("y", Float) = 0
//
//        // ---- LabelField.Horizontal: the usual pairing ----
//        [LayoutEnd]
//        [LayoutStart(Layout Pair, LabelField.Horizontal)]
//        _LPair1 ("min", Float) = 0
//        _LPair2 ("max", Float) = 1
//
//        // ---- TitleBox == Title.TitleOut.Background ----
//        [LayoutEnd]
//        [LayoutStart(Layout TitleBox, TitleBox)]
//        _LTitleBox1 ("TitleBox 1", Float) = 0
//
//        // ---- FoldoutBox == TitleBox plus Foldout ----
//        [LayoutEnd]
//        [LayoutStart(Layout FoldoutBox, FoldoutBox)]
//        _LFoldBox1 ("FoldoutBox 1", Float) = 0
//
//        // ---- CollapseBox == TitleBox plus Collapse ----
//        [LayoutEnd]
//        [LayoutStart(Layout CollapseBox, CollapseBox)]
//        _LCollBox1 ("CollapseBox 1", Float) = 0
//
//        // ---- Tab: every direct child group becomes one tab page. Direct leaf
//        //      properties of the Tab group collapse into a single page named
//        //      after the group itself. ----
//        [LayoutEnd]
//        [LayoutStart(Layout Tab, Tab)]
//        [LayoutStart(PageA)]
//        _LTabA1 ("A 1", Float) = 0
//        _LTabA2 ("A 2", Color) = (1,0,0,1)
//
//        [LayoutPop]
//        [LayoutStart(PageB)]
//        _LTabB1 ("B 1", Range(0,10)) = 5
//
//        [LayoutPop]
//        [LayoutStart(PageC, FoldoutBox)]
//        _LTabC1 ("C 1 (a nested box inside a tab)", Vector) = (1,2,3,4)
//
//        // ---- nesting, LayoutPop and group reuse ----
//        [LayoutEnd]
//        [LayoutStart(Layout Outer, TitleBox)]
//        _LOuter1 ("Outer 1", Float) = 0
//
//        [LayoutStart(Layout Inner, FoldoutBox)]
//        _LInner1 ("Inner 1", Float) = 0
//
//        // one level back out: this lands in L_Outer, not L_Inner
//        [LayoutPop]
//        _LOuter2 ("Outer 2 (after pop)", Float) = 0
//
//        // the same name under the same parent reopens the same group, so this
//        // joins Inner 1 rather than making a second L_Inner
//        [LayoutStart(Layout Inner)]
//        _LInner2 ("Inner 2 (reused group)", Float) = 0
//
//        // ---- group titles take the same ShaderRichTextDsl as InfoBox/LabelText.
//        //      An unknown Type token warns once and is skipped, so TitleBox here
//        //      still applies. ----
//        [LayoutEnd]
//        [LayoutStart(_color.FF8800._b..Fancy Title_._., TitleBox.Bogus)]
//        _LFancy1 ("Fancy 1", Float) = 0
//
//        // ---- markers on a HideInInspector property still shape the tree, so
//        //      this LayoutEnd takes effect and _LTail lands back at root ----
//        [LayoutEnd]
//        [HideInInspector] _LHidden ("hidden (should NOT appear)", Float) = 0
//        _LTail ("Tail (root, after the hidden LayoutEnd)", Float) = 0
//
//        // =====================================================================
//        // LabelText on every BuiltinTypeDrawer, so each SetLabel override is
//        // exercised. The argument is the same ShaderRichTextDsl as InfoBox:
//        // `_tag.value.` opens, `_.` closes, `__` and `_,` escape.
//        // =====================================================================
//
//        [LayoutEnd]
//        [LayoutStart(L_LabelTextPerType, TitleBox)]
//
//        [LabelText(_color.red.Int_. relabeled)]
//        _LTInt ("Int (original)", Integer) = 1
//
//        [LabelText(_color.lime.Float_. relabeled)]
//        _LTFloat ("Float (original)", Float) = 1.5
//
//        [LabelText(_color.cyan.Range_. relabeled)]
//        _LTRange ("Range (original)", Range(0, 10)) = 2.5
//
//        [LabelText(_color.FF8800._b..Color_._. relabeled)]
//        _LTColor ("Color (original)", Color) = (0.2, 0.6, 1, 1)
//
//        [LabelText(_color.yellow.Vector4_. relabeled)]
//        _LTVector4 ("Vector4 (original)", Vector) = (1, 2, 3, 4)
//
//        [LabelText(_color.yellow.Vector3_. relabeled)]
//        [Vector3] _LTVector3 ("Vector3 (original)", Vector) = (1, 2, 3, 0)
//
//        [LabelText(_color.yellow.Vector2_. relabeled)]
//        [Vector2] _LTVector2 ("Vector2 (original)", Vector) = (1, 2, 0, 0)
//
//        [LabelText(_color.magenta.Texture_. relabeled)]
//        _LTTexture ("Texture (original)", 2D) = "white" {}
//
//        // [Toggle] resolves to Unity's MaterialToggleDrawer, so this one goes
//        // through WrapIMGUIDrawer: the rich label can not reach IMGUI, so it is
//        // drawn as a Label above the container only while in a horizontal layout,
//        // and flattened into the IMGUI GUIContent otherwise.
//        [LabelText(_color.red.Toggle_. relabeled _b..IMGUI_.)]
//        [Toggle(_LT_TOGGLE_ON)] _LTToggle ("Toggle (original)", Float) = 0
//
//        // ---- the same thing inside a horizontal group, where every drawer has
//        //      to move its label out of the inspector wide label column ----
//        [LayoutEnd]
//        [LayoutStart(L_LabelTextHorizontal, Horizontal.TitleBox)]
//
//        [LabelText(_color.red.H Float_.)]
//        _LTHFloat ("H Float", Float) = 0
//
//        [LabelText(_color.lime.H Color_.)]
//        _LTHColor ("H Color", Color) = (1, 1, 1, 1)
//
//        [LabelText(_color.yellow.H Vector2_.)]
//        [Vector2] _LTHVector2 ("H Vector2", Vector) = (1, 2, 0, 0)
//
//        [LabelText(_color.cyan.H Toggle_.)]
//        [Toggle(_LT_HTOGGLE_ON)] _LTHToggle ("H Toggle", Float) = 0
//
//        // =====================================================================
//        // Conditions. Every argument carries its own source prefix, so one
//        // attribute can mix the two:
//        //   texture._Name   true when that shader property holds a texture
//        //   keyword._NAME   true when Material.IsKeywordEnabled(_NAME)
//        // Any other prefix, or an argument with no `.`, throws.
//        // Inside one attribute ShowIf and DisableIf AND their arguments, HideIf
//        // and EnableIf OR them. Two ShowIf on one property OR with each other.
//        // =====================================================================
//
//        [LayoutEnd]
//        [LayoutStart(Cond Drivers, TitleBox)]
//        _CondTexA ("Driver Texture A", 2D) = "" {}
//        _CondTexB ("Driver Texture B", 2D) = "" {}
//        [Toggle(_COND_KEYWORD)] _CondToggle ("Driver Keyword _COND_KEYWORD", Float) = 0
//        // a hidden texture is a legal driver: the lookup covers hidden properties
//        [HideInInspector] _CondHiddenTex ("Hidden Driver Texture", 2D) = "" {}
//
//        [LayoutEnd]
//        [LayoutStart(Cond, TitleBox)]
//
//        // 1. single condition
//        [ShowIf(texture._CondTexA)]
//        _CondShowSingle ("Show: A assigned", Float) = 0
//
//        // 2. AND inside one attribute
//        [ShowIf(texture._CondTexA, texture._CondTexB)]
//        _CondShowAnd ("Show: A and B assigned", Float) = 0
//
//        // 3. OR across two attributes: (A and B) or keyword
//        [ShowIf(texture._CondTexA, texture._CondTexB)]
//        [ShowIf(keyword._COND_KEYWORD)]
//        _CondShowOr ("Show: (A and B) or keyword", Float) = 0
//
//        // 4. texture and keyword mixed inside one attribute, so AND across sources
//        [ShowIf(texture._CondTexA, keyword._COND_KEYWORD)]
//        _CondShowMixed ("Show: A assigned and keyword on", Float) = 0
//
//        // 5. HideIf is OR: gone as soon as either is assigned
//        [HideIf(texture._CondTexA, texture._CondTexB)]
//        _CondHide ("Hide: A or B assigned", Float) = 0
//
//        // 6. EnableIf is OR: greyed out until at least one is assigned
//        [EnableIf(texture._CondTexA, texture._CondTexB)]
//        _CondEnable ("Enable: A or B assigned", Float) = 0
//
//        // 7. DisableIf is AND: greyed out only while both are assigned
//        [DisableIf(texture._CondTexA, texture._CondTexB)]
//        _CondDisable ("Disable: A and B assigned", Float) = 0
//
//        // 8. keyword driven by the [Toggle] above
//        [DisableIf(keyword._COND_KEYWORD)]
//        _CondDisableKeyword ("Disable: keyword on", Float) = 0
//
//        // 9. a hidden property as the driver
//        [ShowIf(texture._CondHiddenTex)]
//        _CondShowHidden ("Show: hidden driver assigned", Float) = 0
//
//        // 10. LayoutShowIf before [LayoutStart] lands on the group, ShowIf
//        //     lands on the property: the group needs A, this field needs the
//        //     keyword on top of that
//        [LayoutEnd]
//        [LayoutShowIf(texture._CondTexA)]
//        [LayoutStart(Cond Group, FoldoutBox)]
//        [ShowIf(keyword._COND_KEYWORD)]
//        _CondInGroup1 ("In group, keyword gated", Float) = 0
//        _CondInGroup2 ("In group, always", Float) = 0
//
//        // 11. the group body greys out while B is assigned, its title stays usable
//        [LayoutEnd]
//        [LayoutDisableIf(texture._CondTexB)]
//        [LayoutStart(Cond Group Disable, TitleBox)]
//        _CondGroupDisabled ("Group body disabled when B assigned", Float) = 0

//        [Min(2)]
//        _MinInt ("Min Int (>= 2)", Integer) = 5
//
//        [Min(1.5)]
//        _MinFloat ("Min Float (>= 1.5)", Float) = 3.0
//
//        [Min(2.5)]
//        _MinRange ("Min Range (>= 2.5)", Range(0, 10)) = 5.0
//
//        [Min(1)]
//        [Min1(2)]
//        [Min2(3)]
//        [Min3(4)]
//        _MinVector4 ("Min Vector4 (1, 2, 3, 4)", Vector) = (5, 5, 5, 5)
//
//        [Min(1)]
//        [Min1(2)]
//        [Min2(3)]
//        [Vector3] _MinVector3 ("Min Vector3 (1, 2, 3)", Vector) = (5, 5, 5, 0)
//
//        [Min(1)]
//        [Min1(2)]
//        [Vector2] _MinVector2 ("Min Vector2 (1, 2)", Vector) = (5, 5, 0, 0)
//
//        [Min(0.1)]
//        [Min1(0.2)]
//        [Min2(0.3)]
//        [Min3(0.5)]
//        _MinColor ("Min Color (0.1, 0.2, 0.3, 0.5)", Color) = (1, 1, 1, 1)
//
//        [Min(_2.5)]
//        _MinNegFloat ("Min Neg Float (>= -2.5)", Float) = 0
//
//        _MinBoundProp ("Min Bound Driver (Float)", Float) = -1.5
//        [Min(_MinBoundProp)]
//        _MinByProp ("Min By Prop (>= _MinBoundProp)", Float) = 0
//
//        [Max(10)]
//        _MaxInt ("Max Int (<= 10)", Integer) = 5
//
//        [Max(5.5)]
//        _MaxFloat ("Max Float (<= 5.5)", Float) = 3.0
//
//        [Max(7.5)]
//        _MaxRange ("Max Range (<= 7.5)", Range(0, 10)) = 5.0
//
//        [Max(1)]
//        [Max1(2)]
//        [Max2(3)]
//        [Max3(4)]
//        _MaxVector4 ("Max Vector4 (1, 2, 3, 4)", Vector) = (0, 0, 0, 0)
//
//        [Max(1)]
//        [Max1(2)]
//        [Max2(3)]
//        [Vector3] _MaxVector3 ("Max Vector3 (1, 2, 3)", Vector) = (0, 0, 0, 0)
//
//        [Max(1)]
//        [Max1(2)]
//        [Vector2] _MaxVector2 ("Max Vector2 (1, 2)", Vector) = (0, 0, 0, 0)
//
//        [Max(0.9)]
//        [Max1(0.8)]
//        [Max2(0.7)]
//        [Max3(0.5)]
//        _MaxColor ("Max Color (0.9, 0.8, 0.7, 0.5)", Color) = (0.2, 0.2, 0.2, 0.2)
//
//        [Max(_1.5)]
//        _MaxNegFloat ("Max Neg Float (<= -1.5)", Float) = -3
//
//        _MaxBoundProp ("Max Bound Driver (Float)", Float) = 4.5
//        [Max(_MaxBoundProp)]
//        _MaxByProp ("Max By Prop (<= _MaxBoundProp)", Float) = 2
//
//        [MinMaxSlider(0, 10)]
//        _MinMaxConst ("MinMax Const (0..10)", Vector) = (2, 8, 0, 0)
//
//        [MinMaxSlider(_5, 5)]
//        _MinMaxNegInt ("MinMax Neg (-5..5)", Vector) = (-2, 3, 0, 0)
//
//        [MinMaxSlider(_1.5, 2.5)]
//        _MinMaxNegFloat ("MinMax Neg Float (-1.5..2.5)", Vector) = (-0.5, 1.5, 0, 0)
//
//        _MinMaxMinInt ("MinMax Bound Min (Int)", Integer) = -10
//        _MinMaxMaxInt ("MinMax Bound Max (Int)", Integer) = 10
//        [MinMaxSlider(_MinMaxMinInt, _MinMaxMaxInt)]
//        _MinMaxIntBounds ("MinMax (Int bounds)", Vector) = (-3, 4, 0, 0)
//
//        _MinMaxMinFloat ("MinMax Bound Min (Float)", Float) = -5.5
//        _MinMaxMaxRange ("MinMax Bound Max (Range)", Range(0, 20)) = 10
//        [MinMaxSlider(_MinMaxMinFloat, _MinMaxMaxRange)]
//        _MinMaxFloatRangeBounds ("MinMax (Float & Range bounds)", Vector) = (-1, 5, 0, 0)
//
//        [MinMaxSlider(_2, _MinMaxMaxRange)]
//        _MinMaxConstAndField ("MinMax (-2..Range)", Vector) = (0, 5, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _ _MY_CUSTOM_KEYWORD

            #include "UnityCG.cginc"

            sampler2D _BaseMap;
            float4 _BaseMap_ST;
            half4 _Tint;
            half _Intensity;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(float4 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(position);
                output.uv = TRANSFORM_TEX(uv, _BaseMap);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 color = tex2D(_BaseMap, input.uv) * _Tint;
                color.rgb *= _Intensity;
                #if defined(_MY_CUSTOM_KEYWORD)
                    return color * half4(0.2, 0.8, 0.3, 1);
                #else
                    return color * half4(0.5, 0.5, 0.5, 1);
                #endif
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Unlit"
}
