#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("LabelText")]
    // ReSharper disable once UnusedType.Global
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
#endif
