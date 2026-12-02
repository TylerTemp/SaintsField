#if UNITY_6000_0_OR_NEWER
using System.Collections.Generic;
using System.Linq;
using SaintsField.Editor.UIToolkitElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.Drawers.LayerDrawer
{
    public class RenderingLayerMaskDropdownElement: UIntDropdownElement
    {
        public void BindDrop(VisualElement root)
        {
            Button.clicked += () =>
            {
                RenderingLayerMaskUtils.MakeDropdown(CachedValue, root, newValue => value = newValue);
            };
        }

        public override void SetValueWithoutNotify(uint newValue)
        {
            CachedValue = newValue;

            Button.tooltip = "";

            if (newValue == 0u)
            {
                Label.text = "<b>Nothing</b>";
                return;
            }

            uint everything = RenderingLayerMaskUtils.GetAllRenderingLayersMask();
            if (everything != 0u && newValue == everything)
            {
                Label.text = "<b>Everything</b>";
                return;
            }

            List<string> labels = new List<string>();
            uint definedMask = 0u;
            foreach (RenderingLayerMaskUtils.RenderingLayerInfo layerInfo in RenderingLayerMaskUtils.GetAllRenderingLayers())
            {
                definedMask |= layerInfo.Mask;

                if ((layerInfo.Mask & newValue) != 0u)
                {
                    labels.Add(RenderingLayerMaskUtils.LayerInfoLabelUIToolkit(layerInfo));
                }
            }

            uint undefinedBits = newValue & ~definedMask;
            if (undefinedBits != 0u)
            {
                labels.Add($"<color=red>?</color> {undefinedBits}");
                Button.tooltip = "Invalid rendering layer value";
            }
            else if (labels.Count > 1)
            {
                Button.tooltip = "Multiple rendering layers selected";
            }

            Label.text = labels.Count > 0
                ? string.Join(", ", labels)
                : $"<color=red>?</color> {newValue}";
        }
    }

    public class RenderingLayerMaskDropdownField : UIntDropdownField
    {
        private RenderingLayerMaskDropdownField(string label, RenderingLayerMaskDropdownElement visualInput)
            : base(label, visualInput)
        {
            visualInput.BindDrop(this);
        }

        public RenderingLayerMaskDropdownField(string label) : this(label, new RenderingLayerMaskDropdownElement())
        {
        }
    }
}
#endif
