#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using SaintsField.Editor.CustomMaterialEditor.Conditions;

namespace SaintsField.Editor.CustomMaterialEditor.Layout
{
    public class MaterialLayoutGroupInfo
    {
        public string Name;
        public string AbsPath;
        public List<MaterialLayoutGroupInfo> Children;
        public MaterialLayoutGroup.Config Config;
        public IMaterialLayoutRenderer Renderer;

        public List<MaterialConditionAttr> Conditions = new List<MaterialConditionAttr>();
    }
}
#endif
