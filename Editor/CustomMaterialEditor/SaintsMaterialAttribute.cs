#if UNITY_6000_1_OR_NEWER
using System;

namespace SaintsField.Editor.CustomMaterialEditor
{
    public class SaintsMaterialAttribute: Attribute
    {
        public readonly string Name;

        public SaintsMaterialAttribute(string name)
        {
            Name = name;
        }
    }
}
#endif
