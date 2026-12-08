#if UNITY_6000_1_OR_NEWER
using System;

namespace SaintsField.Editor.CustomMaterialEditor.Layout
{
    [Flags]
    public enum EMaterialLayout
    {
        Vertical = 0,
        Horizontal = 1,
        Background = 1 << 1,
        TitleOut = 1 << 2,
        Foldout = 1 << 3,
        Collapse = 1 << 4,
        Tab = 1 << 5,
        Title = 1 << 6,

        LabelField = 1 << 7,

        TitleBox = Background | Title | TitleOut,
        FoldoutBox = Background | Title | TitleOut | Foldout,
        CollapseBox = Background | Title | TitleOut | Collapse,
    }

    public static class EMaterialLayoutExtensions
    {
        public static bool HasFlagFast(this EMaterialLayout lhs, EMaterialLayout rhs) => (lhs & rhs) != 0;
    }
}
#endif
