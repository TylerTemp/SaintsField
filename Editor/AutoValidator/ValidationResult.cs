using System.Collections.Generic;

namespace SaintsField.Editor.AutoValidator
{
    public sealed class ValidationResult
    {
        public string globalId;
        public string name;
        public string target;
        public string targetType;
        public readonly List<ValidationCheck> validate = new List<ValidationCheck>();
        public readonly List<ValidationResult> subResults = new List<ValidationResult>();

        internal static ValidationResult GroupError(string path, string type, string error)
        {
            return new ValidationResult
            {
                globalId = "",
                name = path,
                target = path,
                targetType = type,
                validate =
                {
                    new ValidationCheck
                    {
                        validateType = "Execution",
                        validateSource = "AutoValidator",
                        validateMessage = "",
                        executeErrorMessage = error,
                    },
                },
            };
        }
    }
}
