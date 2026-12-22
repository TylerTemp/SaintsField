using System;
using System.Runtime.Serialization;

namespace SaintsField.Editor.AutoValidator
{
    public sealed class ValidationCheck
    {
        public string validateType;
        public string validateSource;
        public string validateMessage = "";
        public string executeErrorMessage = "";

        [NonSerialized] public Action Callback;
        [IgnoreDataMember] public bool CanFix => Callback != null;
    }
}
