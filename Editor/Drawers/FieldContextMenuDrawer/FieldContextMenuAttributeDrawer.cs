using SaintsField.Editor.Core;
using UnityEditor;

namespace SaintsField.Editor.Drawers.FieldContextMenuDrawer
{
    [CustomPropertyDrawer(typeof(FieldCustomContextMenuAttribute))]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class FieldContextMenuAttributeDrawer: SaintsPropertyDrawer
    {

    }
}
