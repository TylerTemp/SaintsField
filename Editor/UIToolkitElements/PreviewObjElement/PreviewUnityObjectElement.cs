using UnityEngine.UIElements;

namespace SaintsField.Editor.UIToolkitElements.PreviewObjElement
{
#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class PreviewUnityObjectElement: PreviewTElement<UnityEngine.Object>
    {
#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<PreviewUnityObjectElement, UxmlTraits> { }
#endif
    }
}
