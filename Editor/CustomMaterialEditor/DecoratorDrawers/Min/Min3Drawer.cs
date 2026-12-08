#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.Min
{
    [SaintsMaterialDecorator("Min3")]
    public class Min3Drawer: MinBaseDrawer
    {
        public Min3Drawer(Init init) : base(init)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }

            (PropTypeValue, MinValue, ErrorMessage) = InitProp(init.Editor, init.Prop, 3, init.AttrArgs);
        }

        protected override int Index() => 3;
    }
}
#endif
