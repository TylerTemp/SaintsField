#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SaintsField.Editor.CustomMaterialEditor
{
    public static class ShaderRichTextDsl
    {
        public static string ToXml(string dsl)
        {
            if (string.IsNullOrEmpty(dsl))
            {
                return dsl ?? "";
            }

            StringBuilder result = new StringBuilder(dsl.Length);
            List<string> openTags = new List<string>();

            int index = 0;
            while (index < dsl.Length)
            {
                char c = dsl[index];

                if (c != '_')
                {
                    result.Append(c);
                    index++;
                    continue;
                }

                if (index + 1 < dsl.Length && dsl[index + 1] == '_')
                {
                    result.Append('_');
                    index += 2;
                    continue;
                }

                if (index + 1 < dsl.Length && dsl[index + 1] == ',')
                {
                    result.Append(',');
                    index += 2;
                    continue;
                }

                if (TryReadTag(dsl, index, out string tagName, out string tagValue, out bool isClose,
                        out int afterTag))
                {
                    if (isClose)
                    {
                        if (openTags.Count > 0)
                        {
                            string openName = openTags[openTags.Count - 1];
                            openTags.RemoveAt(openTags.Count - 1);
                            result.Append("</").Append(openName).Append('>');
                        }
                        else
                        {
                            result.Append("_.");
                        }
                    }
                    else
                    {
                        result.Append('<').Append(tagName);
                        if (tagValue.Length > 0)
                        {
                            result.Append('=').Append(tagValue);
                        }
                        if (tagName == "icon" || tagName == "label")
                        {
                            result.Append("/>");
                        }
                        else
                        {
                            result.Append('>');
                            openTags.Add(tagName);
                        }
                    }

                    index = afterTag;
                    continue;
                }

                result.Append('_');
                index++;
            }

            for (int i = openTags.Count - 1; i >= 0; i--)
            {
                result.Append("</").Append(openTags[i]).Append('>');
            }

            return result.ToString();
        }

        private static bool TryReadTag(string dsl, int start, out string name, out string value,
            out bool isClose, out int afterTag)
        {
            name = "";
            value = "";
            isClose = false;
            afterTag = start;

            if (!TryReadWordUntilDot(dsl, start + 1, out string readName, out int afterName))
            {
                return false;
            }

            if (readName.Length == 0)
            {
                isClose = true;
                afterTag = afterName;
                return true;
            }

            if (!TryReadWordUntilDot(dsl, afterName, out string readValue, out int afterValue, allowSpaces: true))
            {
                return false;
            }

            name = readName;
            value = readValue;
            afterTag = afterValue;

            if (name.ToLower(CultureInfo.InvariantCulture) == "color")
            {
                name = "color";
                if (IsHexShaped(value))
                {
                    value = "#" + value;
                }
            }

            return true;
        }

        private static bool TryReadWordUntilDot(string dsl, int start, out string word, out int afterDot,
            bool allowSpaces = false)
        {
            word = "";
            afterDot = start;

            int index = start;
            while (index < dsl.Length)
            {
                char c = dsl[index];
                if (c == '.')
                {
                    word = dsl.Substring(start, index - start);
                    afterDot = index + 1;
                    return true;
                }

                bool isWordChar = c is >= 'a' and <= 'z'
                    or >= 'A' and <= 'Z'
                    or >= '0' and <= '9'
                    or '_';
                if (!isWordChar && !(allowSpaces && c == ' '))
                {
                    return false;
                }

                index++;
            }

            return false;
        }

        private static bool IsHexShaped(string value)
        {
            if (value.Length != 3 && value.Length != 6 && value.Length != 8)
            {
                return false;
            }

            foreach (char c in value)
            {
                bool isHexDigit = c is >= '0' and <= '9'
                    or >= 'a' and <= 'f'
                    or >= 'A' and <= 'F';
                if (!isHexDigit)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
#endif
