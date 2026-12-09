#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("Tooltip")]
    // ReSharper disable once UnusedType.Global
    public class TooltipDrawer: ISaintsMaterialDecorator
    {
        private readonly bool _error;

        public TooltipDrawer(Init init)
        {
            _error = init.Drawer == null;
            if(!_error)
            {
                init.Drawer!.tooltip = string.IsNullOrEmpty(init.AttrArgs)? "": Utils.ToXml(init.AttrArgs);
            }
        }

        public bool IsBelow() => false;

        public void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
        }

        public VisualElement CreateElement()
        {
            return _error
                ? new HelpBox($"Target field not found. Please put ToolTip directly above the target field.",
                    HelpBoxMessageType.Error)
                : null;
        }
    }
}
#endif
