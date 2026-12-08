#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using System.Text;

namespace SaintsField.Editor.CustomMaterialEditor
{
    public static class ShaderAttributeArgs
    {
        public static List<string> Parse(string argsRaw)
        {
            List<string> results = new List<string>();
            if (string.IsNullOrEmpty(argsRaw) || argsRaw.Trim().Length == 0)
            {
                return results;
            }

            int depth = 0;
            StringBuilder current = new StringBuilder();

            for (int index = 0; index < argsRaw.Length; index++)
            {
                char c = argsRaw[index];

                if (c == '_' && index + 1 < argsRaw.Length && IsEscapable(argsRaw[index + 1]))
                {
                    current.Append(c);
                    current.Append(argsRaw[index + 1]);
                    index++;
                    continue;
                }

                if (c == ',' && depth == 0)
                {
                    results.Add(current.ToString().Trim());
                    current.Length = 0;
                    continue;
                }

                if (c == '(' || c == '[')
                {
                    depth++;
                }
                else if ((c == ')' || c == ']') && depth > 0)
                {
                    depth--;
                }

                current.Append(c);
            }

            results.Add(current.ToString().Trim());
            return results;
        }

        public static bool IsEscapable(char c) => c == ',' || c == '_';

        public static string Unescape(string arg)
        {
            if (string.IsNullOrEmpty(arg) || arg.IndexOf('_') < 0)
            {
                return arg;
            }

            StringBuilder result = new StringBuilder(arg.Length);
            for (int index = 0; index < arg.Length; index++)
            {
                char c = arg[index];
                if (c == '_' && index + 1 < arg.Length && IsEscapable(arg[index + 1]))
                {
                    result.Append(arg[index + 1]);
                    index++;
                    continue;
                }

                result.Append(c);
            }

            return result.ToString();
        }
    }
}
#endif
