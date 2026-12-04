#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers;
using SaintsField.Editor.CustomMaterialEditor.Conditions;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.Layout
{
    public class MaterialPropertyLeafRenderer: IMaterialLayoutRenderer
    {
        public bool InAnyHorizontalLayout { get; set; }
        public bool InDirectHorizontalLayout { get; set; }

        private readonly VisualElement _pack;
        private readonly BuiltinTypeDrawer _coreField;
        private readonly Material _material;
        private readonly ICollection<IMaterialTickable> _tickables;

        private readonly List<MaterialConditionAttr> _conditions = new List<MaterialConditionAttr>();

        public MaterialPropertyLeafRenderer(VisualElement pack, BuiltinTypeDrawer coreField, Material material,
            ICollection<IMaterialTickable> tickables)
        {
            _pack = pack;
            _coreField = coreField;
            _material = material;
            _tickables = tickables;
        }

        public void AddConditions(IReadOnlyList<MaterialConditionAttr> conditions) => _conditions.AddRange(conditions);

        public VisualElement CreateVisualElement()
        {
            _pack.style.flexGrow = InDirectHorizontalLayout
                ? 1
                : InAnyHorizontalLayout
                    ? 0
                    : 1;
            _pack.style.flexShrink = 1;

            _coreField?.SetInHorizontalLayout(InAnyHorizontalLayout);

            if (_conditions.Count > 0)
            {
                _tickables.Add(new MaterialConditionBinding(_conditions, _material, _pack, _pack));
            }

            return _pack;
        }
    }
}
#endif
