#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.Max
{
    [SaintsMaterialDecorator("Max3")]
    public class Max3Drawer: MaxBaseDrawer
    {
        public Max3Drawer(Init init) : base(init)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }

            (PropTypeValue, MaxValue, ErrorMessage) = InitProp(init.Editor, init.Prop, 3, init.AttrArgs);
        }

        protected override int Index() => 3;
    }
}
#endif
