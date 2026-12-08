#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.Min
{
    [SaintsMaterialDecorator("Min2")]
    public class Min2Drawer: MinBaseDrawer
    {
        public Min2Drawer(Init init) : base(init)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }

            (PropTypeValue, MinValue, ErrorMessage) = InitProp(init.Editor, init.Prop, 2, init.AttrArgs);
        }

        protected override int Index() => 2;
    }
}
#endif
