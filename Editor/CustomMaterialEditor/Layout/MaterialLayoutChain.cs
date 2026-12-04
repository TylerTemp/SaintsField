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

            List<MaterialConditionAttr> layoutConditions = new List<MaterialConditionAttr>();
            List<MaterialConditionAttr> fieldConditions = new List<MaterialConditionAttr>();

            foreach (Row row in rows)
            {
                layoutConditions.Clear();
                fieldConditions.Clear();

                foreach (MaterialLayoutMarker marker in row.Markers)
                {
                    switch (marker.Kind)
                    {
                        case EMaterialLayoutMarkerKind.Condition:
                            if (marker.Condition.Targets.Count > 0)
                            {
                                (marker.Condition.IsLayout ? layoutConditions : fieldConditions).Add(marker.Condition);
                            }
                            break;

                        case EMaterialLayoutMarkerKind.Decorator:
                        {
                            if (marker.DecoratorRenderer == null)
                            {
                                break;
                            }

                            if (fieldConditions.Count > 0)
                            {
                                marker.DecoratorRenderer.AddConditions(fieldConditions);
                            }

                            MaterialLayoutGroupInfo decoratorTop = stack.Count == 0 ? null : stack[^1];
                            MaterialLayoutGroupInfo decoratorLeaf = new MaterialLayoutGroupInfo
                            {
                                Name = decoratorTop?.Name ?? "",
                                AbsPath = decoratorTop?.AbsPath ?? "",
                                Children = null,
                                Renderer = marker.DecoratorRenderer,
                            };
                            (decoratorTop?.Children ?? roots).Add(decoratorLeaf);
                        }
                            break;

                        case EMaterialLayoutMarkerKind.End:
                            if (layoutConditions.Count > 0)
                            {
                                Debug.LogWarning($"Layout condition does not apply to [{MaterialLayoutMarker.NameLayoutEnd}]: {string.Join(", ", layoutConditions)}");
                                layoutConditions.Clear();
                            }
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

                            if (marker.HasMarginLeft)
                            {
                                found.Config.MarginLeft = marker.MarginLeft;
                            }

                            found.Conditions.AddRange(layoutConditions);
                            layoutConditions.Clear();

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

                if (fieldConditions.Count > 0)
                {
                    row.Renderer.AddConditions(fieldConditions);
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
