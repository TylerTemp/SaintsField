#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using System.Linq;
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("AboveText")]
    public class AboveTextDrawer: ISaintsMaterialDecorator
    {
        private readonly RichTextDrawer _sharedRichTextDrawer = new RichTextDrawer();

        public virtual bool IsBelow() => false;

        public virtual void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
        }

        private readonly RichTextDrawer.RichTextChunk[] _chunks;

        public AboveTextDrawer(Init init)
        {
            string content = Utils.ToRichText(init.AttrArgs, init.Prop.displayName);
            _chunks = Utils.XmlToChunks(content, init.Prop.displayName).ToArray();
        }

        public VisualElement CreateElement()
        {
            Label label = new Label();

            UIToolkitUtils.SetLabel(label, _chunks, _sharedRichTextDrawer);

            return label;
        }
    }
}
#endif
