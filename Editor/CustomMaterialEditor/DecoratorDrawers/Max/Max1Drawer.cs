namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.Max
{
    [SaintsMaterialDecorator("Max1")]
    public class Max1Drawer: MaxBaseDrawer
    {
        public Max1Drawer(Init init) : base(init)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }

            (PropTypeValue, MaxValue, ErrorMessage) = InitProp(init.Editor, init.Prop, 1, init.AttrArgs);
        }

        protected override int Index() => 1;
    }
}
