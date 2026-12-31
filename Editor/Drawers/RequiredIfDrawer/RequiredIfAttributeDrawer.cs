using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
#if SAINTSFIELD_I2_LOC
using I2.Loc;
#endif
using SaintsField.Editor.AutoValidator;
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using UnityEditor;
#if SAINTSFIELD_ADDRESSABLE && !SAINTSFIELD_ADDRESSABLE_DISABLE
using UnityEditor.AddressableAssets.Settings;
#endif
using UnityEngine;
#if SAINTSFIELD_ADDRESSABLE && !SAINTSFIELD_ADDRESSABLE_DISABLE
using UnityEngine.AddressableAssets;
#endif

namespace SaintsField.Editor.Drawers.RequiredIfDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.WrapperPriority)]
#endif
    [CustomPropertyDrawer(typeof(RequiredIfAttribute), true)]
    public partial class RequiredIfAttributeDrawer: SaintsPropertyDrawer
    {
        private static (string error, bool result) Truly(IEnumerable<RequiredIfAttribute> requiredIfAttributes, SerializedProperty property, MemberInfo field, object target)
        {
            (string error, bool required) = GetIfRequired(requiredIfAttributes, property, field, target);
            // (IReadOnlyList<string> conditionErrors, IReadOnlyList<bool> boolResults) = Util.ConditionChecker(requiredIfAttribute.ConditionInfos, property, field, target);
            if (error != "")
            {
                return (error, false);
            }

            if (!required)
            {
                return ("", true);
            }

            (string curError, int _, object curValue) = Util.GetValue(property, field, target);
            return curError != ""
                ? (curError, false)
                : ("", string.IsNullOrEmpty(ValidateValue(curValue)));
        }

        private static (string error, bool required) GetIfRequired(IEnumerable<RequiredIfAttribute> requiredIfAttributes, SerializedProperty property, MemberInfo info, object parent)
        {
            List<bool> orResults = new List<bool>();
            string error = "";
            foreach (RequiredIfAttribute requiredIfAttribute in requiredIfAttributes)
            {
                (IReadOnlyList<string> errors, IReadOnlyList<bool> boolResults) = Util.ConditionChecker(requiredIfAttribute.ConditionInfos, property, info, parent);

                if (errors.Count > 0)
                {
                    error = string.Join("\n", errors);
                    break;
                }

                // and
                orResults.Add(boolResults.All(each => each));
            }

            if (error != "")
            {
                return (error, false);
            }

            Debug.Assert(orResults.Count > 0);
            // or
            return ("", orResults.Any(each => each));
        }

        private static string ValidateValue(object curValue)
        {
            if (!ReflectUtils.Truly(curValue))
            {
                return $"Target `{curValue}` is not a truly value";
            }

#if SAINTSFIELD_ADDRESSABLE && !SAINTSFIELD_ADDRESSABLE_DISABLE
            // ReSharper disable once ConvertIfStatementToSwitchStatement
            if (curValue is AssetReference ar)
            {
                return ValidateAddressable(ar);
            }
#endif
#if SAINTSFIELD_I2_LOC
            if(curValue is LocalizedString localString)
            {
                return ValidateLocalizedString(localString);
            }
#endif

            return "";

        }

#if SAINTSFIELD_ADDRESSABLE && !SAINTSFIELD_ADDRESSABLE_DISABLE
        private static string ValidateAddressable(AssetReference ar)
        {
            // ReSharper disable once InvertIf
            if (ar.editorAsset)
            {
                AddressableAssetSettings settings =
                    UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;

                if (settings == null)
                {
                    return "Addressable Settings is null";
                }

                AddressableAssetEntry obj = settings.FindAssetEntry(ar.AssetGUID, true);
                // ReSharper disable once ConvertIfStatementToReturnStatement
                if (obj == null)
                {
                    return $"Resource {ar.editorAsset} ({ar.AssetGUID}) is not in addressable, it may be removed from Addressable group";
                }

                return "";

            }

            return "AssetReference is null";
        }
#endif
#if SAINTSFIELD_I2_LOC
        private static string ValidateLocalizedString(LocalizedString localizedString) =>
            string.IsNullOrEmpty(localizedString.mTerm)
                ? "LocalizedString is null"
                : "";
#endif

        private struct MetaInfo
        {
            public bool TypeError;
            // public bool IsTruly;
        }


        private static string ValidateType(SerializedProperty property, Type fieldType)
        {
            // if (property.propertyType == SerializedPropertyType.Integer)
            // {
            //     return $"`{property.displayName}` can not be a valued type: int";
            // }
            // if (property.propertyType == SerializedPropertyType.Float)
            // {
            //     return $"`{property.displayName}` can not be a valued type: float";
            // }

            // ReSharper disable once ConvertIfStatementToReturnStatement
            // Type curType = SerializedUtils.GetType(property);
            // an array, list, struct or class && not struct
            if (property.propertyType == SerializedPropertyType.Generic && fieldType.IsValueType)
            {
#if SAINTSFIELD_I2_LOC
                if(fieldType == typeof(LocalizedString))
                {
                    return "";
                }
#endif
                return $"`{property.displayName}` can not be a valued type: {fieldType}";
            }

            return "";
        }

        [AutoValidator(typeof(RequiredIfAttribute))]
        public static ValidationCheck AutoRunFix(PropertyAttribute propertyAttribute,
            IReadOnlyList<PropertyAttribute> allAttributes,
            SerializedProperty property, MemberInfo memberInfo, object parent)
        {
            // The validator visits every attribute. Evaluate the combined conditions once per field.
            RequiredIfAttribute[] conditions = allAttributes.OfType<RequiredIfAttribute>().ToArray();
            if (!ReferenceEquals(propertyAttribute, conditions.FirstOrDefault()))
            {
                return null;
            }

            RequiredAttribute config = allAttributes.OfType<RequiredAttribute>().FirstOrDefault();
            if (config?.MessageType == EMessageType.Info || config?.MessageType == EMessageType.None)
            {
                return null;
            }

            (string error, bool required) = GetIfRequired(conditions, property, memberInfo, parent);
            if (error != "")
            {
                return new ValidationCheck { executeErrorMessage = error };
            }

            if (!required)
            {
                return null;
            }

            (string curError, int _, object curValue) = Util.GetValue(property, memberInfo, parent);
            if (curError != "")
            {
                return new ValidationCheck
                {
                    executeErrorMessage = curError,
                };
            }

            string validateInfo = ValidateValue(curValue);
            if (string.IsNullOrEmpty(validateInfo))
            {
                return null;
            }

            return new ValidationCheck
            {
                validateMessage = $"{property.displayName}({property.propertyPath}): {validateInfo}",
            };
        }
    }
}
