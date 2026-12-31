using System;
using System.Diagnostics;

namespace SaintsField
{
    [Conditional("UNITY_EDITOR")]
    public class GetInParentsAttribute: GetComponentInParentsAttribute
    {
        public GetInParentsAttribute(Type compType = null, bool excludeSelf = false, string groupBy = "")
        : base(includeInactive: true, compType, excludeSelf, groupBy)
        {
        }

        public GetInParentsAttribute(EXP config, Type compType = null, bool excludeSelf = false, string groupBy = "")
        : base(config, includeInactive: true, compType, excludeSelf, groupBy)
        {
        }
    }
}
