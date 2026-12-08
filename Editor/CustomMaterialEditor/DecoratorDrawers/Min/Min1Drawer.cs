#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.Min
{
    [SaintsMaterialDecorator("Min1")]
    public class Min1Drawer: MinBaseDrawer
    {
        public Min1Drawer(Init init) : base(init)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }

            (PropTypeValue, MinValue, ErrorMessage) = InitProp(init.Editor, init.Prop, 1, init.AttrArgs);
        }

        protected override int Index() => 1;
    }
}
#endif
