using SaintsField.Editor.Core;
using UnityEditor;

namespace SaintsField.Editor.Drawers.ParticlePlayDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.WrapperPriority)]
#endif
    [CustomPropertyDrawer(typeof(ParticlePlayAttribute), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class ParticlePlayAttributeDrawer: SaintsPropertyDrawer
    {
        private enum PlayState
        {
            None,  // not playing at all
            Playing,
            Paused,
        }

    }
}
