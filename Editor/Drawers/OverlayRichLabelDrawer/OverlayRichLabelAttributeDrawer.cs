using SaintsField.Editor.Core;
using UnityEditor;

namespace SaintsField.Editor.Drawers.OverlayRichLabelDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.WrapperPriority)]
#endif
    [CustomPropertyDrawer(typeof(OverlayTextAttribute), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class OverlayRichLabelAttributeDrawer: SaintsPropertyDrawer
    {
    }
}
