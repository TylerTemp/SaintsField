using SaintsField.Playa;
using UnityEngine;

namespace SaintsField.Samples.Scripts.IssueAndTesting.Issue
{
    public class Issue459ReadOnlyMatrix : SaintsMonoBehaviour
    {
        public Matrix4x4 serPerspectiveMatrix;
        [ShowInInspector] private Matrix4x4 PerspectiveMatrix
        {
            get => serPerspectiveMatrix;
            set => serPerspectiveMatrix = value;
        }

        [LayoutStart("Matrix4x4", ELayout.Horizontal)]
        public Matrix4x4 m1;
        [ShowInInspector] private Matrix4x4 _m2;
        [LayoutEnd]

        public BoundsInt bi;
        [ShowInInspector] private BoundsInt _bi;

        [LayoutStart("HRB", ELayout.Horizontal)]
        public BoundsInt bi1;
        [ShowInInspector] private BoundsInt _bi2;
        [LayoutEnd]

        [LayoutStart("HRO", ELayout.Horizontal)]
        public RectOffset rO1;
        [ShowInInspector] private RectOffset _rO2;

    }
}
