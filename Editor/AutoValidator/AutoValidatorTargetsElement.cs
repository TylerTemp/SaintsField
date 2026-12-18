using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SaintsField.Editor.UIToolkitElements.LinearProgress;
using SaintsField.Editor.Utils;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace SaintsField.Editor.AutoValidator
{
    public class AutoValidatorTargetsElement: VisualElement, IAutoValidatorWatcher
    {
        private const string DisplayNone = "displayNone";
        // private const string Hidden = "hidden";

        private readonly AutoValidatorTargets _targets;
        private readonly VisualElement _progress;

        private readonly LinearProgressIndeterminate _linearProgressIndeterminate;
        private readonly LinearProgressDeterminate _linearProgressDeterminate;
        private readonly Label _progressText;
        private readonly HelpBox _resultBox;
        private readonly Button _runButton;
        private readonly Button _stopButton;
        private readonly Button _fixAllButton;
        private readonly Dictionary<MainTarget, AutoValidatorFixerGroupElement> _groups =
            new Dictionary<MainTarget, AutoValidatorFixerGroupElement>();
        private readonly Dictionary<MainTarget, (Scene scene, bool remove)> _retainedScenes =
            new Dictionary<MainTarget, (Scene, bool)>();
        private IEnumerator _runner;

        public AutoValidatorTargetsElement(AutoValidatorTargets targets)
        {
            _targets = targets;

            VisualTreeAsset template = Util.LoadResource<VisualTreeAsset>("UIToolkit/AutoValidatorPanel/AutoValidatorPanel.uxml");
            template.CloneTree(this);

            _progress = this.Q<VisualElement>("progress");

            _linearProgressIndeterminate = _progress.Q<LinearProgressIndeterminate>();
            _linearProgressDeterminate = _progress.Q<LinearProgressDeterminate>();
            _progressText = _progress.Q<Label>("progressText");

            _resultBox = this.Q<HelpBox>("resultBox");

            _fixAllButton = this.Q<Button>("fixAllButton");
            _fixAllButton.clicked += OnFixAllButton;

            _runButton = this.Q<Button>("runButton");
            _runButton.clicked += OnRun;
            _stopButton = this.Q<Button>("stopButton");
            _stopButton.clicked += OnStop;
            RegisterCallback<DetachFromPanelEvent>(_ => OnStop());
            ResetBarDisplay();
        }

        private IEnumerable<Scene> OpenScenes()
        {
            string[] paths = _targets.GetAllScene().ToArray();
            OnTotalEvent(paths.Length);
            foreach (string path in paths)
            {
                MainTarget target = new MainTarget(path);
                Scene scene = SceneManager.GetSceneByPath(path);
                bool alreadyLoaded = scene.isLoaded;
                bool remove = !scene.IsValid();
                if (!alreadyLoaded)
                {
                    try
                    {
                        scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                    }
                    catch (Exception e)
                    {
                        OnErrorEvent(target, e.Message);
                        OnCurPumpEvent(1);
                        continue;
                    }
                }

                try
                {
                    if (scene.isLoaded)
                    {
                        yield return scene;
                    }
                    else
                    {
                        OnErrorEvent(target, $"Could not load scene '{path}'.");
                    }
                }
                finally
                {
                    if (!alreadyLoaded && scene.isLoaded)
                    {
                        _retainedScenes.Add(target, (scene, remove));
                        ReleaseIfUnused(target);
                    }
                }
                OnCurPumpEvent(1);
            }
        }

        private void ReleaseIfUnused(MainTarget target)
        {
            if (!_retainedScenes.TryGetValue(target, out var opened)
                || (_groups.TryGetValue(target, out AutoValidatorFixerGroupElement group) && group.HasResults))
            {
                return;
            }

            _retainedScenes.Remove(target);
            if (opened.scene.IsValid() && opened.scene.isLoaded && !opened.scene.isDirty)
            {
                EditorSceneManager.CloseScene(opened.scene, opened.remove);
            }
        }

        private void OnStop()
        {
            _task?.Pause();
            _task = null;
            (_runner as IDisposable)?.Dispose();
            _runner = null;
            foreach (AutoValidatorFixerGroupElement group in _groups.Values)
            {
                group.RemoveFromHierarchy();
            }
            _groups.Clear();
            foreach (MainTarget target in _retainedScenes.Keys.ToArray())
            {
                ReleaseIfUnused(target);
            }
            ResetBarDisplay();
        }

        private void OnFixAllButton()
        {
            foreach (AutoValidatorFixerGroupElement group in _groups.Values)
            {
                group.FixAll();
            }
        }

        private void RefreshFixAllButton()
        {
            _fixAllButton.SetEnabled(_groups.Values.Any(group => group.CanFix));
        }

        private IVisualElementScheduledItem _task;

        private void ResetBarDisplay()
        {
            _runButton.RemoveFromClassList(DisplayNone);
            _stopButton.AddToClassList(DisplayNone);
            _progress.AddToClassList(DisplayNone);
            _resultBox.AddToClassList(DisplayNone);
            _total = _cur = 0;
            _linearProgressDeterminate.Progress = 0;
            _linearProgressIndeterminate.RemoveFromClassList(DisplayNone);
            _linearProgressDeterminate.AddToClassList(DisplayNone);
            // _progressText.AddToClassList(Hidden);
            _progressText.text = "--";
            _fixAllButton.AddToClassList(DisplayNone);
            _fixAllButton.SetEnabled(false);
        }

        private bool _ticking;

        private void OnRun()
        {
            _runButton.AddToClassList(DisplayNone);
            _stopButton.RemoveFromClassList(DisplayNone);
            _progress.RemoveFromClassList(DisplayNone);

            _runner = Entrance.RunWithWatcher(this, _targets.folderSearches, OpenScenes(), _targets.extraResources);
            TimeSpan timeSpan = TimeSpan.FromMilliseconds(8);
            _task = schedule.Execute(() =>
            {
                if (_ticking)
                {
                    return;
                }

                _ticking = true;
                try
                {
                    DateTime dt = DateTime.UtcNow;
                    while (_runner != null && DateTime.UtcNow - dt < timeSpan)
                    {
                        if (!_runner.MoveNext())
                        {
                            _task.Pause();
                            _runner = null;
                            _resultBox.RemoveFromClassList(DisplayNone);
                            break;
                        }
                    }
                }
                catch
                {
                    _task.Pause();
                    throw;
                }
                finally
                {
                    _ticking = false;
                }
            }).Every(1);
        }

        private int _total;
        private int _cur;

        public void OnTotalEvent(int addTotal)
        {
            _total += addTotal;
            // Debug.Log($"total + {addTotal} = {_total}");
            RefreshProgress();
        }

        public void OnCurPumpEvent(int curPump)
        {
            _cur += curPump;
            // Debug.Log($"cur + {curPump} = {_cur}");
            RefreshProgress();
        }

        private void RefreshProgress()
        {
            if (_total == 0)
            {
                return;
            }
            _linearProgressIndeterminate.AddToClassList(DisplayNone);
            _linearProgressDeterminate.RemoveFromClassList(DisplayNone);
            // _progressText.RemoveFromClassList(Hidden);

            _progressText.text = $"{_cur} / {_total}";
            _linearProgressDeterminate.Progress = (float)_cur / _total;
        }

        private AutoValidatorFixerGroupElement GetGroup(MainTarget mainTarget)
        {
            if (!_groups.TryGetValue(mainTarget, out AutoValidatorFixerGroupElement group))
            {
                group = new AutoValidatorFixerGroupElement(mainTarget);
                group.Fixed += RefreshFixAllButton;
                if (mainTarget.Type == MainTargetType.ScenePath)
                {
                    group.Fixed += () => ReleaseIfUnused(mainTarget);
                }
                _groups.Add(mainTarget, group);
                Add(group);
            }
            return group;
        }

        public void OnErrorEvent(MainTarget mainTarget, string errorMessage)
        {
            GetGroup(mainTarget).AddError(errorMessage);
        }

        public void OnResultEvent(MainTarget mainTarget, AutoValidatorResult result)
        {
            GetGroup(mainTarget).AddResult(result);
            _fixAllButton.RemoveFromClassList(DisplayNone);
            if (result.FixerResult.CanFix)
            {
                _fixAllButton.SetEnabled(true);
            }
        }
    }
}
