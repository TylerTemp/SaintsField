#if UNITY_6000_1_OR_NEWER
using System;

namespace SaintsField.Editor.CustomMaterialEditor
{
    public class SaintsMaterialDecoratorAttribute: Attribute
    {
        public readonly string Name;

        public SaintsMaterialDecoratorAttribute(string name)
        {
            Name = name;
        }
    }
}
#endif
