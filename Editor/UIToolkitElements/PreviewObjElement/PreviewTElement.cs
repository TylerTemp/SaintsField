using System;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UIElements;
using Image = UnityEngine.UIElements.Image;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.UIToolkitElements.PreviewObjElement
{
    public class PreviewTElement<T>: BindableElement, INotifyValueChanged<T> where T : Object
    {
        private const string NullUssClassName = "null";

        private readonly ObjectField _objectField;
        private readonly VisualElement _textContainer;
        private readonly Label _textType;
        private readonly Image _image;
        private Type _type = typeof(T);
        private readonly Label _objectName;

        private IVisualElementScheduledItem _previewPolling;

        // ReSharper disable once MemberCanBePrivate.Global
        protected PreviewTElement()
        {
            VisualTreeAsset template = Util.LoadResource<VisualTreeAsset>("UIToolkit/PreviewObjectElement/PreviewObjectElement.uxml");
            template.CloneTree(this);

            _objectField = this.Q<ObjectField>();
            _objectField.objectType = _type;
            _objectField.AddToClassList(NullUssClassName);

            _textContainer = this.Q<VisualElement>("textContainer");

            _textType = _textContainer.Q<Label>("textType");
            _textType.text = $"({_type.Name})";

            _objectName = this.Q<Label>("objectName");
            _objectName.text = "";

            _image = this.Q<Image>("backgroundImage");

            _objectField.RegisterValueChangedCallback(evt =>
            {
                evt.StopImmediatePropagation();
                T previous = (T)evt.previousValue;
                T newValue = (T)evt.newValue;

                UpdatePreview(newValue);

                using ChangeEvent<T> outEvt = ChangeEvent<T>.GetPooled(previous, newValue);
                outEvt.target = this;
                SendEvent(outEvt);
            });
        }

        // ReSharper disable once InconsistentNaming
        public Type type
        {
            get => _type;
            set
            {
                Type newType = value != null && typeof(T).IsAssignableFrom(value) ? value : typeof(T);
                if (newType == _type)
                {
                    return;
                }

                _type = newType;
                _objectField.objectType = newType;
                _textType.text = $"({newType.Name})";
            }
        }

        public void SetValueWithoutNotify(T newValue)
        {
            _objectField.SetValueWithoutNotify(newValue);
            UpdatePreview(newValue);
        }

        public T value
        {
            get => _objectField.value as T;
            set
            {
                T previous = _objectField.value as T;
                if (ReferenceEquals(previous, value))
                {
                    return;
                }

                SetValueWithoutNotify(value);

                using ChangeEvent<T> evt = ChangeEvent<T>.GetPooled(previous, value);
                evt.target = this;
                SendEvent(evt);
            }
        }

        private void UpdatePreview(T newValue)
        {
            StopPreviewPolling();

            _objectField.EnableInClassList(NullUssClassName, !newValue);
            _textContainer.style.opacity = newValue ? 0 : 1;

            if (!newValue)
            {
                _image.image = null;
                _objectName.text = "";
                return;
            }

            _objectName.text = newValue.name;

            if (newValue is Texture texture)
            {
                _image.image = texture;
                return;
            }

            Object target = newValue is Component component ? component.gameObject : newValue;

            if (TryApplyAssetPreview(target))
            {
                return;
            }

            // a preview renders asynchronously, so show the thumbnail meanwhile and swap it in once ready
            _image.image = AssetPreview.GetMiniThumbnail(target);

            if (!IsLoadingPreview(target))
            {
                return;
            }

            _previewPolling = schedule.Execute(() =>
            {
                if (!ReferenceEquals(_objectField.value, newValue)
                    || TryApplyAssetPreview(target)
                    || !IsLoadingPreview(target))
                {
                    StopPreviewPolling();
                }
            }).Every(100);
        }

        private void StopPreviewPolling()
        {
            _previewPolling?.Pause();
            _previewPolling = null;
        }

        private bool TryApplyAssetPreview(Object target)
        {
            Texture2D preview;
            try
            {
                preview = AssetPreview.GetAssetPreview(target);
            }
            catch (AssertionException)
            {
                return false;
            }

            if (preview == null || IsLoadingPreview(target))
            {
                return false;
            }

            _image.image = preview;
            return true;
        }

        private static bool IsLoadingPreview(Object target) => target && AssetPreview.IsLoadingAssetPreview(target.
#if UNITY_6000_4_OR_NEWER
            GetEntityId
#else
            GetInstanceID
#endif
                ());
    }
}
