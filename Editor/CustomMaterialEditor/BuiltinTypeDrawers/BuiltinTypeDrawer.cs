#if UNITY_6000_1_OR_NEWER
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public abstract class BuiltinTypeDrawer: BuiltinDrawer
    {
        protected const string AlignedFieldUssClassName = "unity-base-field__aligned";

        protected static readonly RichTextDrawer SharedRichTextDrawer = new RichTextDrawer();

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
