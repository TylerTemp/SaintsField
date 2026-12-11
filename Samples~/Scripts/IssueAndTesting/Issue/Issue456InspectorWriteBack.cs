using System;
using SaintsField.Playa;
using UnityEngine;

namespace SaintsField.Samples.Scripts.IssueAndTesting.Issue
{
    public class Issue456InspectorWriteBack : SaintsMonoBehaviour
    {
        [Serializable]
        public struct MyStruct
        {
            [ReadOnly] public Vector2 Direction;

            [ShowInInspector] public float Rotation
            {
                readonly get => Vector2.SignedAngle(Vector2.right, Direction);
                set => Direction = new(Mathf.Cos(value * Mathf.Deg2Rad), Mathf.Sin(value * Mathf.Deg2Rad));
            }
        }

        public MyStruct myStruct;
    }
}
