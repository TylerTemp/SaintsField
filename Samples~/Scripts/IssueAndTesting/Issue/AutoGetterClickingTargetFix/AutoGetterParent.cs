using System.Collections.Generic;
using SaintsField.Playa;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SaintsField.AutoGetterClickingTargetFix
{
    public class AutoGetterParent : SaintsMonoBehaviour
    {
        [GetInChildren, Expandable] public AutoGetterChild child;

        [OnInspectorInit]
        [Button]
        private void Clean()
        {
            if (child != null)
            {
#if UNITY_EDITOR
                Undo.RecordObject(child, name);
#endif
                child.self = null;
                child.selfLis = new List<GameObject>();
            }
        }
    }
}
