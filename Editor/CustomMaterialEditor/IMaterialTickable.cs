#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using UnityEditor;

namespace SaintsField.Editor.CustomMaterialEditor
{
    public interface IMaterialTickable
    {
        void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup);
    }
}
#endif
