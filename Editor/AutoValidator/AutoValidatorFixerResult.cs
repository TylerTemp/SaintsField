using System;

namespace SaintsField.Editor.AutoValidator
{
    // [Serializable]
    public class AutoValidatorFixerResult
    {
        public bool CanFix;
        public Action Callback;
        public string Error;
        public string ExecError;

        public override string ToString()
        {
            return $"{nameof(CanFix)}: {CanFix}, {nameof(Error)}: {Error}, {nameof(ExecError)}: {ExecError}";
        }
    }
}
