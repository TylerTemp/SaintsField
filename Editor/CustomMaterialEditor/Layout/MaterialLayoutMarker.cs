#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Globalization;
using SaintsField.Editor.CustomMaterialEditor.Conditions;
using UnityEngine;

namespace SaintsField.Editor.CustomMaterialEditor.Layout
{
    public enum EMaterialLayoutMarkerKind
    {
        Start,
        End,
        Pop,
        Condition,
        Decorator,
    }

    public readonly struct MaterialLayoutMarker
    {
        public const string NameLayoutStart = "LayoutStart";
        public const string NameLayoutEnd = "LayoutEnd";
        public const string NameLayoutPop = "LayoutPop";

        public readonly EMaterialLayoutMarkerKind Kind;

        public readonly string Name;

        public readonly EMaterialLayout Layout;

        public readonly bool HasLayout;

        public readonly float MarginLeft;

        public readonly bool HasMarginLeft;

        public readonly MaterialConditionAttr Condition;

        public readonly MaterialPropertyLeafRenderer DecoratorRenderer;

        private MaterialLayoutMarker(EMaterialLayoutMarkerKind kind, string name, EMaterialLayout layout,
            bool hasLayout, float marginLeft, bool hasMarginLeft, MaterialConditionAttr condition,
            MaterialPropertyLeafRenderer decoratorRenderer = null)
        {
            Kind = kind;
            Name = name;
            Layout = layout;
            HasLayout = hasLayout;
            MarginLeft = marginLeft;
            HasMarginLeft = hasMarginLeft;
            Condition = condition;
            DecoratorRenderer = decoratorRenderer;
        }

        public static MaterialLayoutMarker Decorator(MaterialPropertyLeafRenderer decoratorRenderer) =>
            new MaterialLayoutMarker(EMaterialLayoutMarkerKind.Decorator, "", 0, false, 0f, false, default,
                decoratorRenderer);

        public static (bool matched, MaterialLayoutMarker marker) Parse(DecoratorInfo info)
        {
            string attrName = info.AttrName;

            if (string.Equals(attrName, NameLayoutEnd, StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrEmpty(info.AttrArgs))
                {
                    Debug.LogWarning($"[{NameLayoutEnd}] takes no argument, `{info.AttrArgs}` ignored");
                }

                return (true, new MaterialLayoutMarker(EMaterialLayoutMarkerKind.End, "", 0, false, 0f, false, default));
            }

            if (string.Equals(attrName, NameLayoutPop, StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrEmpty(info.AttrArgs))
                {
                    Debug.LogWarning($"[{NameLayoutPop}] takes no argument, `{info.AttrArgs}` ignored");
                }

                return (true, new MaterialLayoutMarker(EMaterialLayoutMarkerKind.Pop, "", 0, false, 0f, false, default));
            }

            (bool conditionMatched, MaterialConditionAttr condition) = MaterialConditionAttr.Parse(info);
            if (conditionMatched)
            {
                return (true, new MaterialLayoutMarker(EMaterialLayoutMarkerKind.Condition, "", 0, false, 0f, false, condition));
            }

            if (!string.Equals(attrName, NameLayoutStart, StringComparison.OrdinalIgnoreCase))
            {
                return (false, default);
            }

            List<string> args = ShaderAttributeArgs.Parse(info.AttrArgs);
            if (args.Count == 0 || args[0].Length == 0)
            {
                Debug.LogWarning($"[{NameLayoutStart}] requires a group name, `{info.AttrArgs}` skipped");
                return (false, default);
            }

            if (args.Count > 3)
            {
                Debug.LogWarning($"[{NameLayoutStart}({args[0]})] takes at most 3 arguments, extra arguments ignored");
            }

            EMaterialLayout layout = 0;
            bool hasLayout = false;
            float marginLeft = 0f;
            bool hasMarginLeft = false;

            int argCount = Math.Min(args.Count, 3);
            for (int index = 1; index < argCount; index++)
            {
                string arg = args[index];
                if (string.IsNullOrEmpty(arg))
                {
                    continue;
                }

                (bool isMargin, float parsedMargin) = ParseMarginLeft(arg);
                if (isMargin)
                {
                    hasMarginLeft = true;
                    marginLeft = parsedMargin;
                }
                else
                {
                    (bool argHasLayout, EMaterialLayout argLayout) = ParseLayout(arg);
                    if (argHasLayout)
                    {
                        hasLayout = true;
                        layout |= argLayout;
                    }
                }
            }

            return (true, new MaterialLayoutMarker(EMaterialLayoutMarkerKind.Start, args[0], layout, hasLayout,
                marginLeft, hasMarginLeft, default));
        }

        private static (bool has, float value) ParseMarginLeft(string raw)
        {
            if (raw.StartsWith("_"))
            {
                return (true, float.Parse("-" + raw.Substring(1), NumberStyles.Float, CultureInfo.InvariantCulture));
            }

            bool ok = float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float value);
            return (ok, value);
        }

        public static (bool has, EMaterialLayout layout) ParseLayout(string raw)
        {
            EMaterialLayout layout = 0;
            bool has = false;

            if (string.IsNullOrEmpty(raw))
            {
                return (false, 0);
            }

            foreach (string rawToken in raw.Split('.'))
            {
                string token = rawToken.Trim();
                if (token.Length == 0)
                {
                    continue;
                }

                switch (token.ToLower())
                {
                    case "vertical":
                        layout |= EMaterialLayout.Vertical;
                        break;
                    case "horizontal":
                        layout |= EMaterialLayout.Horizontal;
                        break;
                    case "background":
                        layout |= EMaterialLayout.Background;
                        break;
                    case "titleout":
                        layout |= EMaterialLayout.TitleOut;
                        break;
                    case "foldout":
                        layout |= EMaterialLayout.Foldout;
                        break;
                    case "collapse":
                        layout |= EMaterialLayout.Collapse;
                        break;
                    case "tab":
                        layout |= EMaterialLayout.Tab;
                        break;
                    case "title":
                        layout |= EMaterialLayout.Title;
                        break;
                    case "labelfield":
                        layout |= EMaterialLayout.LabelField;
                        break;
                    case "titlebox":
                        layout |= EMaterialLayout.TitleBox;
                        break;
                    case "foldoutbox":
                        layout |= EMaterialLayout.FoldoutBox;
                        break;
                    case "collapsebox":
                        layout |= EMaterialLayout.CollapseBox;
                        break;
                    default:
                        Debug.LogWarning($"[{NameLayoutStart}] unknown layout `{token}`, skipped");
                        continue;
                }

                has = true;
            }

            return (has, layout);
        }
    }
}
#endif
