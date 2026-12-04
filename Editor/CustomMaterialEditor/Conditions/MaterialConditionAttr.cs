#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace SaintsField.Editor.CustomMaterialEditor.Conditions
{
    public readonly struct MaterialConditionAttr
    {
        public const string NameShowIf = "ShowIf";
        public const string NameHideIf = "HideIf";
        public const string NameEnableIf = "EnableIf";
        public const string NameDisableIf = "DisableIf";

        public const string NameLayoutShowIf = "LayoutShowIf";
        public const string NameLayoutHideIf = "LayoutHideIf";
        public const string NameLayoutEnableIf = "LayoutEnableIf";
        public const string NameLayoutDisableIf = "LayoutDisableIf";

        public readonly EMaterialConditionKind Kind;

        public readonly bool IsLayout;

        public readonly IReadOnlyList<MaterialConditionTarget> Targets;

        private MaterialConditionAttr(EMaterialConditionKind kind, bool isLayout, IReadOnlyList<MaterialConditionTarget> targets)
        {
            Kind = kind;
            IsLayout = isLayout;
            Targets = targets;
        }

        public static (bool matched, MaterialConditionAttr attr) Parse(DecoratorInfo info)
        {
            EMaterialConditionKind kind;
            bool isLayout = false;
            switch (info.AttrName.ToLower(CultureInfo.InvariantCulture))
            {
                case "showif":
                    kind = EMaterialConditionKind.Show;
                    break;
                case "hideif":
                    kind = EMaterialConditionKind.Hide;
                    break;
                case "enableif":
                    kind = EMaterialConditionKind.Enable;
                    break;
                case "disableif":
                    kind = EMaterialConditionKind.Disable;
                    break;
                case "layoutshowif":
                    kind = EMaterialConditionKind.Show;
                    isLayout = true;
                    break;
                case "layouthideif":
                    kind = EMaterialConditionKind.Hide;
                    isLayout = true;
                    break;
                case "layoutenableif":
                    kind = EMaterialConditionKind.Enable;
                    isLayout = true;
                    break;
                case "layoutdisableif":
                    kind = EMaterialConditionKind.Disable;
                    isLayout = true;
                    break;
                default:
                    return (false, default);
            }

            List<string> rawArgs = ShaderAttributeArgs.Parse(info.AttrArgs);
            rawArgs.RemoveAll(each => each.Length == 0);

            if (rawArgs.Count == 0)
            {
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"[{info.AttrName}] requires at least one argument, skipped");
#endif
                return (true, new MaterialConditionAttr(kind, isLayout, Array.Empty<MaterialConditionTarget>()));
            }

            MaterialConditionTarget[] targets = new MaterialConditionTarget[rawArgs.Count];
            for (int index = 0; index < rawArgs.Count; index++)
            {
                targets[index] = MaterialConditionTarget.Parse(rawArgs[index]);
            }

            return (true, new MaterialConditionAttr(kind, isLayout, targets));
        }

        public override string ToString() => $"<{(IsLayout ? "Layout" : "")}{Kind}If {string.Join(", ", Targets)}/>";
    }
}
#endif
