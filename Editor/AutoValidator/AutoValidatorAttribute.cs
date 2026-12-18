using System;

namespace SaintsField.Editor.AutoValidator
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class AutoValidatorAttribute: Attribute
    {
        public readonly Type AttributeType;
        public bool ValidateArray { get; set; }

        public AutoValidatorAttribute(Type attributeType)
        {
            AttributeType = attributeType;
        }
    }
}
