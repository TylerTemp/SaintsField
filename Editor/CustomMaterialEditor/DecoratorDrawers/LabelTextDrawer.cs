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
            string label = Utils.ToRichText(init.AttrArgs, init.Prop.displayName);

            UIToolkitUtils.OnAttachToPanelOnceWithEnsure(init.Root, () =>
            {
                init.Root.Q<BuiltinTypeDrawer>().SetLabel(label);
            });
        }

        public bool IsBelow() => false;

        public VisualElement CreateElement() => null;
    }
}
