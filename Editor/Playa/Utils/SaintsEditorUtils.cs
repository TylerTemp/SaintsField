using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using SaintsField.Editor.Playa.Renderer.BaseRenderer;
using SaintsField.Editor.Playa.RendererGroup;
using SaintsField.Editor.Utils;
using SaintsField.Playa;
using SaintsField.SaintsSerialization;
using SaintsField.Utils;
using UnityEditor;
using UnityEngine;
using RendererGroupInfo = SaintsField.Editor.SaintsEditor.RendererGroupInfo;

namespace SaintsField.Editor.Playa.Utils
{
    public static class SaintsEditorUtils
    {
#if SAINTSFIELD_SERIALIZED && SAINTSFIELD_NEWTONSOFT_JSON
        public static string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            // ReSharper disable once ConvertToUsingDeclaration
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // return Convert.ToHexString(hashBytes); // .NET 5 +

                // Convert the byte array to hexadecimal string prior to .NET 5
                StringBuilder sb = new StringBuilder();
                foreach (byte hashByte in hashBytes)
                {
                    sb.Append(hashByte.ToString("X2"));
                }
                return sb.ToString();
            }
        }
#endif

        public static ToggleCheckInfo FillResult(ToggleCheckInfo toggleCheckInfo, SerializedProperty serializedProperty)
        {
            (IReadOnlyList<string> errors, IReadOnlyList<bool> boolResults) = Util.ConditionChecker(toggleCheckInfo.ConditionInfos, serializedProperty, null, toggleCheckInfo.Targets[0]);

            return new ToggleCheckInfo(toggleCheckInfo, errors, boolResults);
        }

        public static (bool show, bool disable) GetToggleResult(IReadOnlyList<ToggleCheckInfo> toggleCheckInfos)
        {
            // if (!toggleCheckInfos.TrueForAll((each) => each.Errors.Count == 0))
            // {
            //     Debug.Log($"!TrueForAll: {string.Join(", ", toggleCheckInfos.SelectMany(each => each.Errors))}");
            //     return (true, false);
            // }
            foreach (ToggleCheckInfo toggleCheckInfo in toggleCheckInfos)
            {
                if (toggleCheckInfo.Errors.Count > 0)
                {
                    return (true, false);
                }
            }

            List<bool> showResults = new List<bool>();
            // bool hide = false;
            // no disable attribute: not-disable
            // any disable attribute is true: disable; otherwise: not-disable
            bool disable = false;
            // no enable attribute: enable
            // any enable attribute is true: enable; otherwise: not-enable
            bool enable = true;

            foreach (ToggleCheckInfo toggleCheckInfo in toggleCheckInfos)
            {
                if (toggleCheckInfo.Errors.Count != 0)
                {
                    continue;
                }

                switch (toggleCheckInfo.Type)
                {
                    case ToggleType.Show:
                    {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_SAINTS_EDITOR_SHOW_HIDE
                        Debug.Log(
                            $"show, count={toggleCheckInfo.boolResults.Count}, values={string.Join(",", toggleCheckInfo.boolResults)}");
#endif
                        showResults.Add(toggleCheckInfo.BoolResults.All(each => each));
                    }
                        break;
                    case ToggleType.Hide:
                    {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_SAINTS_EDITOR_SHOW_HIDE
                        Debug.Log(
                            $"hide, count={preCheckInternalInfo.boolResults.Count}, values={string.Join(",", preCheckInternalInfo.boolResults)}");
#endif

                        // Any(empty)=false=!hide=show. But because in ShowIf, empty=true=show, so we need to negate it.
                        if (toggleCheckInfo.BoolResults.Count == 0)
                        {
                            showResults.Add(false);  // don't show
                        }
                        else
                        {
                            bool willHide = toggleCheckInfo.BoolResults.Any(each => each);
                            showResults.Add(!willHide);
                        }
                    }
                        break;
                    case ToggleType.Disable:
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_SAINTS_EDITOR_DISABLE_ENABLE
                        Debug.Log(
                            $"disable, count={toggleCheckInfo.BoolResults.Count}, values={string.Join(",", toggleCheckInfo.BoolResults)}");
#endif
                        if (toggleCheckInfo.BoolResults.All(each => each))
                        {
                            disable = true;
                        }
                        break;
                    case ToggleType.Enable:
                        if (toggleCheckInfo.BoolResults.Count == 0)
                        {
                            // nothing means enable it or ignore
                        }
                        else
                        {
                            if (!toggleCheckInfo.BoolResults.Any(each => each))
                            {
                                enable = false;
                            }
                        }

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_SAINTS_EDITOR_DISABLE_ENABLE
                        Debug.Log(
                            $"enable={enable}, count={toggleCheckInfo.BoolResults.Count}, values={string.Join(",", toggleCheckInfo.BoolResults)}");
#endif
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(toggleCheckInfo.Type), toggleCheckInfo.Type, null);
                }
            }

            bool showIfResult = showResults.Count == 0 || showResults.Any(each => each);
            bool disableIfResult = disable || !enable;

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_SAINTS_EDITOR_SHOW_HIDE
            Debug.Log(
                $"showIfResult={showIfResult} (hasShow={hasShow}, show={show}, hide={hide})");
