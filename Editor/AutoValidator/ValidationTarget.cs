using Object = UnityEngine.Object;

namespace SaintsField.Editor.AutoValidator
{
    public sealed class ValidationTarget
    {
        public readonly ValidationTarget Parent;
        public readonly object Owner;
        public readonly Object RootObject;
        public readonly string Target;
        public readonly string TargetType;
        public readonly string PropertyPath;

        internal ValidationTarget(ValidationTarget parent, object owner, Object rootObject,
            string target, string targetType, string propertyPath = null)
        {
            Parent = parent;
            Owner = owner;
            RootObject = rootObject;
            Target = target;
            TargetType = targetType;
            PropertyPath = propertyPath ?? target;
        }
    }
}
