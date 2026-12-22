using SaintsField.Playa;
using UnityEngine;

namespace SaintsField.Samples.Scripts.IssueAndTesting.Issue.Issue11
{
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
#endif
    public partial class Issue11Property : MonoBehaviour
    {
        public bool boolValue;

        // DisableIf works on serialized property as expected
        [field: SerializeField, FieldDisableIf(nameof(boolValue))]
        public Color ColorAutoProperty { get; private set; }

        // non serialized property needs `Playa` to help
        [ShowInInspector, ShowIf(nameof(boolValue))]
        public static Color MyStaticProp => Color.green;  // native Property

        [ShowInInspector, ShowIf(nameof(boolValue))]
        public static Color staticField = Color.blue;  // non serialized Property

        [ShowInInspector, ShowIf(nameof(boolValue))]
        public static readonly string StaticReadOnlyField = "Building Nothing Out of Something";  // non serialized Field

        [ShowInInspector, ShowIf(nameof(boolValue))]
        public const float MyConst = 3.14f;  // non serialized Field
    }
}
