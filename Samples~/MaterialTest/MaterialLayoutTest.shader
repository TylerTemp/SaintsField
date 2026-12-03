// Declaration-only test shader for the material editor layout system.
// Rendering is entirely delegated to the FallBack shader below.
//
// ShaderLab has no path separator available: `/` is illegal, and `.` and `_` both
// belong to ShaderRichTextDsl. So nesting comes from attribute stacking instead:
//   [LayoutStart(Name, Type)]  pushes a group (Type is optional, `.` separated flags)
//   [LayoutPop]                pops exactly one level
//   [LayoutEnd]                clears the whole stack
// Markers always ride the property that follows them, so the last property of a group
// carries the next group's markers. A marker after the final property has nowhere to live.
Shader "SaintsField/Samples/MaterialLayoutTest"
{
    Properties
    {
        // plain root field, before any group
        _Head ("Head (root)", Float) = 0

        // nesting by attribute stacking, plus LabelText on a property inside a group
        [LayoutStart(Outer, TitleBox)]
        _O1 ("Outer 1", Color) = (1,1,1,1)

        [LabelText(_color.red.Renamed_. in group)]
        _O2 ("Outer 2", Color) = (0,1,0,1)

        [LayoutStart(Inner, FoldoutBox)]
        _I1 ("Inner 1", Float) = 1
        _I2 ("Inner 2", Float) = 2

        // pop one level: back to Outer. Inner is NOT reused here.
        [LayoutPop]
        _O3 ("Outer 3 (after pop)", Float) = 3

        // reuse rule: the same name under the same parent reopens the same group,
        // so _I3 joins _I1 and _I2 inside Inner
        [LayoutStart(Inner)]
        _I3 ("Inner 3 (reused group)", Float) = 4

        // clear the whole stack
        [LayoutEnd]
        _Root2 ("Root again", Float) = 5

        // tabs: the children of a Tab group are themselves groups
        [LayoutStart(Tabs, Tab)]
        [LayoutStart(PageA)]
        _A1 ("A 1", Float) = 0
        _A2 ("A 2", Color) = (1,0,0,1)

        [LayoutPop]
        [LayoutStart(PageB)]
        _B1 ("B 1", Range(0,10)) = 5

        [LayoutPop]
        [LayoutStart(PageC, FoldoutBox)]
        _C1 ("C 1 (nested box inside a tab)", Vector) = (1,2,3,4)

        // horizontal
        [LayoutEnd]
        [LayoutStart(Row, Horizontal)]
        _H1 ("H 1", Float) = 0
        _H2 ("H 2", Float) = 0

        // LabelField plus Horizontal: `.` stands in for the `|` ShaderLab cannot hold
        [LayoutEnd]
        [LayoutStart(Pair, LabelField.Horizontal)]
        _P1 ("P 1", Float) = 0
        _P2 ("P 2", Float) = 0

        // collapsed by default, with decorators inside the group
        [LayoutEnd]
        [LayoutStart(Collapsed, CollapseBox)]
        [InfoBox(decorator inside a group)]
        [BelowInfoBox(and a below one)]
        _K1 ("K 1", Float) = 0

        // rich-text group title, plus an unknown layout token: expect exactly one
        // warning for `Bogus`, and TitleBox still applied
        [LayoutEnd]
        [LayoutStart(_color.FF8800.Fancy Title_., TitleBox.Bogus)]
        _F1 ("F 1", Float) = 0

        // markers on a hidden property must still apply: _Tail lands back at root
        [LayoutEnd]
        [HideInInspector] _Hidden ("hidden (should NOT appear)", Float) = 0
        _Tail ("Tail (root, after the hidden LayoutEnd)", Float) = 0
    }

    FallBack "Universal Render Pipeline/Unlit"
    CustomEditor "SaintsField.Editor.CustomMaterialEditor.SaintsMaterialEditor"
}
