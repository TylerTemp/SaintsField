using UnityEditor.PackageManager;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.Min
{
    [SaintsMaterialDecorator("Min")]
    public class Min0Drawer: MinBaseDrawer
    {
        public Min0Drawer(Init init) : base(init)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }

            (PropTypeValue, MinValue, ErrorMessage) = InitProp(init.Editor, init.Prop, 0, init.AttrArgs);
        }

        protected override int Index() => 0;
    }
}
