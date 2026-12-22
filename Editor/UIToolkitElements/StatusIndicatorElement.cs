#if UNITY_2021_3_OR_NEWER
using System.Collections.Generic;
using SaintsField.Editor.UIToolkitElements.LinearProgress;
using SaintsField.Editor.Utils;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.UIToolkitElements
{
#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class StatusIndicatorElement: VisualElement
    {
#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<StatusIndicatorElement, UxmlTraits> { }
#endif

        private static VisualTreeAsset _treeRowTemplate;
        public readonly VisualElement Loading;
        private readonly VisualElement _ok;
        private readonly VisualElement _error;
        private readonly VisualElement _pause;
        private readonly VisualElement _warning;
        private readonly LinearProgressDeterminate _progressBar;
        private readonly LinearProgressIndeterminate _loadingBar;

        // ReSharper disable once MemberCanBePrivate.Global
        public StatusIndicatorElement()
        {
            _treeRowTemplate ??= Util.LoadResource<VisualTreeAsset>("UIToolkit/StatusIndicator/StatusIndicator.uxml");
            TemplateContainer root = _treeRowTemplate.CloneTree();
            root.pickingMode = PickingMode.Ignore;
            Loading = root.Q<VisualElement>("ProgressBarContainer");
            _loadingBar = root.Q<LinearProgressIndeterminate>();
            _ok = root.Q<VisualElement>("OK");
            _error = root.Q<VisualElement>("Error");
            _pause = root.Q<VisualElement>("Pause");
            _warning = root.Q<VisualElement>("Warning");
            _progressBar = root.Q<LinearProgressDeterminate>();

            _pendingTasks[Loading] = new List<IVisualElementScheduledItem>();
            _pendingTasks[_ok] = new List<IVisualElementScheduledItem>();
            _pendingTasks[_error] = new List<IVisualElementScheduledItem>();
            _pendingTasks[_pause] = new List<IVisualElementScheduledItem>();
            _pendingTasks[_warning] = new List<IVisualElementScheduledItem>();
            _displayStatus[Loading] = false;
            _displayStatus[_ok] = false;
            _displayStatus[_error] = false;
            _displayStatus[_pause] = false;
            _displayStatus[_warning] = false;

            hierarchy.Add(root);
            EnsureHide(Loading);
        }

        // private bool _isLoading;

        public void EnsureLoading(bool needLoading, float progress)
        {
            if (!needLoading)
            {
                EnsureHide(Loading);
                return;
            }

            if (!_displayStatus[Loading])
            {
                EnsureHide(_ok);
                EnsureHide(_error);
                EnsureHide(_pause);
                EnsureHide(_warning);
                PlayShow(Loading);
            }

            UIToolkitUtils.SetDisplayStyle(_progressBar, progress >= 0 ? DisplayStyle.Flex : DisplayStyle.None);
            UIToolkitUtils.SetDisplayStyle(_loadingBar, progress >= 0 ? DisplayStyle.None : DisplayStyle.Flex);
            if (progress >= 0)
            {
                _progressBar.Progress = progress;
            }
        }

        public void PlayLoading()
        {
            bool curDisplaying = _displayStatus[Loading];

            EnsureHide(_ok);
            EnsureHide(_error);
            EnsureHide(_pause);
            EnsureHide(_warning);

            if(curDisplaying)
            {
                // Debug.Log("play loading hide current");
                EnsureHide(Loading);
                _pendingTasks[Loading].Add(schedule.Execute(() => PlayShow(Loading)).StartingIn(100));
            }
            else
            {
                // Debug.Log("play loading now");
                PlayShow(Loading);
            }

            _displayStatus[Loading] = true;
            UIToolkitUtils.SetDisplayStyle(_progressBar, DisplayStyle.None);
            UIToolkitUtils.SetDisplayStyle(_loadingBar, DisplayStyle.Flex);
        }

        public void PlayOk()
        {
            EnsureHide(Loading);
            EnsureHide(_error);
            EnsureHide(_pause);
            EnsureHide(_warning);

            if (_displayStatus[_ok])
            {
                EnsureHide(_ok);
                _pendingTasks[_ok].Add(schedule.Execute(() =>
                {
                    PlayShow(_ok);
                    TimeoutHide(_ok);
                }).StartingIn(100));
            }
            else
            {
                PlayShow(_ok);
                TimeoutHide(_ok);
            }
            _displayStatus[_ok] = true;
        }

        public void PlayError()
        {
            EnsureHide(Loading);
            EnsureHide(_ok);
            EnsureHide(_pause);
            EnsureHide(_warning);

            if (_displayStatus[_error])
            {
                EnsureHide(_error);
                _pendingTasks[_error].Add(schedule.Execute(() =>
                {
                    PlayShow(_error);
                    TimeoutHide(_error);
                }).StartingIn(100));
            }
            else
            {
                PlayShow(_error);
                TimeoutHide(_error);
            }
            _displayStatus[_error] = true;
        }

        public void PlayPause()
        {
            EnsureHide(Loading);
            EnsureHide(_ok);
            EnsureHide(_error);
            EnsureHide(_warning);

            if (_displayStatus[_pause])
            {
                EnsureHide(_pause);
                _pendingTasks[_pause].Add(schedule.Execute(() =>
                {
                    PlayShow(_pause);
                    TimeoutHide(_pause);
                }).StartingIn(100));
            }
            else
            {
                PlayShow(_pause);
                TimeoutHide(_pause);
            }
            _displayStatus[_pause] = true;
        }

        public void PlayWarning()
        {
            EnsureHide(Loading);
            EnsureHide(_ok);
            EnsureHide(_error);
            EnsureHide(_pause);

            if (_displayStatus[_warning])
            {
                EnsureHide(_warning);
                _pendingTasks[_warning].Add(schedule.Execute(() =>
                {
                    PlayShow(_warning);
                    TimeoutHide(_warning);
                }).StartingIn(100));
            }
            else
            {
                PlayShow(_warning);
                TimeoutHide(_warning);
            }
            _displayStatus[_warning] = true;
        }

        private readonly Dictionary<VisualElement, List<IVisualElementScheduledItem>> _pendingTasks =
            new Dictionary<VisualElement, List<IVisualElementScheduledItem>>();
        private readonly Dictionary<VisualElement, bool> _displayStatus =
            new Dictionary<VisualElement, bool>();


        private void CleanTasks(VisualElement el)
        {
            List<IVisualElementScheduledItem> pending = _pendingTasks[el];
            foreach (IVisualElementScheduledItem pt in pending)
            {
                pt.Pause();
            }
            pending.Clear();
        }

        private void PlayShow(VisualElement el)
        {
            _displayStatus[el] = true;
            CleanTasks(el);
            if (el == Loading)
            {
                UIToolkitUtils.SetDisplayStyle(Loading, DisplayStyle.Flex);
            }

            el.RemoveFromClassList("show");

            IVisualElementScheduledItem showTask = el.schedule.Execute(() =>
                {
                    el.AddToClassList("show");
                });
            showTask.ExecuteLater(1);
            _pendingTasks[el].Add(showTask);
        }

        private void TimeoutHide(VisualElement el)
        {
            IVisualElementScheduledItem hideTask = el.schedule.Execute(() =>
            {
                _displayStatus[el] = false;
                // Debug.Log("Hide");
                el.RemoveFromClassList("show");
                // el.AddToClassList("hide");
            });
            hideTask.ExecuteLater(2000);
            _pendingTasks[el].Add(hideTask);
        }

        private void EnsureHide(VisualElement el)
        {
            _displayStatus[el] = false;
            CleanTasks(el);
            el.RemoveFromClassList("show");
            if (el == Loading)
            {
                UIToolkitUtils.SetDisplayStyle(Loading, DisplayStyle.None);
                UIToolkitUtils.SetDisplayStyle(_loadingBar, DisplayStyle.None);
                UIToolkitUtils.SetDisplayStyle(_progressBar, DisplayStyle.None);
                _progressBar.Progress = 0;
            }
        }
    }
}
#endif
