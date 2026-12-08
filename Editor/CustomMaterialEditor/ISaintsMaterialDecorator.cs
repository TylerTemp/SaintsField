#if UNITY_6000_1_OR_NEWER
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor
{
    public interface ISaintsMaterialDecorator: IMaterialTickable
    {
        public bool IsBelow();
        public VisualElement CreateElement();
    }
}
#endif
