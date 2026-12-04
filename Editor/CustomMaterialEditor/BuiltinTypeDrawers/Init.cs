#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using UnityEditor;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public readonly struct Init
    {
        public readonly string AttrArgs;
        public readonly SaintsMaterialEditor Editor;
        public readonly MaterialProperty Prop;
        public readonly IReadOnlyList<DecoratorInfo> DecoratorInfos;

        public Init(string attrArgs, SaintsMaterialEditor editor, MaterialProperty prop, IReadOnlyList<DecoratorInfo> decoratorInfos)
        {
            AttrArgs = attrArgs;
            Editor = editor;
            Prop = prop;
            DecoratorInfos = decoratorInfos;
        }
    }
}
#endif
