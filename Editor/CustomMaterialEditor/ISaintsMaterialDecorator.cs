using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor
{
    public interface ISaintsMaterialDecorator: IMaterialTickable
    {
        public bool IsBelow();
        public VisualElement CreateElement();
    }
}
