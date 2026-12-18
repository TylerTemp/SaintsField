using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.Drawers.VisibilityDrawers.VisibilityDrawer
{
    public abstract partial class VisibilityAttributeDrawer: SaintsPropertyDrawer
    {
        private static (string error, bool show) GetShow(SerializedProperty property, MemberInfo info)
        {
            (FieldShowIfAttribute[] attributes, object parent) = SerializedUtils.GetAttributesAndDirectParent<FieldShowIfAttribute>(property);

            List<bool> showOrResults = new List<bool>();
            string error = "";
            foreach (FieldShowIfAttribute showIfAttribute in attributes)
            {
                (string error, bool shown) showResult = showIfAttribute.IsShow
                    ? FieldShowIfAttributeDrawer.HelperShowIfIsShown(showIfAttribute.ConditionInfos, property, info, parent)
                    : FieldHideIfAttributeDrawer.HelperHideIfIsShown(showIfAttribute.ConditionInfos, property, info, parent);

                if (showResult.error != "")
                {
                    error = showResult.error;
                    break;
                }
                showOrResults.Add(showResult.shown);
            }

            if (error != "")
            {
                return (error, true);
            }

            Debug.Assert(showOrResults.Count > 0);
            return ("", showOrResults.Any(each => each));
        }
    }
}
