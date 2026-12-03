// Declaration-only test shader: no HLSL, no logic.
// Rendering is entirely delegated to the FallBack shader below.
// The properties exist purely so the material inspector has something to draw.
Shader "SaintsField/Samples/MaterialIntegerTest"
{
    Properties
    {
        // ---- the six ShaderPropertyType members ----

        [InfoBox(_color.red.Hi there_., warning)]
        [BelowInfoBox(It is a long ride, for people with nothing to think about)]
        [LabelText(_color.red.Color_. _b..rich_.)]
        _ColorValue ("Color (Color)", Color) = (0.2, 0.6, 1, 1)

        // LabelText takes the same DSL as InfoBox: nested tags, hex colors and
        // escaped commas. Note it is only honored by drawers that own a rich
        // label (Color, and the IMGUI fallback); Float/Range/Int/Vector ignore it.
        [LabelText(_color.FF8800._b..Tint_._. _size.10.r_, g_, b_, a_.)]
        _LabelTextDsl ("Label Text DSL", Color) = (1, 1, 1, 1)

        [InfoBox(Hi_, there_, my dear, info)]
        _EscapedCommas ("Escaped Commas", Float) = 0

        [InfoBox(_color.FF8800.hex_. then _MainTex and 3.14, error)]
        _HexAndLiterals ("Hex And Literals", Float) = 0

        [InfoBox(_b..bold_. plus _size.16.big_., none)]
        _PassThroughTags ("Pass Through Tags", Float) = 0
//        _VectorValue ("Vector (Vector)", Vector) = (1, 2, 3, 4)
//        _FloatValue ("Float (Float)", Float) = 1.5
//        _RangeValue ("Range (Range)", Range(0, 10)) = 2.5
//        _IntValue ("Int (Int)", Integer) = 4
//        _IntValue2 ("Int2", Integer) = 9
//        // falls to MakeIMGUIFallbackField: a texture carries the
//        // tiling/offset sub-UI, which has no UI Toolkit equivalent.
//        // named _BaseMap so the URP Unlit FallBack actually samples it.
//        _BaseMap ("Texture 2D (Texture)", 2D) = "white" {}
//
//        // ---- remaining texture dimensions: all still ShaderPropertyType.Texture,
//        //      distinguished only by MaterialProperty.textureDimension ----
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
    }

    FallBack "Universal Render Pipeline/Unlit"
//    CustomEditor "SaintsField.Editor.SaintsMaterialEditor"
}
