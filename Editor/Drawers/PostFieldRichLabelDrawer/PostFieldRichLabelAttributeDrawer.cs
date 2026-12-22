using SaintsField.Editor.Core;
using UnityEditor;

namespace SaintsField.Editor.Drawers.PostFieldRichLabelDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.WrapperPriority)]
#endif
    [CustomPropertyDrawer(typeof(EndTextAttribute), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class PostFieldRichLabelAttributeDrawer: SaintsPropertyDrawer
    {
    }
}
