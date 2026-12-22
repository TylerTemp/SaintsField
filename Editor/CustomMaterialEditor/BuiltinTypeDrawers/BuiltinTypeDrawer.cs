#if UNITY_6000_1_OR_NEWER
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public abstract class BuiltinTypeDrawer: BuiltinDrawer
    {
        private static readonly string AlignedFieldUssClassName = BaseField<UnityEngine.Object>.alignedFieldUssClassName;
        private static readonly RichTextDrawer SharedRichTextDrawer = new RichTextDrawer();

        public abstract void SetLabel(string xml);

        public abstract void SetInHorizontalLayout(bool inHorizontalLayout);

        protected static void SetSimpleFieldHorizontal(VisualElement field, bool inHorizontalLayout)
        {
            if (inHorizontalLayout)
            {
                field.RemoveFromClassList(AlignedFieldUssClassName);
                field.style.flexDirection = FlexDirection.Column;
            }
            else
            {
                field.style.flexDirection = StyleKeyword.Null;
                field.AddToClassList(AlignedFieldUssClassName);
            }
        }

        protected static void SetCompositeFieldHorizontal(VisualElement field, bool inHorizontalLayout)
        {
            if (inHorizontalLayout)
            {
                field.RemoveFromClassList(AlignedFieldUssClassName);
                field.style.flexDirection = FlexDirection.Column;
            }
            else
            {
                field.AddToClassList(AlignedFieldUssClassName);
                field.style.flexDirection = FlexDirection.Row;
            }
        }

        protected static void SetRichLabel(Label label, string xml, string fallbackLabel)
        {
            UIToolkitUtils.SetLabel(label, Utils.XmlToChunks(xml, fallbackLabel), SharedRichTextDrawer);
        }
    }
}
#endif
