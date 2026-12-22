using System;
using System.Collections.Generic;
using System.Linq;
using SaintsField.Editor.Playa.Utils;
using SaintsField.Playa;
using SaintsField.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

namespace SaintsField.Editor.Playa.RendererGroup
{
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class SaintsRendererGroup: ISaintsRendererGroup
    {
        private static Texture2D _dropdownIcon;
        private static Texture2D _dropdownRightIcon;

        public bool InAnyHorizontalLayout { get; set; }
        public bool InDirectHorizontalLayout { get; set; }

        public class Config
        {
            public bool KeepGrouping;

            public ELayout ELayout;
            public bool IsDoTween;
            public float MarginTop;
            public float MarginBottom;
            public float PaddingLeft;
            public float PaddingRight;
            public IReadOnlyList<ISaintsLayoutToggle> Toggles = Array.Empty<ISaintsLayoutToggle>();
        }

        private int _curSelected;

        private readonly Dictionary<string, List<ISaintsRenderer>> _groupIdToRenderer =
            new Dictionary<string, List<ISaintsRenderer>>();
        private readonly List<(string groupPath, ISaintsRenderer renderer)> _renderers =
            new List<(string groupPath, ISaintsRenderer renderer)>();

        private readonly List<string> _orderedKeys = new List<string>();  // no OrderedDict can use...

        private readonly IReadOnlyList<string> _groupPath;
        private readonly ELayout _eLayout;
        private readonly Config _config;

        private GUIStyle _foldoutSmallStyle;
        private GUIStyle _titleLabelStyle;

        private bool _foldout;

        private readonly List<ToggleCheckInfo> _toggleCheckInfos;

        public SaintsRendererGroup(string groupPath, Config config, IReadOnlyList<object> containerObjects)
        {
            _groupPath = RuntimeUtil.SeparatePath(groupPath).ToArray();
            _config = config;
            _eLayout = config.ELayout;
            _foldout = !config.ELayout.HasFlagFast(ELayout.Collapse);

            _toggleCheckInfos = config.Toggles.Select(toggle => GetToggleCheckInfo(toggle, containerObjects)).ToList();
        }

        internal static ToggleCheckInfo GetToggleCheckInfo(ISaintsLayoutToggle toggle, IReadOnlyList<object> targets)
        {
            ToggleType type = toggle switch
            {
                LayoutEnableIfAttribute _ => ToggleType.Enable,
                LayoutReadOnlyAttribute _ => ToggleType.Disable,
                LayoutHideIfAttribute _ => ToggleType.Hide,
                LayoutShowIfAttribute _ => ToggleType.Show,
                _ => throw new ArgumentOutOfRangeException(nameof(toggle), toggle, null),
            };
            return new ToggleCheckInfo(type, toggle.ConditionInfos, targets);
        }

        public void Add(string groupPath, ISaintsRenderer renderer)
        {
            // ReSharper disable once ReplaceSubstringWithRangeIndexer
            string lastId = RuntimeUtil.SeparatePath(groupPath).LastOrDefault() ?? "";

            // ReSharper disable once ConvertIfStatementToNullCoalescingAssignment
            // if(_curSelected == null)
            // {
            //     _curSelected = lastId;
            // }

            if(!_groupIdToRenderer.TryGetValue(lastId, out List<ISaintsRenderer> renderers))
            {
                _groupIdToRenderer[lastId] = renderers = new List<ISaintsRenderer>();
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_SAINTS_EDITOR_LAYOUT
                Debug.Log($"Add Key to `{string.Join('/', _groupPath)}`: `{lastId}` of `{groupPath}`");
#endif
                _orderedKeys.Add(lastId);
            }

            renderers.Add(renderer);
            _renderers.Add((groupPath, renderer));
        }

        public void OnDestroy()
        {
            foreach ((string _, ISaintsRenderer renderer) in _renderers)
            {
                renderer.OnDestroy();
            }
        }

// #if UNITY_2021_3_OR_NEWER
//         private System.Func<string, bool> _searchFunc;
// #endif
        public bool OnSearchField(string searchString)
        {
#if UNITY_2021_3_OR_NEWER
            return OnSearchFieldUIToolkit(searchString);
#endif

#pragma warning disable CS0162 // Unreachable code detected
            // ReSharper disable once HeuristicUnreachableCode
            return false;
#pragma warning restore CS0162 // Unreachable code detected
        }

        public void SetSerializedProperty(SerializedProperty property)
        {
            foreach ((string _, ISaintsRenderer renderer) in _renderers)
            {
                renderer.SetSerializedProperty(property);
            }
        }

        public void RefreshTargets(object[] targets)
        {
            foreach ((string _, ISaintsRenderer renderer) in _renderers)
            {
                renderer.RefreshTargets(targets);
            }
        }

        public override string ToString() => $"<Group path={string.Join('/', _groupPath)} layout={_eLayout}/>";

        private static bool IsFancyBox(ELayout eLayout) => eLayout.HasFlagFast(ELayout.Background) || eLayout.HasFlagFast(ELayout.Tab);

        private static bool NeedIndentCheck(ELayout eLayout) => IsFancyBox(eLayout) ||
                                                                eLayout.HasFlagFast(ELayout.Foldout) ||
                                                                eLayout.HasFlagFast(ELayout.Collapse);

    }
}
