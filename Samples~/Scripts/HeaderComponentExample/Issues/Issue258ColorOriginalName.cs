using SaintsField.ComponentHeader;
using SaintsField.Playa;
using SaintsField.Samples.Scripts.SaintsEditor;

namespace SaintsField.Samples.Scripts.HeaderComponentExample.Issues
{
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
#endif
    public partial class Issue258ColorOriginalName : SaintsMonoBehaviour
    {
        [ShowInInspector][HeaderLabel("<color=red><field/>")]
        private static int _num = 10;

        [Button]
        private void Incr()
        {
            _num = (_num + 1) % 5;
        }
    }
}
