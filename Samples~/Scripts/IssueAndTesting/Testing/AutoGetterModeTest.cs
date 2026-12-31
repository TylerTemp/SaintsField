using UnityEngine;

namespace SaintsField
{
    public class AutoGetterModeTest : SaintsMonoBehaviour
    {
        [GetInChildren(EXP.NoAutoResign)] public Transform child;
        [GetInChildren(EXP.NoAutoResign)] public AutoGetterModeTest noSuch;
    }
}
