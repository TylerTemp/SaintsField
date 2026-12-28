using System.Collections.Generic;
using UnityEngine;

namespace SaintsField.AutoGetterClickingTargetFix
{
    public class AutoGetterChild : SaintsMonoBehaviour
    {
        [GetComponent] public GameObject self;
        [GetComponentInParents] public List<GameObject> selfLis;
    }
}
