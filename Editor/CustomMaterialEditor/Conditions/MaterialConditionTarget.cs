#if UNITY_6000_1_OR_NEWER
using System;
using System.Globalization;

namespace SaintsField.Editor.CustomMaterialEditor.Conditions
{
    public readonly struct MaterialConditionTarget
    {
        public const string PrefixTexture = "texture";
        public const string PrefixKeyword = "keyword";

        public readonly EMaterialConditionSource Source;

        public readonly string Name;

        private MaterialConditionTarget(EMaterialConditionSource source, string name)
        {
            Source = source;
            Name = name;
        }

        public static MaterialConditionTarget Parse(string raw)
        {
            int dot = raw.IndexOf('.');
            if (dot < 0)
            {
                throw new ArgumentException(
                    $"condition argument `{raw}` has no source prefix, expected `{PrefixTexture}.<ShaderPropertyName>` or `{PrefixKeyword}.<KeywordName>`",
                    nameof(raw));
            }

            string prefix = raw.Substring(0, dot);
            string name = raw.Substring(dot + 1);

            switch (prefix.ToLower(CultureInfo.InvariantCulture))
            {
                case PrefixTexture:
                    return new MaterialConditionTarget(EMaterialConditionSource.Texture, name);
                case PrefixKeyword:
                    return new MaterialConditionTarget(EMaterialConditionSource.Keyword, name);
                default:
                    throw new ArgumentException(
                        $"condition argument `{raw}` has unknown source prefix `{prefix}`, expected `{PrefixTexture}` or `{PrefixKeyword}`",
                        nameof(raw));
            }
        }

        public override string ToString() => $"{Source}.{Name}";
    }
}
#endif