#endif

            return (showIfResult, disableIfResult);
        }

        public static (IReadOnlyList<SaintsFieldWithInfo> visibleMembers, IReadOnlyList<string> errors) GetVisibleMembers(
            IEnumerable<SaintsFieldWithInfo> orderedMembers)
        {
            LayoutWalk layout = new LayoutWalk();
            List<(SaintsFieldWithInfo member, RendererGroupInfo group)> visits = new List<(SaintsFieldWithInfo member, RendererGroupInfo group)>();
            foreach (SaintsFieldWithInfo member in orderedMembers)
            {
                layout.BeginMember(member.InherentDepth);
                foreach (IPlayaAttribute attribute in member.PlayaAttributes)
                {
                    layout.TryApply(attribute, member.Targets);
                }

                if ((member.FieldInfo != null || member.PropertyInfo != null || member.MethodInfo != null)
                    && SaintsEditor.SaintsFieldInfoShouldDraw(member))
                {
                    visits.Add((member, layout.Current));
                }
            }

            HashSet<RendererGroupInfo> visibleGroups = new HashSet<RendererGroupInfo>();
            List<string> toggleErrors = new List<string>();
            foreach (RendererGroupInfo root in layout.Roots)
            {
                CollectVisibleGroups(root, visibleGroups, toggleErrors);
            }
            SaintsFieldWithInfo[] visibleMembers = visits.Where(visit => visit.group == null || visibleGroups.Contains(visit.group))
                .Select(visit => visit.member).ToArray();
            return (visibleMembers, toggleErrors);
        }

        private static void CollectVisibleGroups(RendererGroupInfo group, HashSet<RendererGroupInfo> visible,
            List<string> errors)
        {
            if (group.Config.Toggles.Count > 0)
            {
                List<ToggleCheckInfo> checks = new List<ToggleCheckInfo>();
                foreach (ISaintsLayoutToggle toggle in group.Config.Toggles)
                {
                    ToggleCheckInfo check = SaintsRendererGroup.GetToggleCheckInfo(toggle, group.Targets);
                    try
                    {
                        check = FillResult(check, null);
                    }
                    catch (Exception exception)
                    {
                        check = new ToggleCheckInfo(check, new[] { exception.Message }, Array.Empty<bool>());
                    }
                    // ReSharper disable once LoopCanBeConvertedToQuery
                    foreach (string error in check.Errors)
                    {
                        errors.Add($"{group.AbsGroupBy}: {error}");
                    }
                    checks.Add(check);
                }
                if (!GetToggleResult(checks).show)
                {
                    return;
                }
            }

            visible.Add(group);
            foreach (RendererGroupInfo child in group.Children)
            {
                CollectVisibleGroups(child, visible, errors);
            }
        }

        internal sealed class LayoutWalk
        {
            public readonly List<RendererGroupInfo> Roots = new List<RendererGroupInfo>();
            public RendererGroupInfo Current { get; private set; }

            private readonly Dictionary<string, RendererGroupInfo> _groups = new Dictionary<string, RendererGroupInfo>();
            private readonly List<ISaintsLayoutToggle> _pendingToggles = new List<ISaintsLayoutToggle>();
            private RendererGroupInfo _openGroup;
            private string _lastPath;
            private bool _stopAfterMember;
            private int _inheritanceDepth = -1;

            public void BeginMember(int inheritanceDepth)
            {
                if (_stopAfterMember || inheritanceDepth != _inheritanceDepth)
                {
                    _openGroup = null;
                    _lastPath = null;
                }
                _inheritanceDepth = inheritanceDepth;
                Current = _openGroup;
                _stopAfterMember = false;
                _pendingToggles.Clear();
            }

            public bool TryApply(IPlayaAttribute attribute, IReadOnlyList<object> targets)
            {
                switch (attribute)
                {
                    case ISaintsLayoutToggle toggle:
                        _pendingToggles.Add(toggle);
                        return true;
                    case LayoutEndAttribute end:
                        Close(end.LayoutBy, targets);
                        return true;
                    case ISaintsLayout layout:
                        Open(layout, targets);
                        return true;
                    default:
                        return false;
                }
            }

            public void AddRenderer(AbsRenderer renderer)
            {
                (Current?.Children ?? Roots).Add(new RendererGroupInfo
                {
                    AbsGroupBy = _lastPath ?? "",
                    Renderer = renderer,
                    Config = new SaintsRendererGroup.Config(),
                    Children = new List<RendererGroupInfo>(),
                });
            }

            private void Open(ISaintsLayout layout, IReadOnlyList<object> targets)
            {
                string path = layout.LayoutBy;
                string previous = _openGroup?.AbsGroupBy ?? _lastPath;
                if (path.StartsWith(".") && previous != null)
                {
                    path = string.Join("/", ResolveRelativePath(previous, path));
                }
                _lastPath = path;
                Current = _openGroup = GetOrCreateGroup(path, targets);
                SaintsRendererGroup.Config config = Current.Config;
                if (layout.Layout != 0)
                {
                    config.ELayout = layout.Layout;
                }
                config.IsDoTween |= layout is DOTweenPlayAttribute;
                config.MarginTop = layout.MarginTop >= 0 ? layout.MarginTop : config.MarginTop;
                config.MarginBottom = layout.MarginBottom >= 0 ? layout.MarginBottom : config.MarginBottom;
                config.PaddingLeft = Mathf.Approximately(layout.PaddingLeft, 0) ? config.PaddingLeft : layout.PaddingLeft;
                config.PaddingRight = Mathf.Approximately(layout.PaddingRight, 0) ? config.PaddingRight : layout.PaddingRight;
                config.KeepGrouping = layout.KeepGrouping;
                if (_pendingToggles.Count > 0)
                {
                    config.Toggles = config.Toggles.Concat(_pendingToggles).ToArray();
                    _pendingToggles.Clear();
                }
                _stopAfterMember = !config.KeepGrouping;
            }

            private void Close(string path, IReadOnlyList<object> targets)
            {
                if (_pendingToggles.Count > 0)
                {
                    Debug.LogWarning($"layout toggles does not work with LayoutEnd. Please adjust the order of the attributes. ({string.Join(", ", _pendingToggles)})");
                    _pendingToggles.Clear();
                }
                if (path == null)
                {
                    Current = null;
                    _stopAfterMember = true;
                    return;
                }
                if (_openGroup == null)
                {
                    return;
                }

                bool relative = path.StartsWith(".");
                IReadOnlyList<string> parts = relative
                    ? ResolveRelativePath(_openGroup.AbsGroupBy, path)
                    : RuntimeUtil.SeparatePath(path).ToArray();
                string parent = string.Join("/", parts.Take(parts.Count - 1));
                if (relative)
                {
                    Current = parts.Count < 2 ? null : GetOrCreateGroup(parent, targets);
                    if (Current != null)
                    {
                        _openGroup = Current;
                    }
                }
                else
                {
                    Current = _openGroup = parent != "" && _groups.TryGetValue(parent, out RendererGroupInfo group)
                        && group.Config.KeepGrouping ? group : null;
                }
                _stopAfterMember = Current == null || !Current.Config.KeepGrouping;
            }

            private static IReadOnlyList<string> ResolveRelativePath(string previous, string path)
            {
                List<string> parts = RuntimeUtil.SeparatePath(previous).ToList();
                foreach (string part in RuntimeUtil.SeparatePath(path))
                {
                    switch (part)
                    {
                        case ".":
                            break;
                        case "..":
                            if (parts.Count > 0)
                            {
                                parts.RemoveAt(parts.Count - 1);
                            }
                            break;
                        default:
                            parts.Add(part);
                            break;
                    }
                }
                return parts;
            }

            private RendererGroupInfo GetOrCreateGroup(string path, IReadOnlyList<object> targets)
            {
                if (_groups.TryGetValue(path, out RendererGroupInfo existing))
                {
                    return existing;
                }
                RendererGroupInfo parent = null;
                IEnumerable<string> parts = path.Contains('/') ? RuntimeUtil.SeparatePath(path) : new[] { path };
                foreach (string part in parts)
                {
                    string fullPath = parent == null ? part : $"{parent.AbsGroupBy}/{part}";
                    if (!_groups.TryGetValue(fullPath, out RendererGroupInfo group))
                    {
                        group = new RendererGroupInfo
                        {
                            AbsGroupBy = fullPath,
                            Config = new SaintsRendererGroup.Config(),
                            Children = new List<RendererGroupInfo>(),
                            Targets = targets,
                        };
                        _groups.Add(fullPath, group);
                        (parent?.Children ?? Roots).Add(group);
                    }
                    parent = group;
                }
                return parent;
            }
        }
    }
}
