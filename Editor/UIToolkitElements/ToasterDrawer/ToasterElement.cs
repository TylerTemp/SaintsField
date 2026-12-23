#if UNITY_2021_3_OR_NEWER
using System;
using SaintsField.Editor.UIToolkitElements.LinearProgress;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace SaintsField.Editor.UIToolkitElements.ToasterDrawer
{
#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class ToasterElement : VisualElement
    {
#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<ToasterElement, UxmlTraits> { }
#endif

        private static readonly string[] TypeClasses =
        {
            "toaster--default",
            "toaster--success",
            "toaster--info",
            "toaster--warning",
            "toaster--error",
            "toaster--loading",
        };

        private static VisualTreeAsset _template;

        private readonly VisualElement _toaster;
        private readonly Image _customIcon;
        private readonly LinearProgressDeterminate _countdownBar;
        private readonly LinearProgressIndeterminate _loadingBar;
        private IVisualElementScheduledItem _dismissTask;
        private IVisualElementScheduledItem _progressTask;
        private Action _action;
        private long _durationMilliseconds;
        private long _remainingMilliseconds;
        private double _dismissAt;
        private bool _pointerOver;
        private bool _closeRequested;
        private bool _useDefaultDuration;

        // public readonly VisualElement Icon;
        public readonly Label Text;
        public readonly Label Description;
        public readonly Button ActionButton;
        public readonly Button CloseButton;

        public ToasterType Type { get; private set; }

        public readonly UnityEvent<ToasterElement> Dismissed = new UnityEvent<ToasterElement>();
        public readonly UnityEvent<ToasterElement> AutoClosed = new UnityEvent<ToasterElement>();

        public ToasterElement()
        {
            _template ??= Util.LoadResource<VisualTreeAsset>("UIToolkit/Toaster/toaster.uxml");
            TemplateContainer root = _template.CloneTree();
            hierarchy.Add(root);

            _toaster = root.Q<VisualElement>("toaster");
            // Icon = root.Q<VisualElement>("icon");
            _countdownBar = root.Q<LinearProgressDeterminate>();
            _loadingBar = root.Q<LinearProgressIndeterminate>();
            _customIcon = root.Q<Image>("custom-icon");
            _customIcon.scaleMode = ScaleMode.ScaleToFit;
            Text = root.Q<Label>("text");
            Description = root.Q<Label>("description");
            ActionButton = root.Q<Button>("action");
            CloseButton = root.Q<Button>("close");

            ActionButton.clicked += OnActionClicked;
            CloseButton.clicked += Dismiss;
            _toaster.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button == 0 && Type != ToasterType.Loading && _durationMilliseconds > 0)
                {
                    Dismiss();
                }
            });
            _toaster.RegisterCallback<PointerEnterEvent>(_ =>
            {
                _pointerOver = true;
                PauseDismissTimer();
            });
            _toaster.RegisterCallback<PointerLeaveEvent>(_ =>
            {
                _pointerOver = false;
                StartDismissTimer();
            });
            RegisterCallback<AttachToPanelEvent>(_ => StartDismissTimer());
            RegisterCallback<DetachFromPanelEvent>(_ => PauseDismissTimer());

            SetType(ToasterType.Default);
            SetDescription(null);
            SetCloseButton(false);
            SetAction(null, null);
        }

        public ToasterElement(string message, ToasterType type = ToasterType.Default) : this()
        {
            Show(message, type);
        }

        public ToasterElement Toast(
            string message,
            string actionLabel = null,
            Action action = null,
            long durationMilliseconds = 0,
            bool showIcon = true)
        {
            return Show(message, ToasterType.Default, actionLabel, action, durationMilliseconds, showIcon);
        }

        public ToasterElement Default(
            string message,
            string actionLabel = null,
            Action action = null,
            long durationMilliseconds = 0,
            bool showIcon = true)
        {
            return Toast(message, actionLabel, action, durationMilliseconds, showIcon);
        }

        public ToasterElement Success(
            string message,
            string actionLabel = null,
            Action action = null,
            long durationMilliseconds = 0,
            bool showIcon = true)
        {
            return Show(message, ToasterType.Success, actionLabel, action, durationMilliseconds, showIcon);
        }

        public ToasterElement Info(
            string message,
            string actionLabel = null,
            Action action = null,
            long durationMilliseconds = 0,
            bool showIcon = true)
        {
            return Show(message, ToasterType.Info, actionLabel, action, durationMilliseconds, showIcon);
        }

        public ToasterElement Warning(
            string message,
            string actionLabel = null,
            Action action = null,
            long durationMilliseconds = 0,
            bool showIcon = true)
        {
            return Show(message, ToasterType.Warning, actionLabel, action, durationMilliseconds, showIcon);
        }

        public ToasterElement Error(
            string message,
            string actionLabel = null,
            Action action = null,
            long durationMilliseconds = 0,
            bool showIcon = true)
        {
            return Show(message, ToasterType.Error, actionLabel, action, durationMilliseconds, showIcon);
        }

        public ToasterElement Loading(
            string message,
            string actionLabel = null,
            Action action = null,
            bool showIcon = true)
        {
            return Show(message, ToasterType.Loading, actionLabel, action, 0, showIcon);
        }

        public ToasterElement Action(
            string message,
            string actionLabel,
            Action action,
            long durationMilliseconds = 0,
            bool showIcon = true)
        {
            return Show(message, ToasterType.Default, actionLabel, action, durationMilliseconds, showIcon);
        }

        public ToasterElement Show(
            string message,
            ToasterType type = ToasterType.Default,
            string actionLabel = null,
            Action action = null,
            long durationMilliseconds = 0,
            bool showIcon = true)
        {
            PauseDismissTimer();

            _closeRequested = false;
            _useDefaultDuration = type != ToasterType.Loading && durationMilliseconds <= 0;
            _remainingMilliseconds = type == ToasterType.Loading ? 0 : Math.Max(0, durationMilliseconds);
            _durationMilliseconds = _remainingMilliseconds;
            Text.text = message ?? string.Empty;
            SetType(type);
            ShowIcon(showIcon);
            SetAction(actionLabel, action);
            StartDismissTimer();
            return this;
        }

        public void SetType(ToasterType type)
        {
            foreach (string className in TypeClasses)
            {
                _toaster.RemoveFromClassList(className);
            }

            Type = type;
            _toaster.AddToClassList(GetTypeClass(type));
            Color progressColor = GetProgressColor(type);
            _countdownBar.SetColor(progressColor);
            _loadingBar.SetColor(progressColor);
            UpdateProgress();
        }

        public void ShowIcon(bool show)
        {
            _toaster.EnableInClassList("toaster--hide-icon", !show);
        }

        public void SetAction(string label, Action action)
        {
            _action = action;
            bool show = !string.IsNullOrEmpty(label);
            ActionButton.text = label ?? string.Empty;
            _toaster.EnableInClassList("toaster--hide-action", !show);
        }

        public void SetDescription(string description)
        {
            Description.text = description ?? string.Empty;
            _toaster.EnableInClassList("toaster--hide-description", string.IsNullOrEmpty(description));
        }

        public void SetCustomIcon(string iconPath, Color? iconColor = null)
        {
            Texture2D texture = string.IsNullOrEmpty(iconPath)
                ? null
                : Util.LoadResource<Texture2D>(iconPath);
            _customIcon.image = texture;
            _customIcon.tintColor = iconColor ?? Color.white;
            _toaster.EnableInClassList("toaster--custom-icon", texture != null);
        }

        public void SetCloseButton(bool show)
        {
            _toaster.EnableInClassList("toaster--hide-close", !show);
        }

        public void Dismiss()
        {
            RequestClose(Dismissed);
        }

        internal void ApplyDefaultDuration(long durationMilliseconds)
        {
            if (!_useDefaultDuration)
            {
                return;
            }

            _useDefaultDuration = false;
            _remainingMilliseconds = Math.Max(0, durationMilliseconds);
            _durationMilliseconds = _remainingMilliseconds;
            StartDismissTimer();
        }

        internal void SetDuration(double durationMilliseconds)
        {
            PauseDismissTimer();
            _useDefaultDuration = false;
            _remainingMilliseconds = double.IsPositiveInfinity(durationMilliseconds) || durationMilliseconds <= 0
                ? 0
                : (long)Math.Min(long.MaxValue, Math.Ceiling(durationMilliseconds));
            _durationMilliseconds = _remainingMilliseconds;
            StartDismissTimer();
        }

        internal void SetGhostStyle(bool ghost)
        {
            _toaster.EnableInClassList("toaster--ghost", ghost);
        }

        private void OnActionClicked()
        {
            _action?.Invoke();
            Dismiss();
        }

        private void StartDismissTimer()
        {
            UpdateProgress();
            if (_closeRequested || _pointerOver || panel == null || _dismissTask != null || _remainingMilliseconds <= 0)
            {
                return;
            }

            _dismissAt = EditorApplication.timeSinceStartup + _remainingMilliseconds / 1000d;
            _dismissTask = schedule.Execute(() =>
            {
                _dismissTask = null;
                _remainingMilliseconds = 0;
                RequestClose(AutoClosed);
            }).StartingIn(_remainingMilliseconds);
            _progressTask = schedule.Execute(UpdateProgress).Every(16);
        }

        private void PauseDismissTimer()
        {
            if (_dismissTask != null)
            {
                _remainingMilliseconds = Math.Max(0,
                    (long)Math.Ceiling((_dismissAt - EditorApplication.timeSinceStartup) * 1000d));
                _dismissTask.Pause();
                _dismissTask = null;
            }

            _progressTask?.Pause();
            _progressTask = null;
            UpdateProgress();
        }

        private void UpdateProgress()
        {
            bool loading = Type == ToasterType.Loading && !_closeRequested;
            _loadingBar.style.display = loading ? DisplayStyle.Flex : DisplayStyle.None;
            _countdownBar.style.display = !loading && !_closeRequested && _durationMilliseconds > 0
                ? DisplayStyle.Flex
                : DisplayStyle.None;
            double remaining = _dismissTask == null
                ? _remainingMilliseconds
                : Math.Max(0, (_dismissAt - EditorApplication.timeSinceStartup) * 1000d);
            _countdownBar.Progress = _durationMilliseconds > 0
                ? (float)(remaining / _durationMilliseconds)
                : 0;
        }

        private void RequestClose(UnityEvent<ToasterElement> closeEvent)
        {
            if (_closeRequested)
            {
                return;
            }

            _closeRequested = true;
            PauseDismissTimer();
            closeEvent.Invoke(this);
        }

        private static Color GetProgressColor(ToasterType type)
        {
            // Lighter shades keep the progress visible against each toast's background.
            return type switch
            {
                ToasterType.Success => new Color32(112, 220, 139, 255),
                ToasterType.Info => new Color32(103, 194, 245, 255),
                ToasterType.Warning => new Color32(255, 195, 92, 255),
                ToasterType.Error => new Color32(255, 137, 137, 255),
                ToasterType.Loading => new Color32(151, 202, 255, 255),
                _ => new Color32(210, 210, 210, 255),
            };
        }

        private static string GetTypeClass(ToasterType type)
        {
            int index = (int)type;
            if (index >= 0 && index < TypeClasses.Length)
            {
                return TypeClasses[index];
            }

            return TypeClasses[0];
        }
    }
}
#endif
