namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("KeywordOff")]
    public class KeywordOffDrawer: KeywordOnDrawer
    {
        public override bool Reverse => true;

        public KeywordOffDrawer(Init init) : base(init)
        {
        }
    }
}
