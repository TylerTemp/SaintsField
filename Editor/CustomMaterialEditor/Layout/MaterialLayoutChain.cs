#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using SaintsField.Editor.CustomMaterialEditor.Conditions;
using UnityEngine;

namespace SaintsField.Editor.CustomMaterialEditor.Layout
{
    public static class MaterialLayoutChain
    {
        public const char Sep = '\u0001';

        public readonly struct Row
        {
            public readonly IReadOnlyList<MaterialLayoutMarker> Markers;

            public readonly MaterialPropertyLeafRenderer Renderer;

            public Row(IReadOnlyList<MaterialLayoutMarker> markers, MaterialPropertyLeafRenderer renderer)
            {
                Markers = markers;
                Renderer = renderer;
            }
        }

        public static IReadOnlyList<MaterialLayoutGroupInfo> Chain(IReadOnlyList<Row> rows)
        {
            List<MaterialLayoutGroupInfo> roots = new List<MaterialLayoutGroupInfo>();
            List<MaterialLayoutGroupInfo> stack = new List<MaterialLayoutGroupInfo>();

            List<MaterialConditionAttr> pending = new List<MaterialConditionAttr>();

            foreach (Row row in rows)
            {
                pending.Clear();

                foreach (MaterialLayoutMarker marker in row.Markers)
                {
                    switch (marker.Kind)
                    {
                        case EMaterialLayoutMarkerKind.Condition:
                            if (marker.Condition.Targets.Count > 0)
                            {
                                pending.Add(marker.Condition);
                            }
                            break;

                        case EMaterialLayoutMarkerKind.End:
                            stack.Clear();
                            break;

                        case EMaterialLayoutMarkerKind.Pop:
                            if (stack.Count > 0)
                            {
                                stack.RemoveAt(stack.Count - 1);
                            }
                            break;

                        case EMaterialLayoutMarkerKind.Start:
                        {
                            MaterialLayoutGroupInfo parent = stack.Count == 0 ? null : stack[^1];
                            List<MaterialLayoutGroupInfo> siblings = parent?.Children ?? roots;

                            MaterialLayoutGroupInfo found = null;
                            foreach (MaterialLayoutGroupInfo sibling in siblings)
                            {
                                if (sibling.Renderer == null
                                    && string.Equals(sibling.Name, marker.Name, StringComparison.Ordinal))
                                {
                                    found = sibling;
                                    break;
                                }
                            }

                            if (found == null)
                            {
                                found = new MaterialLayoutGroupInfo
                                {
                                    Name = marker.Name,
                                    AbsPath = parent == null
                                        ? marker.Name
                                        : parent.AbsPath + Sep + marker.Name,
                                    Children = new List<MaterialLayoutGroupInfo>(),
                                    Config = new MaterialLayoutGroup.Config(),
                                };
                                siblings.Add(found);
                            }

                            if (marker.HasLayout)
                            {
                                found.Config.ELayout = marker.Layout;
                            }

                            found.Conditions.AddRange(pending);
                            pending.Clear();

                            stack.Add(found);
                        }
                            break;

                        default:
                            throw new ArgumentOutOfRangeException(nameof(marker.Kind), marker.Kind, null);
                    }
                }

                if (row.Renderer == null)
                {
                    continue;
                }

                if (pending.Count > 0)
                {
                    row.Renderer.AddConditions(pending);
                }

                MaterialLayoutGroupInfo top = stack.Count == 0 ? null : stack[^1];

                MaterialLayoutGroupInfo leaf = new MaterialLayoutGroupInfo
                {
                    Name = top?.Name ?? "",
                    AbsPath = top?.AbsPath ?? "",
                    Children = null,
                    Renderer = row.Renderer,
                };
                (top?.Children ?? roots).Add(leaf);
            }

            return roots;
        }

        public static IMaterialLayoutRenderer MakeRendererForGroupIfNeed(MaterialLayoutGroupInfo info,
            string shaderName, Material material, ICollection<IMaterialTickable> tickables)
        {
            if (info.Renderer != null)
            {
                return info.Renderer;
            }

            MaterialLayoutGroup group = new MaterialLayoutGroup(info.Name, info.AbsPath, info.Config, shaderName,
                material, info.Conditions, tickables);
            foreach (MaterialLayoutGroupInfo child in info.Children)
            {
                group.Add(child.Renderer != null ? info.Name : child.Name,
                    MakeRendererForGroupIfNeed(child, shaderName, material, tickables));
            }

            return group;
        }
    }
}
#endif
