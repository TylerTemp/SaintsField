using System;
using SaintsField.Playa;
using UnityEngine;

namespace SaintsField.Samples.Scripts.IssueAndTesting.Issue
{
    public class Issue457Enum : SaintsMonoBehaviour
    {
        public enum TransformWriteMode
        {
            Current,
            Interpolate,
            Extrapolate,
            Off,
        }

        [Serializable]
        public struct BodyDefinition
        {
            public TransformWriteMode transformWriteMode;
            public Vector2 position;
            public Quaternion rotation;
        }

        // Select another mode. OnValidate resets the value to Off; the inspector
        // should display Off immediately, without reselecting the GameObject.
        [SerializeField] private BodyDefinition _definition;

        private void OnValidate()
        {
            BodyDefinition definition = _definition;
            definition.transformWriteMode = TransformWriteMode.Off;
            definition.position = Vector2.zero;
            definition.rotation = Quaternion.identity;
            _definition = definition;
        }

        // [Button]
        // private void SetValue(TransformWriteMode mode)
        // {
        //     BodyDefinition definition = _definition;
        //     definition.transformWriteMode = mode;
        //     definition.position = Vector2.zero;
        //     definition.rotation = Quaternion.identity;
        //     _definition = definition;
        // }
    }
}
