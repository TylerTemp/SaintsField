#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.Conditions
{
    public enum EMaterialConditionKind
    {
        Show,
        Hide,
        Disable,
        Enable,
    }

    public enum EMaterialConditionSource
    {
        Texture,
        Keyword,
    }
}
#endif
