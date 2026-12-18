using System;
using System.Linq;
using SaintsField.Editor.Utils;
using UnityEngine.UIElements;
using Offset = UnityEngine.RectOffset;

namespace SaintsField.Editor.UIToolkitElements.RectOffset
{
    public class RectOffsetField : Foldout, INotifyValueChanged<Offset>
    {
        private readonly IntegerField _left;
        private readonly IntegerField _right;
        private readonly IntegerField _top;
        private readonly IntegerField _bottom;

        private readonly Button _nullButton;

        // ReSharper disable once InconsistentNaming
        public readonly Label labelElement;
        private readonly VisualElement _sideFields;
        private VisualElement _checkMark;

        private bool _isNull;

        public RectOffsetField(string label)
        {
            text = label;
            base.SetValueWithoutNotify(false);

            labelElement = this.Q<Label>();
            Toggle toggleElement = this.Q<Toggle>();
            _checkMark = toggleElement.Q<VisualElement>("unity-checkmark");

            VisualElement firstChild = toggleElement.Children().First();
            // firstChild.style.width = Length.Percent(100);
            firstChild.Add(_nullButton = new Button(() => value = _isNull ? new Offset() : null)
            {
                text = "x",
                tooltip = "Set to Null",
                style =
                {
                    marginLeft = 0,
                    marginRight = 0,
                    paddingLeft = 1,
                    paddingRight = 1,
                    minWidth = 14,
                },
            });

            _sideFields = new VisualElement();
            Add(_sideFields);

            _left = AddSide("Left", (offset, n) => offset.left = n);
            _right = AddSide("Right", (offset, n) => offset.right = n);
            _top = AddSide("Top", (offset, n) => offset.top = n);
            _bottom = AddSide("Bottom", (offset, n) => offset.bottom = n);
        }

        internal void SetReadOnly()
        {
            _sideFields.SetEnabled(false);
            _nullButton.SetEnabled(false);
        }

        public void InHorizontalLayout(bool horizontal)
        {
            SetHorizontal(horizontal, _left);
            SetHorizontal(horizontal, _right);
            SetHorizontal(horizontal, _top);
            SetHorizontal(horizontal, _bottom);
        }

        private static void SetHorizontal(bool horizontal, IntegerField field)
        {
            if (horizontal)
            {
                field.style.flexDirection = FlexDirection.Column;
            }
            else
            {
                field.AddToClassList(IntegerField.alignedFieldUssClassName);
            }
        }

        private IntegerField AddSide(string label, Action<Offset, int> setSide)
        {
            IntegerField field = new IntegerField(label);
            field.RegisterValueChangedCallback(evt =>
            {
                evt.StopPropagation();
                Offset previous = value;
                if (previous == null)
                {
                    Offset created = new Offset();
                    setSide(created, evt.newValue);
                    value = created;
                    return;
                }

                setSide(previous, evt.previousValue);
                SendChangeEvent(previous);
            });
            _sideFields.Add(field);
            return field;
        }

        public void SetValueWithoutNotify(Offset newValue)
        {
            _isNull = newValue == null;
            if (_isNull)
            {
                _nullButton.text = "Null";
                _nullButton.tooltip = "Set to zero";
                // _nullButton.SetEnabled(false);
            }
            else
            {
                _nullButton.text = "x";
                _nullButton.tooltip = "Set to null";
                // _nullButton.SetEnabled(true);
            }

            UIToolkitUtils.SetDisplayStyle(_sideFields, _isNull ? DisplayStyle.None : DisplayStyle.Flex);
            Visibility visibility = _isNull ? Visibility.Hidden : Visibility.Visible;
            if (_checkMark.style.visibility != visibility)
            {
                _checkMark.style.visibility = visibility;
            }

            _left.SetValueWithoutNotify(newValue?.left ?? 0);
            _right.SetValueWithoutNotify(newValue?.right ?? 0);
            _top.SetValueWithoutNotify(newValue?.top ?? 0);
            _bottom.SetValueWithoutNotify(newValue?.bottom ?? 0);
        }

        public new Offset value
        {
            get => _isNull? null: new Offset(_left.value, _right.value, _top.value, _bottom.value);
            set
            {
                Offset previous = this.value;

                if (previous?.left == value?.left && previous?.right == value?.right &&
                    previous?.top == value?.top && previous?.bottom == value?.bottom)
                {
                    return;
                }

                SetValueWithoutNotify(value);
                SendChangeEvent(previous);
            }
        }

        private void SendChangeEvent(Offset previous)
        {
            using ChangeEvent<Offset> evt = ChangeEvent<Offset>.GetPooled(previous, value);

            evt.target = this;
            SendEvent(evt);
        }
    }
}
