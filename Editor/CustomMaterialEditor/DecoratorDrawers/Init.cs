using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    public readonly struct Init
    {
        public readonly string AttrArgs;
        public readonly SaintsMaterialEditor Editor;
        public readonly MaterialProperty Prop;
        public readonly IReadOnlyList<DecoratorInfo> DecoratorInfos;
        public readonly VisualElement Root;


        public Init(string attrArgs, SaintsMaterialEditor editor, MaterialProperty prop, IReadOnlyList<DecoratorInfo> decoratorInfos, VisualElement root)
        {
            AttrArgs = attrArgs;
            Editor = editor;
            Prop = prop;
            DecoratorInfos = decoratorInfos;
            Root = root;
        }
    }
}
