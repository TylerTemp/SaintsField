using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.AutoValidator;
using SaintsField.Editor.Linq;
using SaintsField.Editor.Utils;
using SaintsField.Utils;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.Drawers.XPathDrawers.GetByXPathDrawer
{
    // ReSharper disable once UnusedType.Global
    public static class GetByXPathAttributeDrawerAutoValidator
    {
        [AutoValidator(typeof(GetByXPathAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetComponentAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetComponentByPathAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetComponentInChildrenAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetInChildrenAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetComponentInParentAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetComponentInParentsAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetInSiblingsAttribute), ValidateArray = true)]
        [AutoValidator(typeof(FindComponentAttribute), ValidateArray = true)]
        [AutoValidator(typeof(FindObjectsByTypeAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetComponentInSceneAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetInSceneAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetMainCameraAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetPrefabWithComponentAttribute), ValidateArray = true)]
        [AutoValidator(typeof(GetScriptableObjectAttribute), ValidateArray = true)]
        // ReSharper disable once UnusedMember.Global
        public static ValidationCheck AutoRunFix(PropertyAttribute propertyAttribute,
            IReadOnlyList<PropertyAttribute> allAttributes,
            SerializedProperty property, MemberInfo memberInfo, object parent)
        {
            return ValidateXPath(propertyAttribute, allAttributes, property, memberInfo, parent,
                GetByXPathUtils.CalcXPathValues, GetByXPathUtils.ReadXPathValue, GetByXPathUtils.HelperDoSignPropertyCache);
        }

        public delegate GetByXPathUtils.GetXPathValuesResult XPathResolver(IReadOnlyList<GetByXPathAttributeDrawer.XPathResourceInfo> resources,
            Type expectedType, Type expectedInterface, SerializedProperty property, MemberInfo info, object parent);

        internal static ValidationCheck ValidateXPath(PropertyAttribute propertyAttribute,
            IReadOnlyList<PropertyAttribute> allAttributes, SerializedProperty property, MemberInfo memberInfo,
            object parent, XPathResolver resolve,
            Func<SerializedProperty, MemberInfo, object, (string error, object value)> readValue,
            Action<GetByXPathUtils.PropertyCache> sign)
        {
            // ReSharper disable once UseNegatedPatternInIsExpression
            if(!(propertyAttribute is GetByXPathAttribute getByXPathAttribute))
            {
                return null;
            }

            GetByXPathAttribute[] getByXPathAttributes = allAttributes.OfType<GetByXPathAttribute>().ToArray();

            if (!ReferenceEquals(getByXPathAttribute, getByXPathAttributes[0]))
            {
                return null;
            }

            if(GetByXPathUtils.NothingSigner(getByXPathAttribute))
            {
                return null;
            }

            (string typeError, Type expectType, Type expectInterface) = GetByXPathUtils.GetExpectedTypeOfProp(property, memberInfo);
            if (typeError != "")
            {
                return new ValidationCheck
                {
                    executeErrorMessage = typeError,
                };
            }

            GetByXPathUtils.GetXPathValuesResult iterResults = resolve(
                getByXPathAttributes
                    .Select(xPathAttribute => new GetByXPathAttributeDrawer.XPathResourceInfo
                    {
                        OptimizationPayload = xPathAttribute.OptimizationPayload,
                        OrXPathInfoList = xPathAttribute.XPathInfoAndList.SelectMany(each => each).ToArray(),
                    })
                    .ToArray(),
                expectType,
                expectInterface,
                property,
                memberInfo,
                parent);
            if(iterResults.XPathError != "")
            {
                return new ValidationCheck
                {
                    executeErrorMessage = iterResults.XPathError,
                };
            }

            object[] expandedResults = iterResults.Results.ToArray();
            int resultsLength = expandedResults.Length;

            bool isArray = property.isArray;
            if (isArray && property.arraySize != resultsLength)
            {
                return new ValidationCheck
                {
                    validateMessage =
                        $"{property.displayName}({property.propertyPath}): Array size expected {expandedResults.Length}, got {property.arraySize}\nYou need to re-run the check after this is fixed",
                    Callback = () =>
                    {
                        property.arraySize = resultsLength;
                        property.serializedObject.ApplyModifiedProperties();
                    },
                };
            }

            object[] useResult = isArray ? expandedResults : new[] { expandedResults.FirstOrDefault() };

            bool forceReOrder = getByXPathAttributes[0].ForceReOrder;

            List<object> processingTargets = new List<object>();
            List<GetByXPathUtils.ProcessPropertyInfo> processingProperties = new List<GetByXPathUtils.ProcessPropertyInfo>();

            // not directly array target
            foreach ((object targetResult, int index) in useResult.WithIndex())
            {
                SerializedProperty processingProperty = isArray ? property.GetArrayElementAtIndex(index) : property;

                (SerializedUtils.FieldOrProp fieldOrProp, object fieldParent) =
                    SerializedUtils.GetFieldInfoAndDirectParent(processingProperty);

                GetByXPathUtils.PropertyCache propertyCache = new GetByXPathUtils.PropertyCache
                {
                    Error = "",
                    // ReSharper disable once RedundantCast
                    MemberInfo = fieldOrProp.IsField ? (MemberInfo)fieldOrProp.FieldInfo : fieldOrProp.PropertyInfo,
                    Parent = fieldParent,
                    SerializedProperty = processingProperty,
                };

                (string originalValueError, object originalValue) = readValue(processingProperty,
                    propertyCache.MemberInfo, propertyCache.Parent);
                if (originalValueError != "")
                {
                    return new ValidationCheck
                    {
                        executeErrorMessage = originalValueError,
                    };
                }

                processingTargets.Add(targetResult);
                processingProperties.Add(new GetByXPathUtils.ProcessPropertyInfo
                (
                    originalValue,
                    propertyCache
                ));
            }

            if(!forceReOrder)
            {
                foreach ((object processingTarget, int processingTargetIndex) in processingTargets.WithIndex().Reverse()
                             .ToArray())
                {
                    int processingPropertyMatchedIndex =
                        processingProperties.FindIndex(each => each.Value == processingTarget);
                    if (processingPropertyMatchedIndex >= 0)
                    {
                        processingTargets.RemoveAt(processingTargetIndex);
                        processingProperties.RemoveAt(processingPropertyMatchedIndex);
                    }
                }
            }
            foreach ((object targetResult, GetByXPathUtils.ProcessPropertyInfo propertyInfo) in processingTargets.Zip(processingProperties, (targetResult, propertyInfo) => (targetResult, propertyInfo)))
            {
                propertyInfo.PropertyCache.OriginalValue = propertyInfo.Value;
                bool fieldIsNull = RuntimeUtil.IsNull(propertyInfo.Value);
                propertyInfo.PropertyCache.TargetValue = targetResult;
                bool targetIsNull = RuntimeUtil.IsNull(targetResult);
                propertyInfo.PropertyCache.TargetIsNull = targetIsNull;

                propertyInfo.PropertyCache.MisMatch = GetByXPathUtils.Mismatch(propertyInfo.Value, targetResult);


                if(propertyInfo.PropertyCache.MisMatch)
                {
                    bool resign = getByXPathAttribute.AutoResignToValue && !targetIsNull;
                    if (!resign)
                    {
                        resign = getByXPathAttribute.AutoResignToNull && targetIsNull;
                    }
                    if (!resign)
                    {
                        resign = getByXPathAttribute.InitSign && fieldIsNull;
                    }

                    if (resign)
                    {
                        return new ValidationCheck
                        {
                            validateMessage = $"{property.displayName}({property.propertyPath}): Value mismatch {propertyInfo.Value} -> {targetResult}",
                            Callback = () =>
                            {
                                // We no longer notice for auto validator
                                if (GetByXPathUtils.DoSignPropertyCacheAction(propertyInfo.PropertyCache, sign) != string.Empty)
                                {
                                    propertyInfo.PropertyCache.SerializedProperty.serializedObject.ApplyModifiedProperties();
                                }
                            },
                        };
                    }
                }
            }

            return null;
        }
    }
}
