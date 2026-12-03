#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.Conditions
{
    public class MaterialConditionBinding: IMaterialTickable
    {
        private readonly IReadOnlyList<MaterialConditionAttr> _conditions;
        private readonly Material _material;

        private readonly VisualElement _displayTarget;
        private readonly VisualElement _enableTarget;

        public MaterialConditionBinding(IReadOnlyList<MaterialConditionAttr> conditions, Material material,
            VisualElement displayTarget, VisualElement enableTarget)
        {
            _conditions = conditions;
            _material = material;
            _displayTarget = displayTarget;
            _enableTarget = enableTarget;
        }

        public void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            (bool shown, bool disabled) =
                MaterialConditionEvaluator.Evaluate(_conditions, _material, propsLookup);

            if (_enableTarget.enabledSelf == disabled)
            {
                _enableTarget.SetEnabled(!disabled);
            }

            UIToolkitUtils.SetDisplayStyle(_displayTarget, shown ? DisplayStyle.Flex : DisplayStyle.None);
        }
    }
}
#endif
