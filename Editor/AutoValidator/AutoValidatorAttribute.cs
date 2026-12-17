using System;

namespace SaintsField.Editor.AutoValidator
{
    [AttributeUsage(AttributeTargets.Method)]
    public class AutoValidatorAttribute: Attribute
    {
        public readonly Type AttributeType;

        public AutoValidatorAttribute(Type attributeType)
        {
            AttributeType = attributeType;
        }
    }
}
