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
