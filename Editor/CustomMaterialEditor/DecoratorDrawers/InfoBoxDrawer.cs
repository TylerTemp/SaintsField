#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("InfoBox")]
    public class InfoBoxDrawer: ISaintsMaterialDecorator
    {
        public virtual bool IsBelow() => false;

        public virtual void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
        }

        private readonly string _content;
        private readonly HelpBoxMessageType _messageType = HelpBoxMessageType.Info;

        public InfoBoxDrawer(Init init)
        {
            List<string> args = ShaderAttributeArgs.Parse(init.AttrArgs);

            if (args.Count > 1)
            {
                string last = args[^1];
                if (TryParseMessageType(last, out HelpBoxMessageType messageType))
                {
                    _messageType = messageType;
                    args.RemoveAt(args.Count - 1);
                }
            }

            _content = Utils.ToRichText(string.Join(", ", args), init.Prop.displayName);
        }

        private static bool TryParseMessageType(string atom, out HelpBoxMessageType messageType)
        {
            switch (atom.ToLower())
            {
                case "none":
                    messageType = HelpBoxMessageType.None;
                    return true;
                case "info":
                    messageType = HelpBoxMessageType.Info;
                    return true;
                case "warning":
                    messageType = HelpBoxMessageType.Warning;
                    return true;
                case "error":
                    messageType = HelpBoxMessageType.Error;
                    return true;
                default:
                    messageType = HelpBoxMessageType.Info;
                    return false;
            }
        }

        public VisualElement CreateElement()
        {
            return new HelpBox(_content, _messageType);
        }
    }
}
#endif
