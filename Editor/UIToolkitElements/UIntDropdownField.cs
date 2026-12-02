#if UNITY_2021_3_OR_NEWER
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using UnityEngine.UIElements;

namespace SaintsField.Editor.UIToolkitElements
{
    public abstract class UIntDropdownElement: BindableElement, INotifyValueChanged<uint>
    {
        protected readonly Label Label;

        protected uint CachedValue;

        public readonly Button Button;

        protected UIntDropdownElement()
        {
            FancyButton fancyButton = new FancyButton();
            fancyButton.DisplayDropdown();

            Button = fancyButton.MainButton;

            // Button.style.flexGrow = 1;

            Label = fancyButton.MainLabel;

            Add(fancyButton);
        }

        public abstract void SetValueWithoutNotify(uint newValue);

        public uint value
        {
            get => CachedValue;
            set
            {
                if (CachedValue == value)
                {
                    return;
                }

                uint previous = this.value;
                SetValueWithoutNotify(value);

                using ChangeEvent<uint> evt = ChangeEvent<uint>.GetPooled(previous, value);
                evt.target = this;
                SendEvent(evt);
            }
        }

        public void SetShowMixedValue(bool showMixedValue)
        {
            if (showMixedValue)
            {
                Label.text = "-";
            }
            else
            {
                SetValueWithoutNotify(value);
            }
        }
    }

    public class UIntDropdownField: BaseField<uint>
    {
        public readonly Button Button;
        private readonly UIntDropdownElement _element;

        public UIntDropdownField(string label, UIntDropdownElement uintDropdownElement) : base(label, uintDropdownElement)
        {
            _element = uintDropdownElement;
            Button = uintDropdownElement.Button;
            uintDropdownElement.SetValueWithoutNotify(base.value);
            AddToClassList(alignedFieldUssClassName);
            AddToClassList(SaintsPropertyDrawer.ClassAllowDisable);

            style.flexShrink = 1;
            uintDropdownElement.RegisterValueChangedCallback(evt =>
            {
                evt.StopPropagation();
                value = evt.newValue;
            });
        }

        public override void SetValueWithoutNotify(uint newValue)
        {
            base.SetValueWithoutNotify(newValue);
            _element.SetValueWithoutNotify(newValue);
        }

        protected override void UpdateMixedValueContent()
        {
            _element.SetShowMixedValue(showMixedValue);
        }
    }
}
#endif
