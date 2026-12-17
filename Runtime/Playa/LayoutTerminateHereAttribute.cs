using System;
using System.Diagnostics;

namespace SaintsField.Playa
{
    [Obsolete("Use `[LayoutEnd]` on the next property/field/method instead")]
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
    public class LayoutTerminateHereAttribute: Attribute
    {
        public string LayoutBy { get; }
        public ELayout Layout { get; }
        public bool KeepGrouping { get; }

        public float MarginTop { get; }
        public float MarginBottom { get; }
        public float PaddingLeft { get; }
        public float PaddingRight { get; }

        public LayoutTerminateHereAttribute(ELayout layout = 0, float marginTop = -1f, float marginBottom = -1f,
            float paddingLeft = 0, float paddingRight = 0)
        {
            LayoutBy = null;
            Layout = layout;
            KeepGrouping = false;

            MarginTop = marginTop;
            MarginBottom = marginBottom;
            PaddingLeft = paddingLeft;
            PaddingRight = paddingRight;
        }
    }
}
