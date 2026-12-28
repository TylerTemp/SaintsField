using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Core;
using SaintsField.Editor.Linq;
using SaintsField.Editor.Utils;
using SaintsField.Utils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.Drawers.XPathDrawers.GetByXPathDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.WrapperPriority)]
#endif
    [CustomPropertyDrawer(typeof(GetByXPathAttribute), true)]
    [CustomPropertyDrawer(typeof(GetComponentAttribute), true)]
    [CustomPropertyDrawer(typeof(GetComponentInChildrenAttribute), true)]
    [CustomPropertyDrawer(typeof(GetComponentInParentAttribute), true)]
    [CustomPropertyDrawer(typeof(GetComponentInParentsAttribute), true)]
    [CustomPropertyDrawer(typeof(FindObjectsByTypeAttribute), true)]
    [CustomPropertyDrawer(typeof(GetComponentByPathAttribute), true)]
    [CustomPropertyDrawer(typeof(GetPrefabWithComponentAttribute), true)]
    [CustomPropertyDrawer(typeof(GetScriptableObjectAttribute), true)]
    [CustomPropertyDrawer(typeof(FindComponentAttribute), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class GetByXPathAttributeDrawer: SaintsPropertyDrawer
    {
        public class GetByXPathGenericCache
        {
            public double UpdateResourceAfterTime;
            public string Error;

            public object Parent;
            public Type ExpectedType;
            public Type ExpectedInterface;

            public IReadOnlyList<GetByXPathAttribute> GetByXPathAttributes;
            public IReadOnlyList<object> CachedResults;

            public SerializedProperty ArrayProperty;

            public readonly Dictionary<int, GetByXPathUtils.PropertyCache> IndexToPropertyCache = new Dictionary<int, GetByXPathUtils.PropertyCache>();
        }

        private static void UpdateSharedCacheBase(GetByXPathGenericCache target, SerializedProperty property, FieldInfo info)
        {
            target.Error = "";
            if (target.Parent == null || target.GetByXPathAttributes == null)
            {
                (GetByXPathAttribute[] _, object parent) = SerializedUtils.GetAttributesAndDirectParent<GetByXPathAttribute>(property);
                if(parent == null)
                {
                    target.Error = "Can not get parent for property";
                    return;
                }

                target.Parent = parent;
            }

            bool isArray = SerializedUtils.PropertyPathIndex(property.propertyPath) != -1;

            if (isArray)
            {
                bool reSign = target.ArrayProperty == null;
                if (!reSign)
                {
                    try
                    {
                        int _ = target.ArrayProperty.arraySize;
                    }
                    catch (NullReferenceException)
                    {
                        reSign = true;
                    }
                    catch (ObjectDisposedException)
                    {
                        reSign = true;
                    }
                }
                if(reSign)
                {
                    (SerializedProperty arrProperty, int _, string arrError) =
                        Util.GetArrayProperty(property, info, target.Parent);
                    if (arrError != "")
                    {
                        target.Error = arrError;
                        target.ArrayProperty = null;
                        return;
                    }

                    target.ArrayProperty = arrProperty;
                }
            }

            if (target.ExpectedType == null)
            {
                (string typeError, Type expectType, Type expectInterface) = GetByXPathUtils.GetExpectedTypeOfProp(property, info);
                // Debug.Log($"Update Shared Cache expectType={expectType}/{property.propertyPath}/{property.isArray}");
                if (typeError != "")
                {
                    // Debug.Log(typeError);
                    target.Error = typeError;
                    return;
                }

                target.ExpectedType = expectType;
                target.ExpectedInterface = expectInterface;
            }
        }

        private void UpdateSharedCacheSource(GetByXPathGenericCache target, SerializedProperty property, FieldInfo info)
        {
            // Debug.Log(property.propertyPath);
            // target.ImGuiResourcesLastTime = EditorApplication.timeSinceStartup;
            GetByXPathUtils.GetXPathValuesResult iterResults = GetXPathValues(
                target.GetByXPathAttributes
                    .Select(xPathAttribute => new XPathResourceInfo
                    {
                        OptimizationPayload = xPathAttribute.OptimizationPayload,
                        OrXPathInfoList = xPathAttribute.XPathInfoAndList.SelectMany(each => each).ToArray(),
                    })
                    .ToArray(),
                target.ExpectedType,
                target.ExpectedInterface,
                property,
                info,
                target.Parent);

            bool isArray = target.ArrayProperty != null;

            target.CachedResults
                = isArray
                    ? iterResults.Results.ToArray()
                    : new[] { iterResults.Results.FirstOrDefault() };
        }

        private IEnumerable<string> UpdateSharedCacheSetValue(GetByXPathGenericCache target, bool isFirstTime, SerializedProperty property)
        {
            if (target.Error != "")
            {
                yield break;
            }

            IReadOnlyList<object> expandedResults = target.CachedResults;
            bool isArray = SerializedUtils.PropertyPathIndex(property.propertyPath) != -1;


            GetByXPathAttribute getByXPathAttribute = target.GetByXPathAttributes[0];

            bool nothingSigner = GetByXPathUtils.NothingSigner(getByXPathAttribute);

            bool forceReOrder = getByXPathAttribute.ForceReOrder;


            if(!nothingSigner && isArray && target.ArrayProperty.arraySize != expandedResults.Count)
            {
                bool arrayShiftNeedApply = false;
                if(!forceReOrder)
                {
                    if (expandedResults.Count <
                        target.ArrayProperty
                            .arraySize) // reducing the size, let's check if we need to shift the array first (to erase null values)
                    {
                        int accValueIndex = 0;
                        for (int arrayIndex = 0; arrayIndex < target.ArrayProperty.arraySize; arrayIndex++)
                        {
                            SerializedProperty element = target.ArrayProperty.GetArrayElementAtIndex(arrayIndex);
                            if (element.propertyType != SerializedPropertyType.ObjectReference)
                            {
                                break;
                            }

                            Object elementValue = element.objectReferenceValue;
                            if (RuntimeUtil.IsNull(elementValue))
                            {

                            }
                            else
                            {
                                if (arrayIndex != accValueIndex)
                                {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                                    Debug.Log($"#GetByXPath# shift array element {arrayIndex} to {accValueIndex}");
#endif

                                    target.ArrayProperty.MoveArrayElement(arrayIndex, accValueIndex);
                                    arrayShiftNeedApply = true;
                                }

                                accValueIndex += 1;
                            }
                        }
                    }
                }

                // TODO: add size for it because null ones still takes the places
                if (expandedResults.Count < target.ArrayProperty.arraySize && !getByXPathAttribute.AutoResignToNull)
                {

                }
                else
                {
                    int originalLength = target.ArrayProperty.arraySize;
                    target.ArrayProperty.arraySize = expandedResults.Count;
                    yield return
                        $"{target.ArrayProperty.displayName} length {originalLength} -> {target.ArrayProperty.arraySize}";
                    // Toast.Success(
                    //     $"Array {target.ArrayProperty.displayName} length {originalLength} -> {target.ArrayProperty.arraySize}");
                    // EnqueueSceneViewNotification(
                    //     $"Adjust array {target.ArrayProperty.displayName} to length {target.ArrayProperty.arraySize}");
                    arrayShiftNeedApply = true;
                }
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                Debug.Log($"#GetByXPath# Raw: Adjust array {target.ArrayProperty.displayName} to length {target.ArrayProperty.arraySize}");
#endif
                if(arrayShiftNeedApply)
                {
                    target.ArrayProperty.serializedObject.ApplyModifiedProperties();
                }
            }


            // Debug.Log($"expandedResults count = {expandedResults.Count}");

            // property.serializedObject.Update();
            List<object> processingTargets = new List<object>();
            List<GetByXPathUtils.ProcessPropertyInfo> processingProperties = new List<GetByXPathUtils.ProcessPropertyInfo>();

            foreach ((object targetResult, int index) in expandedResults.WithIndex())
            {
                SerializedProperty processingProperty;
                if (isArray)
                {
                    if(index >= target.ArrayProperty.arraySize)
                    {
                        break;  // let the array target to deal with this
                    }
                    processingProperty = target.ArrayProperty.GetArrayElementAtIndex(index);
                }
                else
                {
                    processingProperty = property;
                }
                int propertyCacheKey = isArray
                    ? index
                    : -1;

                (SerializedUtils.FieldOrProp fieldOrProp, object fieldParent) = SerializedUtils.GetFieldInfoAndDirectParent(processingProperty);
                // Debug.Log(propertyCacheKey);
                GetByXPathUtils.PropertyCache propertyCache = target.IndexToPropertyCache[propertyCacheKey] = new GetByXPathUtils.PropertyCache
                {
                    Error = "",
                    // ReSharper disable once RedundantCast
                    MemberInfo = fieldOrProp.IsField? (MemberInfo)fieldOrProp.FieldInfo: fieldOrProp.PropertyInfo,
                    Parent = fieldParent,
                    SerializedProperty = processingProperty,
                };

                if (nothingSigner)
                {
                    continue;
                }

                // Debug.Log($"#GetByXPath# IndexToPropertyCache[{propertyCacheKey}] = {propertyCache}");

                (string originalValueError, object originalValue) = GetCurValue(processingProperty, propertyCache.MemberInfo, propertyCache.Parent);
                if (originalValueError != "")
                {
                    propertyCache.Error = originalValueError;
                    yield break;
                }

                if (originalValue is IWrapProp wrapProp)
                {
                    originalValue = Util.GetWrapValue(wrapProp);
                }

                processingTargets.Add(targetResult);
                processingProperties.Add(new GetByXPathUtils.ProcessPropertyInfo
                (
                    originalValue,
                    propertyCache
                ));
            }

            if (nothingSigner)
            {
                yield break;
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

            // now check mismatched
            foreach ((object targetResult, GetByXPathUtils.ProcessPropertyInfo propertyInfo) in processingTargets.Zip(processingProperties, (targetResult, propertyInfo) => (targetResult, propertyInfo)))
            {
                propertyInfo.PropertyCache.OriginalValue = propertyInfo.Value;
                bool fieldIsNull = RuntimeUtil.IsNull(propertyInfo.Value);
                propertyInfo.PropertyCache.TargetValue = targetResult;
                bool targetIsNull = RuntimeUtil.IsNull(targetResult);
                propertyInfo.PropertyCache.TargetIsNull = targetIsNull;

                propertyInfo.PropertyCache.MisMatch = GetByXPathUtils.Mismatch(propertyInfo.Value, targetResult);

                // Debug.Log($"mismatch {propertyInfo.PropertyCache.MisMatch}: {propertyInfo.Value} => {targetResult}");

                // Debug.Log($"#GetByXPath# o={originalValue}({processingProperty.propertyPath}), t={targetResult}, mismatch={propertyCache.MisMatch}");

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                Debug.Log($"#GetByXPath# mismatch={propertyInfo.PropertyCache.MisMatch}, {propertyInfo.PropertyCache.OriginalValue} -> {targetResult}: {propertyInfo.PropertyCache.SerializedProperty.propertyPath}");
#endif

                if(propertyInfo.PropertyCache.MisMatch)
                {
                    bool resign = getByXPathAttribute.AutoResignToValue && !targetIsNull;
                    if (!resign)
                    {
                        resign = getByXPathAttribute.AutoResignToNull && targetIsNull;
                        // Debug.Log($"{resign}=getByXPathAttribute.AutoResignToNull={getByXPathAttribute.AutoResignToNull}/targetIsNull={targetIsNull}");
                    }
                    if (!resign)
                    {
                        resign = isFirstTime && getByXPathAttribute.InitSign && fieldIsNull && !targetIsNull;
                        // Debug.Log($"{resign}: isFirstTime={isFirstTime}&&getByXPathAttribute.InitSign={getByXPathAttribute.InitSign}&&fieldIsNull={fieldIsNull}&&!targetIsNull={!targetIsNull}");
                    }


                    // Debug.Log($"resign={resign}: {propertyInfo.PropertyCache.SerializedProperty.propertyPath}");
                    if (resign)
                    {
                        // Debug.Log($"start to sign {propertyInfo.PropertyCache.SerializedProperty.propertyPath}");
                        string assignedMessage = DoSignPropertyCache(propertyInfo.PropertyCache);
                        if (assignedMessage != string.Empty)
                        {
                            propertyInfo.PropertyCache.SerializedProperty.serializedObject.ApplyModifiedProperties();
                            yield return assignedMessage;
                        }

                    }
                }

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                Debug.Log("Done");
#endif
            }
        }

        protected virtual void ActualSignPropertyCache(GetByXPathUtils.PropertyCache propertyCache)
        {
            GetByXPathUtils.HelperDoSignPropertyCache(propertyCache);
        }

        // no longer process with element remove, because we'll always adjust array size to correct size.
        private string DoSignPropertyCache(GetByXPathUtils.PropertyCache propertyCache)
        {
            return GetByXPathUtils.DoSignPropertyCacheAction(propertyCache, ActualSignPropertyCache);
        }

        protected virtual (string error, object value) GetCurValue(SerializedProperty property, MemberInfo memberInfo, object parent)
        {
            return GetByXPathUtils.ReadXPathValue(property, memberInfo, parent);
        }

        private static string GetMismatchErrorMessage(object originalValue, object targetValue, bool targetValueIsNull)
        {
            return $"Expected {(targetValueIsNull? "null": targetValue)}, but got {(RuntimeUtil.IsNull(originalValue)? "null": originalValue)}";
        }
    }
}
