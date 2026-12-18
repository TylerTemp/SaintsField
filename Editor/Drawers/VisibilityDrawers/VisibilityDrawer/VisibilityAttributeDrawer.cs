using System.Collections.Generic;
using System.Reflection;
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using SaintsField.Interfaces;
using UnityEditor;

namespace SaintsField.Editor.Drawers.VisibilityDrawers.VisibilityDrawer
{
    public abstract partial class VisibilityAttributeDrawer: SaintsPropertyDrawer
    {
        private static (string error, bool show) GetShow(SerializedProperty property, MemberInfo info)
        {
            (FieldShowIfAttribute[] attributes, object parent) = SerializedUtils.GetAttributesAndDirectParent<FieldShowIfAttribute>(property);
            return GetShow(attributes, property, info, parent);
        }

        internal static (string error, bool show) GetShow(IEnumerable<IVisibilityAttribute> attributes,
            SerializedProperty property, MemberInfo info, object parent)
        {
            bool hasCondition = false;
            bool show = false;
            foreach (IVisibilityAttribute showIfAttribute in attributes)
            {
                hasCondition = true;
                (string error, bool shown) showResult = showIfAttribute.IsShow
                    ? FieldShowIfAttributeDrawer.HelperShowIfIsShown(showIfAttribute.ConditionInfos, property, info, parent)
                    : FieldHideIfAttributeDrawer.HelperHideIfIsShown(showIfAttribute.ConditionInfos, property, info, parent);

                if (showResult.error != "")
                {
                    return (showResult.error, true);
                }
                show |= showResult.shown;
            }
            return ("", !hasCondition || show);
        }
    }
}
