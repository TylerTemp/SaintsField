#if UNITY_2021_3_OR_NEWER
using SaintsField.Editor.Utils;
using UnityEditor;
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
    public partial class LinearProgressIndeterminate : VisualElement
    {
#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<LinearProgressIndeterminate, UxmlTraits> { }
#endif

        private static VisualTreeAsset _template;
        public readonly VisualElement Bar1;
        public readonly VisualElement Bar2;
        private double _startedAt;

        public LinearProgressIndeterminate()
        {
            pickingMode = PickingMode.Ignore;

            _template ??= Util.LoadResource<VisualTreeAsset>("UIToolkit/LinearProgress/Indeterminate.uxml");
            _template.CloneTree(this);
            Bar1 = this.Q<VisualElement>("bar1");
            Bar2 = this.Q<VisualElement>("bar2");

            ResetAnimation();
            RegisterCallback<AttachToPanelEvent>(_ => ResetAnimation());
            // UI Toolkit automatically suspends this schedule while detached from a panel.
            schedule.Execute(Animate).Every(16);
        }

        /// <summary>Sets both bar colors and the track to the same color at 25% opacity.</summary>
        public void SetColor(Color color)
        {
            Bar1.style.backgroundColor = color;
            Bar2.style.backgroundColor = color;
            style.backgroundColor = new Color(color.r, color.g, color.b, color.a * 0.25f);
        }

        private void ResetAnimation()
        {
            _startedAt = EditorApplication.timeSinceStartup;
            Bar1.style.left = Length.Percent(-35);
            Bar1.style.right = Length.Percent(100);
            Bar2.style.left = Length.Percent(-200);
            Bar2.style.right = Length.Percent(100);
        }

        private void Animate()
        {
            if (!visible)
            {
                return;
            }
            for (VisualElement element = this; element != null; element = element.parent)
            {
                if (element.resolvedStyle.display == DisplayStyle.None)
                {
                    return;
                }
            }

            double elapsed = EditorApplication.timeSinceStartup - _startedAt;
            // MUI's 2.1 s cycle moves for its first 60%, then holds until the next cycle.
            float first = Ease(Mathf.Clamp01((float)(elapsed % 2.1 / 1.26)), 0.65f, 0.815f, 0.735f, 0.395f);
            Bar1.style.left = Length.Percent(Mathf.Lerp(-35, 100, first));
            Bar1.style.right = Length.Percent(Mathf.Lerp(100, -90, first));

            double delayed = elapsed - 1.15;
            float second = delayed < 0 ? 0 :
                Ease(Mathf.Clamp01((float)(delayed % 2.1 / 1.26)), 0.165f, 0.84f, 0.44f, 1);
            Bar2.style.left = Length.Percent(Mathf.Lerp(-200, 107, second));
            Bar2.style.right = Length.Percent(Mathf.Lerp(100, -8, second));
        }

        private static float Ease(float progress, float x1, float y1, float x2, float y2)
        {
            if (progress <= 0 || progress >= 1)
            {
                return progress;
            }

            // Solve the Bézier's x coordinate for time, then evaluate its y coordinate.
            float low = 0;
            float high = 1;
            for (int i = 0; i < 12; i++)
            {
                float midpoint = (low + high) * 0.5f;
                if (Bezier(midpoint, x1, x2) < progress)
                {
                    low = midpoint;
                }
                else
                {
                    high = midpoint;
                }
            }
            return Bezier((low + high) * 0.5f, y1, y2);
        }

        private static float Bezier(float t, float p1, float p2)
        {
            float inverse = 1 - t;
            return 3 * inverse * inverse * t * p1 + 3 * inverse * t * t * p2 + t * t * t;
        }
    }
}
#endif
