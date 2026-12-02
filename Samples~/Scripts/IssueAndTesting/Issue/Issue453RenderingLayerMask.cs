using System;
using SaintsField.Playa;
using UnityEngine;

namespace SaintsField.Samples.Scripts.IssueAndTesting.Issue
{
#if !UNITY_6000_0_OR_NEWER
    [CompInfoBox("Required Unity > 6000 to test", EMessageType.Warning)]
#endif
    public class Issue453RenderingLayerMask : SaintsMonoBehaviour
    {
#if UNITY_6000_0_OR_NEWER
        [SerializeField] private RenderingLayerMask _renderingLayerMask;

        [SerializeField] private RenderingLayerMask[] _renderingLayerMasks;

        [ShowInInspector]
        private RenderingLayerMask ShowRenderingLayerMask
        {
            get => _renderingLayerMask;
            set => _renderingLayerMask = value;
        }

        [ShowInInspector]
        private RenderingLayerMask ReadOnlyRenderingLayerMask => _renderingLayerMask;
#endif
    }
}
