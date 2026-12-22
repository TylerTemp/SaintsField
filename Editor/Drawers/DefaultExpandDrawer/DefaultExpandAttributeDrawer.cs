using SaintsField.Editor.Core;
using UnityEditor;

namespace SaintsField.Editor.Drawers.DefaultExpandDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.WrapperPriority)]
#endif
    [CustomPropertyDrawer(typeof(FieldDefaultExpandAttribute), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class DefaultExpandAttributeDrawer: SaintsPropertyDrawer
    {

    }
}
