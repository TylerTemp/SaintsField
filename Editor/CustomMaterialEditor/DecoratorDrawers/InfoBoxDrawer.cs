using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("InfoBox")]
    public class InfoBoxDrawer: ISaintsMaterialDecorator
    {
        private readonly string _args;

        public InfoBoxDrawer(Init init)
        {
            _args = init.AttrArgs;
        }

        public bool IsBelow() => false;

        public VisualElement CreateElement()
        {
            return new HelpBox(_args, HelpBoxMessageType.Warning);
        }
    }
}
