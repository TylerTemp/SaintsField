using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("LabelText")]
    public class LabelTextDrawer: ISaintsMaterialDecorator
    {
        public LabelTextDrawer(Init init)
        {
            init.Drawer?.SetLabel(Utils.ToXml(init.AttrArgs));
        }

        public bool IsBelow() => false;

        public void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
        }

        public VisualElement CreateElement() => null;
    }
}
