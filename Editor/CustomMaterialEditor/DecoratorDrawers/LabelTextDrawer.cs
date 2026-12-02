using SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers;
using SaintsField.Editor.Utils;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("LabelText")]
    public class LabelTextDrawer: ISaintsMaterialDecorator
    {
        public LabelTextDrawer(Init init)
        {
            UIToolkitUtils.OnAttachToPanelOnceWithEnsure(init.Root, () =>
            {
                init.Root.Q<BuiltinTypeDrawer>().SetLabel(init.AttrArgs);
            });
        }

        public bool IsBelow() => false;

        public VisualElement CreateElement() => null;
    }
}
