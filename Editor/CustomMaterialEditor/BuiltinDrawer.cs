using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor
{
    public abstract class BuiltinDrawer: VisualElement
    {
        // void UpdateMixedValueContent(bool showMixedValue);
        public abstract void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup);
    }
}
