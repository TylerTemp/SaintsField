using SaintsField.Editor.Core;
using SaintsField.Editor.Drawers.UnitDrawer;
using UnityEditor;

namespace SaintsField.Editor.Drawers.AdaptDrawer
{
#pragma warning disable CS0618 // Type or member is obsolete
    [CustomPropertyDrawer(typeof(AdaptAttribute))]
#pragma warning restore CS0618 // Type or member is obsolete
    public partial class AdaptAttributeDrawer: UnitAttributeDrawer
    {
    }
}
