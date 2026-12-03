#if UNITY_6000_1_OR_NEWER
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.Layout
{
    public interface IMaterialLayoutRenderer
    {
        bool InAnyHorizontalLayout { get; set; }
        bool InDirectHorizontalLayout { get; set; }

        VisualElement CreateVisualElement();
    }
}
#endif
