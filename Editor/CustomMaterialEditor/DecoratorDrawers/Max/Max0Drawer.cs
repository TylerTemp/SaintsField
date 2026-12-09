#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.Max
{
    [SaintsMaterialDecorator("Max")]
    // ReSharper disable once UnusedType.Global
    public class Max0Drawer: MaxBaseDrawer
    {
        public Max0Drawer(Init init) : base(init)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }

            (PropTypeValue, MaxValue, ErrorMessage) = InitProp(init.Editor, init.Prop, 0, init.AttrArgs);
        }

        protected override int Index() => 0;
    }
}
#endif
