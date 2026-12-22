#if UNITY_2021_3_OR_NEWER
using SaintsField.Editor.Utils;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.UIToolkitElements.LinearProgress
{
#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class LinearProgressDeterminate : VisualElement
    {
#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<LinearProgressDeterminate, UxmlTraits> { }

        public new class UxmlTraits : VisualElement.UxmlTraits
        {
            private readonly UxmlFloatAttributeDescription _progress = new UxmlFloatAttributeDescription
            {
                name = "progress",
                defaultValue = 0,
            };

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                ((LinearProgressDeterminate)ve).Progress = _progress.GetValueFromBag(bag, cc);
            }
        }
#endif

        private static VisualTreeAsset _template;
        public readonly VisualElement Bar;
        private float _progress;

        /// <summary>Completed fraction, clamped to the range 0 to 1.</summary>
#if UNITY_6000_0_OR_NEWER
        [UxmlAttribute("progress")]
#endif
        public float Progress
        {
            get => _progress;
            set
            {
                _progress = float.IsNaN(value) ? 0 : Mathf.Clamp01(value);
                Bar.style.width = Length.Percent(_progress * 100);
            }
        }

        public LinearProgressDeterminate()
        {
            pickingMode = PickingMode.Ignore;

            _template ??= Util.LoadResource<VisualTreeAsset>("UIToolkit/LinearProgress/Determinate.uxml");
            _template.CloneTree(this);
            Bar = this.Q<VisualElement>("bar");
        }

        /// <summary>Sets the bar color and the track to the same color at 25% opacity.</summary>
        public void SetColor(Color color)
        {
            Bar.style.backgroundColor = color;
            style.backgroundColor = new Color(color.r, color.g, color.b, color.a * 0.25f);
        }
    }
}
#endif
