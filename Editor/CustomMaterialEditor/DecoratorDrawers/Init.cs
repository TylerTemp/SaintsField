#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers;
using UnityEditor;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    public readonly struct Init
    {
        public readonly string AttrArgs;
        public readonly SaintsMaterialEditor Editor;
        public readonly MaterialProperty Prop;
        public readonly IReadOnlyList<DecoratorInfo> DecoratorInfos;

        public readonly BuiltinTypeDrawer Drawer;


        public Init(string attrArgs, SaintsMaterialEditor editor, MaterialProperty prop, IReadOnlyList<DecoratorInfo> decoratorInfos, BuiltinTypeDrawer drawer)
        {
            AttrArgs = attrArgs;
            Editor = editor;
            Prop = prop;
            DecoratorInfos = decoratorInfos;
            Drawer = drawer;
        }
    }
}
#endif
