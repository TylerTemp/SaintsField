using System;
using System.Diagnostics;

// ReSharper disable once CheckNamespace
namespace SaintsField.Playa
{
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event, AllowMultiple = true)]
    public class LayoutPopAttribute : LayoutEndAttribute
    {
        // ReSharper disable once ConvertToPrimaryConstructor
        public LayoutPopAttribute() : base(".")
        {
        }
    }
}
