using System;
using System.Diagnostics;

// ReSharper disable once CheckNamespace
namespace SaintsField.Playa
{
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event, AllowMultiple = true)]
    public class LayoutEndAttribute: Attribute, IPlayaSaintsEditorOnlyAttribute, ISaintsLayout
    {
        public string LayoutBy { get; }
        public ELayout Layout => 0;

        public bool KeepGrouping => false;

        float ISaintsLayout.MarginTop => -1f;
        float ISaintsLayout.MarginBottom => -1f;
        float ISaintsLayout.PaddingLeft => 0f;
        float ISaintsLayout.PaddingRight => 0f;

        // ReSharper disable once ConvertToPrimaryConstructor
        public LayoutEndAttribute(string layoutBy = null)
        {
            LayoutBy = layoutBy?.Trim('/');
        }
    }
}
