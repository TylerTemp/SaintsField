#if UNITY_6000_0_OR_NEWER
using System;
using System.Collections.Generic;
using System.Linq;
using SaintsField.Editor.Drawers.AdvancedDropdownDrawer;
using SaintsField.Editor.Drawers.DropdownDrawer;
using SaintsField.Editor.Drawers.EnumFlagsDrawers;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.Drawers.LayerDrawer
{
    public static class RenderingLayerMaskUtils
    {
        public const string TagManagerAssetPath = "ProjectSettings/TagManager.asset";

        public readonly struct RenderingLayerInfo: IEquatable<RenderingLayerInfo>
        {
            public readonly string Name;
            /// <summary>Rendering layer index (bit index), or a negative value for the "pseudo" entries.</summary>
            public readonly int Index;
            public readonly uint Mask;

            public RenderingLayerInfo(string name, int index)
            {
                Name = name;
                Index = index;
                Mask = index >= 0 && index < 32 ? 1u << index : 0u;
            }

            public bool IsNothing => Index == NothingIndex;
            public bool IsEverything => Index == EverythingIndex;
            public bool IsEditEntry => Index == EditIndex;

            public bool Equals(RenderingLayerInfo other) => Index == other.Index;

            public override bool Equals(object obj) => obj is RenderingLayerInfo other && Equals(other);

            public override int GetHashCode() => Index;
        }

        public const int NothingIndex = -1;
        public const int EverythingIndex = -2;
        public const int EditIndex = -3;

        private static readonly RenderingLayerInfo NothingInfo = new RenderingLayerInfo("Nothing", NothingIndex);
        public static readonly RenderingLayerInfo EverythingInfo = new RenderingLayerInfo("Everything", EverythingIndex);
        private static readonly RenderingLayerInfo EditInfo = new RenderingLayerInfo("Edit Rendering Layers...", EditIndex);

        public static List<RenderingLayerInfo> GetAllRenderingLayers()
        {
            List<RenderingLayerInfo> resultList = new List<RenderingLayerInfo>();

            string[] layerNames = RenderingLayerMask.GetDefinedRenderingLayerNames();
            for (int nameIndex = 0; nameIndex < layerNames.Length; nameIndex++)
            {
                string layerName = layerNames[nameIndex];
                if (string.IsNullOrEmpty(layerName))
                {
                    continue;
                }

                int layerIndex = RenderingLayerMask.NameToRenderingLayer(layerName);
                if (layerIndex < 0 || layerIndex >= 32)
                {
                    layerIndex = nameIndex;
                }

                resultList.Add(new RenderingLayerInfo(layerName, layerIndex));
            }

            return resultList;
        }

        public static uint GetAllRenderingLayersMask()
        {
            uint mask = 0u;
            foreach (RenderingLayerInfo layerInfo in GetAllRenderingLayers())
            {
                mask |= layerInfo.Mask;
            }

            return mask;
        }

        public static string LayerInfoLabelUIToolkit(RenderingLayerInfo layerInfo) =>
            $"{layerInfo.Name} <color=#808080>({layerInfo.Mask})</color>";

        public static void EditRenderingLayers() =>
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath(TagManagerAssetPath);

        public static void MakeDropdown(uint curMask, VisualElement root, Action<uint> onValueChangedCallback)
        {
            List<RenderingLayerInfo> allLayers = GetAllRenderingLayers();

            uint everything = GetAllRenderingLayersMask();

            AdvancedDropdownList<RenderingLayerInfo> dropdown = new AdvancedDropdownList<RenderingLayerInfo>
            {
                { NothingInfo.Name, NothingInfo },
                { EverythingInfo.Name, EverythingInfo },
            };
            dropdown.AddSeparator();
            foreach (RenderingLayerInfo layerInfo in allLayers)
            {
                dropdown.Add(LayerInfoLabelUIToolkit(layerInfo), layerInfo);
            }

            dropdown.AddSeparator();
            dropdown.Add(EditInfo.Name, EditInfo, false, "d_editicon.sml");

            AdvancedDropdownMetaInfo metaInfo = new AdvancedDropdownMetaInfo
            {
                CurValues = GetCurValues(curMask),
                DropdownListValue = dropdown,
                SelectStacks = Array.Empty<AdvancedDropdownAttributeDrawer.SelectStack>(),
            };

            (Rect worldBound, float maxHeight) = SaintsAdvancedDropdownUIToolkit.GetProperPos(root.worldBound);

            SaintsTreeDropdownUIToolkit sa = new SaintsTreeDropdownUIToolkit(
                metaInfo,
                root.worldBound.width,
                maxHeight,
                true,
                (curItem, on) =>
                {
                    RenderingLayerInfo layerInfo = (RenderingLayerInfo)curItem;
                    if (layerInfo.IsEditEntry)
                    {
                        EditRenderingLayers();
                        // keep the popup open; editing layers is a side trip
                        return GetCurValues(curMask);
                    }

                    uint newMask;
                    if (layerInfo.IsNothing)
                    {
                        newMask = 0u;
                    }
                    else if (layerInfo.IsEverything)
                    {
                        newMask = everything;
                    }
                    else
                    {
                        newMask = on
                            ? curMask | layerInfo.Mask
                            : curMask & ~layerInfo.Mask;
                    }

                    onValueChangedCallback(newMask);
                    return GetCurValues(newMask);
                }
            );

            UnityEditor.PopupWindow.Show(worldBound, sa);
        }

        private static IReadOnlyList<object> GetCurValues(uint curMask)
        {
            uint everything = GetAllRenderingLayersMask();

            IEnumerable<uint> onLong = GetAllRenderingLayers()
                .Select(each => each.Mask)
                .Where(each => EnumFlagsUtil.IsOn(curMask, each));

            onLong = onLong.Append(curMask == everything ? everything : curMask);

            List<object> curValues = new List<object>();
            foreach (uint onMask in onLong)
            {
                if (onMask == 0u)
                {
                    curValues.Add(NothingInfo);
                    continue;
                }

                if (everything != 0u && onMask == everything)
                {
                    curValues.Add(EverythingInfo);
                    continue;
                }

                RenderingLayerInfo? matched = GetLayerInfoByMask(onMask);
                if (matched.HasValue)
                {
                    curValues.Add(matched.Value);
                }
            }

            return curValues;
        }

        private static RenderingLayerInfo? GetLayerInfoByMask(uint mask)
        {
            foreach (RenderingLayerInfo layerInfo in GetAllRenderingLayers())
            {
                if (layerInfo.Mask == mask)
                {
                    return layerInfo;
                }
            }

            return null;
        }

        public static VisualElement UIToolkitValueEdit(VisualElement oldElement, string label, uint value,
            Action<object> beforeSet, Action<object> setterOrNull, bool labelGrayColor, bool inHorizontalLayout,
            IReadOnlyList<Attribute> allAttributes)
        {
            if (oldElement is RenderingLayerMaskDropdownField renderingLayerMaskDropdownField)
            {
                renderingLayerMaskDropdownField.SetValueWithoutNotify(value);
                return null;
            }

            RenderingLayerMaskDropdownField element = new RenderingLayerMaskDropdownField(label)
            {
                value = value,
            };

            UIToolkitUtils.UIToolkitValueEditAfterProcess(element, setterOrNull != null,
                labelGrayColor, inHorizontalLayout);

            if (setterOrNull != null)
            {
                element.RegisterValueChangedCallback(evt =>
                {
                    beforeSet?.Invoke(value);
                    setterOrNull((RenderingLayerMask)evt.newValue);
                });
            }

            return element;
        }
    }
}
#endif
