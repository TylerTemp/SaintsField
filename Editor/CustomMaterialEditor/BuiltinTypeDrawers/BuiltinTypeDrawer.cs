#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public abstract class BuiltinTypeDrawer: BuiltinDrawer
    {
        public abstract void SetLabel(string xml);
    }
}
#endif
