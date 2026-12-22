using System;
using System.Collections.Generic;
using System.Reflection;
using SaintsField.Editor.AutoValidator;
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.Drawers.ValidateInputDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.WrapperPriority)]
#endif
    [CustomPropertyDrawer(typeof(ValidateInputAttribute), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class ValidateInputAttributeDrawer : SaintsPropertyDrawer
    {
        private static string CallValidateMethod(string callback, string label, SerializedProperty property, MemberInfo fieldInfo, object parent)
        {
            (string error, MemberInfo _, object validateResult) = Util.GetOf<object>(callback, null, property, fieldInfo, parent, null);
            // Debug.Log($"parent {parent}, call {callback} get {validateResult}, error={error}");
            if(error != "")
            {
                return error;
            }

            // ReSharper disable once ConvertSwitchStatementToSwitchExpression
            switch (validateResult)
            {
                case bool boolValue:
                    return boolValue? "" : $"`{label}` is invalid";
                case string stringContent:
                    return stringContent;
                case null:
                    return "";
                default:
                    throw new ArgumentOutOfRangeException(nameof(validateResult), validateResult, null);
            }
        }

        [AutoValidator(typeof(ValidateInputAttribute))]
        public static ValidationCheck AutoRunFix(PropertyAttribute propertyAttribute, IReadOnlyList<PropertyAttribute> allAttributes,
            SerializedProperty property, MemberInfo memberInfo, object parent)
        {
            if (property.isArray)
            {
                return null;
            }

            string callback = ((ValidateInputAttribute) propertyAttribute).Callback;
            string validateResult = CallValidateMethod(callback, property.displayName, property, memberInfo, parent);
            return string.IsNullOrEmpty(validateResult) ? null : new ValidationCheck
            {
                validateMessage = validateResult,
            };
        }
    }
}
