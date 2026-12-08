#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("BelowText")]
    public class BelowTextDrawer: AboveTextDrawer
    {
        public BelowTextDrawer(Init init) : base(init)
        {
        }

        public override bool IsBelow() => true;

    }
}
#endif
