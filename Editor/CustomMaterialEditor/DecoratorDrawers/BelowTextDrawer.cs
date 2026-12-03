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
