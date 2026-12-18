using System;
using SaintsField.Editor.Utils;
using UnityEditor;

namespace SaintsField.Editor.AutoValidator
{
    public struct AutoValidatorResult : IEquatable<AutoValidatorResult>
    {
        public object mainTarget;
        // public string mainTargetString;
        // public bool mainTargetIsAssetPath;
        public UnityEngine.Object subTarget;
        public string propertyPath;
        public SerializedObject SerializedObject;
        [NonSerialized]
        public AutoValidatorFixerResult FixerResult;

        public bool Equals(AutoValidatorResult other)
        {
            return Equals(mainTarget, other.mainTarget)
                   // && Equals(mainTargetIsAssetPath, other.mainTargetIsAssetPath)
                   && Equals(subTarget, other.subTarget) && propertyPath == other.propertyPath;
        }

        public override bool Equals(object obj)
        {
            return obj is AutoValidatorResult other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Util.CombineHashCode(mainTarget, subTarget, propertyPath);
            // return HashCode.Combine(mainTarget, subTarget, propertyPath);
        }

        public override string ToString()
        {
            return $"mainTarget={mainTarget}; subTarget={subTarget}; propertyPath={propertyPath}; FixerResult={FixerResult}";
        }
    }
}
