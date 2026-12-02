using System.Collections.Generic;
using System.Text;
using SaintsField.Editor.Core;
using UnityEditor;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("InfoBox")]
    public class InfoBoxDrawer: ISaintsMaterialDecorator
    {
        private readonly string _content;
        private readonly HelpBoxMessageType _messageType = HelpBoxMessageType.Info;

        public InfoBoxDrawer(Init init)
        {
            List<string> args = ShaderAttributeArgs.Parse(init.AttrArgs);

            if (args.Count > 1)
            {
                // ReSharper disable once UseIndexFromEndExpression
                string last = args[args.Count - 1];
                if (TryParseMessageType(last, out HelpBoxMessageType messageType))
                {
                    _messageType = messageType;
                    args.RemoveAt(args.Count - 1);
                }
            }

            _content = ToRichText(string.Join(", ", args), init.Prop.displayName);
        }

        private static string ToRichText(string dsl, string label)
        {
            string xml = ShaderRichTextDsl.ToXml(dsl);

            StringBuilder result = new StringBuilder(xml.Length);
            foreach (RichTextDrawer.RichTextChunk chunk in RichTextDrawer.ParseRichXmlWithProvider(
                         xml, new RichTextDrawer.EmptyRichTextTagProvider(label)))
            {
                if (!chunk.IsIcon)
                {
                    result.Append(chunk.Content);
                }
            }

            return result.ToString();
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

        public bool IsBelow() => false;

        public VisualElement CreateElement()
        {
            return new HelpBox(_content, _messageType);
        }
    }
}
