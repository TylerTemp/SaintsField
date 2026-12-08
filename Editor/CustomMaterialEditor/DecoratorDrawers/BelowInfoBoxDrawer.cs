#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("BelowInfoBox")]
    public class BelowInfoBoxDrawer: InfoBoxDrawer
    {
        public override bool IsBelow() => true;

        public BelowInfoBoxDrawer(Init init) : base(init)
        {
        }
    }
}
#endif
