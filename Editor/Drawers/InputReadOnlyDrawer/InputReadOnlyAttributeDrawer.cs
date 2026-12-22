using SaintsField.Editor.Core;
using UnityEditor;

namespace SaintsField.Editor.Drawers.InputReadOnlyDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.WrapperPriority)]
#endif
    [CustomPropertyDrawer(typeof(InputEnableIfAttribute), true)]
    [CustomPropertyDrawer(typeof(InputReadOnlyAttribute), true)]
    [CustomPropertyDrawer(typeof(InputDisableIfAttribute), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class InputReadOnlyAttributeDrawer: SaintsPropertyDrawer
    {
    }
}
