using System;
using System.Collections;
using SaintsField.Editor.UIToolkitElements.LinearProgress;
using SaintsField.Editor.Utils;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.AutoValidator
{
    public class AutoValidatorTargetsElement: VisualElement, IAutoValidatorWatcher
    {
        private const string DisplayNone = "displayNone";
        private const string Hidden = "hidden";

        private readonly AutoValidatorTargets _targets;
        private readonly VisualElement _progress;

        private readonly LinearProgressIndeterminate _linearProgressIndeterminate;
        private readonly LinearProgressDeterminate _linearProgressDeterminate;
        private readonly Label _progressText;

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

            ResetBarDisplay();

            this.Q<Button>("runButton").clicked += OnRun;
        }

        private IVisualElementScheduledItem _task;

        private void ResetBarDisplay()
        {
            _linearProgressIndeterminate.RemoveFromClassList(DisplayNone);
            _linearProgressDeterminate.AddToClassList(DisplayNone);
            _progressText.AddToClassList(Hidden);
        }

        private bool _ticking;

        private void OnRun()
        {
            _progress.RemoveFromClassList(DisplayNone);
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
            _progressText.RemoveFromClassList(Hidden);

            _progressText.text = $"{_cur} / {_total}";
            _linearProgressDeterminate.Progress = (float)_cur / _total;
        }

        public void OnErrorEvent(MainTarget mainTarget, string errorMessage)
        {
        }
    }
}
