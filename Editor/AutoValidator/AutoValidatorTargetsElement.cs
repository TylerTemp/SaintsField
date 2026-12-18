using System;
using System.Collections;
using System.Collections.Generic;
using SaintsField.Editor.AutoRunner;
using SaintsField.Editor.UIToolkitElements.LinearProgress;
using SaintsField.Editor.Utils;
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
        private readonly Button _fixAllButton;

        public AutoValidatorTargetsElement(AutoValidatorTargets targets)
        {
            _targets = targets;

            VisualTreeAsset template = Util.LoadResource<VisualTreeAsset>("UIToolkit/AutoValidatorPanel/AutoValidatorPanel.uxml");
            template.CloneTree(this);

            _progress = this.Q<VisualElement>("progress");
            _progress.AddToClassList(DisplayNone);

            _linearProgressIndeterminate = _progress.Q<LinearProgressIndeterminate>();
            _linearProgressDeterminate = _progress.Q<LinearProgressDeterminate>();
            _progressText = _progress.Q<Label>("progressText");

            _resultBox = this.Q<HelpBox>("resultBox");
            _resultBox.AddToClassList(DisplayNone);

            _fixAllButton = this.Q<Button>("fixAllButton");
            _fixAllButton.clicked += OnFixAllButton;

            ResetBarDisplay();

            this.Q<Button>("runButton").clicked += OnRun;
        }

        private void OnFixAllButton()
        {
            _fixAllButton.SetEnabled(false);

            foreach (AutoRunnerFixerResult autoRunnerFixerResult in _allFixable)
            {
                autoRunnerFixerResult.Callback();
            }
        }

        private IVisualElementScheduledItem _task;

        private void ResetBarDisplay()
        {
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
            _progress.RemoveFromClassList(DisplayNone);
            _resultBox.AddToClassList(DisplayNone);
            _total = _cur = 0;
            _linearProgressDeterminate.Progress = 0;
            ResetBarDisplay();

            _task?.Pause();

            IEnumerator runner = Entrance.Run(this, _targets.folderSearches);
            TimeSpan timeSpan = TimeSpan.FromMilliseconds(8);
            _task = schedule.Execute(() =>
            {
                if (_ticking)
                {
                    return;
                }

                _ticking = true;
                DateTime dt = DateTime.UtcNow;
                while (DateTime.UtcNow - dt < timeSpan)
                {
                    if (!runner.MoveNext())
                    {
                        _task.Pause();
                        _ticking = false;
                        _resultBox.RemoveFromClassList(DisplayNone);
                        break;
                    }
                }

                _ticking = false;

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

        public void OnErrorEvent(MainTarget mainTarget, string errorMessage)
        {
        }

        private readonly List<AutoRunnerFixerResult> _allFixable = new  List<AutoRunnerFixerResult>();

        public void OnResultEvent(MainTarget mainTarget, AutoRunnerFixerResult fixer)
        {
            _fixAllButton.RemoveFromClassList(DisplayNone);
            if (fixer.CanFix)
            {
                _allFixable.Add(fixer);
                _fixAllButton.SetEnabled(true);
            }
        }
    }
}
