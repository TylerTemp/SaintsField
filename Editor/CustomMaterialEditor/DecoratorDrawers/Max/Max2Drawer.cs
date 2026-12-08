#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.Max
{
    [SaintsMaterialDecorator("Max2")]
    public class Max2Drawer: MaxBaseDrawer
    {
        public Max2Drawer(Init init) : base(init)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }

            (PropTypeValue, MaxValue, ErrorMessage) = InitProp(init.Editor, init.Prop, 2, init.AttrArgs);
        }

        protected override int Index() => 2;
    }
}
#endif
