using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor
{
    public interface ISaintsMaterialDecorator
    {
        public bool IsBelow();
        public VisualElement CreateElement();
    }
}
