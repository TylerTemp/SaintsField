using SaintsField.Playa;
using UnityEngine;

namespace SaintsField
{
    public class LayoutNameAndPop : SaintsMonoBehaviour
    {
        [LayoutStart(ELayout.Tab)]
        [LayoutStart("./1")]
        public string t11;

        [LayoutPop]
        [LayoutStart("./2")]
        public string t21;
    }
}
