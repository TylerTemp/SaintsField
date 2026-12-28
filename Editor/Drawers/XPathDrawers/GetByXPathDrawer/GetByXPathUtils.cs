using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Linq;
using SaintsField.Editor.Utils;
using SaintsField.SaintsXPathParser;
using SaintsField.SaintsXPathParser.Optimization;
using SaintsField.SaintsXPathParser.XPathAttribute;
using SaintsField.SaintsXPathParser.XPathFilter;
using SaintsField.Utils;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.Drawers.XPathDrawers.GetByXPathDrawer
{
    public static class GetByXPathUtils
    {

        public class PropertyCache
        {
            public string Error;
            public bool MisMatch;
            public object OriginalValue;
            public object TargetValue;
            public bool TargetIsNull;

            public MemberInfo MemberInfo;
            public object Parent;
            public SerializedProperty SerializedProperty;
        }

        public readonly struct ProcessPropertyInfo
        {
            public readonly object Value;
            public readonly PropertyCache PropertyCache;

            public ProcessPropertyInfo(object value, PropertyCache propertyCache)
            {
                Value = value;
                PropertyCache = propertyCache;
            }
        }

        public static bool HelperPreDoSignPropertyCache(PropertyCache propertyCache)
        {
            try
            {
                string _ = propertyCache.SerializedProperty.propertyPath;
            }
#pragma warning disable CS0168
            catch (NullReferenceException e)
#pragma warning restore CS0168
            {
#if SAINTSFIELD_DEBUG
                Debug.LogException(e);
#endif
                return false;
            }
#pragma warning disable CS0168
            catch (ObjectDisposedException e)
#pragma warning restore CS0168
            {
#if SAINTSFIELD_DEBUG
                Debug.LogException(e);
#endif
                return false;
            }

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
            Debug.Log($"#GetByXPath# Sign {propertyCache.SerializedProperty.propertyPath} from {propertyCache.OriginalValue} to {propertyCache.TargetValue}");
#endif
            propertyCache.MisMatch = false;

            return true;
        }

        public static string GetToastMessage(PropertyCache propertyCache)
        {
            string propName = propertyCache.SerializedProperty.displayName;
            if (propertyCache.SerializedProperty.propertyPath.EndsWith("]"))
            {
                string[] propPathSegments = propertyCache.SerializedProperty.propertyPath.Split(SerializedUtils.DotSplitSeparator);

                int usePathLength = propPathSegments.Length;

                if (usePathLength > 2)
                {
                    string lastPart = propPathSegments[usePathLength - 1];
                    string secLastPart = propPathSegments[usePathLength - 2];
                    bool isArray = secLastPart == "Array" && lastPart.StartsWith("data[") && lastPart.EndsWith("]");
                    if (isArray)
                    {
                        string index = lastPart[4..];
                        propName = $"{ObjectNames.NicifyVariableName(SerializedUtils.TrimKBackingField(propPathSegments[usePathLength - 3]))}{index}";
                    }
                }
            }

            return $"Assign {propName} = {(propertyCache.TargetIsNull ? "null" : propertyCache.TargetValue)}";
        }

        public static void HelperDoSignPropertyCache(PropertyCache propertyCache)
        {
            ReflectUtils.SetValue(
                propertyCache.SerializedProperty.propertyPath,
                propertyCache.SerializedProperty.serializedObject.targetObject,
                propertyCache.MemberInfo,
                propertyCache.Parent,
                propertyCache.TargetValue);
            Util.SignPropertyValue(propertyCache.SerializedProperty, propertyCache.MemberInfo, propertyCache.Parent, propertyCache.TargetValue);
        }

        public static void HelperPostDoSignPropertyCache(PropertyCache propertyCache)
        {
            // check prefab instance
            GameObject inspectingGo = null;
            if (propertyCache.SerializedProperty.serializedObject.targetObject is GameObject go)
            {
                inspectingGo = go;
            }
            else if (propertyCache.SerializedProperty.serializedObject.targetObject is Component comp)
            {
                inspectingGo = comp.gameObject;
            }

            // ReSharper disable once UseNegatedPatternInIsExpression
            // ReSharper disable once InvertIf
            if (!(inspectingGo is null))
            {
                UnityEngine.Object prefabHandle = PrefabUtility.GetPrefabInstanceHandle(inspectingGo);
                // Debug.Log($"prefabHandle={prefabHandle}");
                if (prefabHandle)
                {
                    PrefabUtility.RecordPrefabInstancePropertyModifications(prefabHandle);
                }
            }
        }

        public class GetXPathValuesResult
        {
            public string XPathError;
            // ReSharper disable once NotAccessedField.Local
            public IEnumerable<object> Results;
        }

        internal static GetXPathValuesResult CalcXPathValues(IReadOnlyList<GetByXPathAttributeDrawer.XPathResourceInfo> andXPathInfoList, Type expectedType, Type expectedInterface, SerializedProperty property, MemberInfo info, object parent)
        {
            // Debug.Log($"andXPathInfoList Count={andXPathInfoList.Count}");
            bool anyResult = false;
            List<string> errors = new List<string>();
            // IEnumerable<object> finalResults = Array.Empty<object>();
            List<IEnumerable<object>> finalResultsCollected = new List<IEnumerable<object>>();

            foreach (GetByXPathAttributeDrawer.XPathResourceInfo orXPathInfoList in andXPathInfoList)
            {
// #if SAINTSFIELD_AUTO_GETTER_RESOURCE_OPTIMIZE
                if (orXPathInfoList.OptimizationPayload != null)
                {
                    (string error, bool hasElement, IEnumerable<object> optimizedResult) = GetByXPathAttributeDrawerTargetGetterOptimization.GetXPathByOptimized(orXPathInfoList.OptimizationPayload, property, info);
                    if (error == "")
                    {
                        if(hasElement)
                        {
                            anyResult = true;
                            finalResultsCollected.Add(optimizedResult
                                .Select(each => ValidateXPathResult(property.serializedObject.targetObject, each, expectedType, expectedInterface))
                                .Where(each => each.valid)
                                .Select(each => each.value));
                        }

                        continue;
                    }
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                    Debug.Log($"#GetByXPath# OptimizationPayload failed: {error}");
#endif
                }
// #endif

                // Debug.Log($"loop andXPathInfoList");
                foreach (GetByXPathAttribute.XPathInfo xPathInfo in orXPathInfoList.OrXPathInfoList)
                {
                    IEnumerable<XPathStep> xPathSteps;
                    if (xPathInfo.IsCallback)
                    {
                        (string error, MemberInfo _, string xPathString) = Util.GetOf(xPathInfo.Callback, "", property, info, parent, null);

                        if (error != "")
                        {
                            errors.Add(error);
                            continue;
                        }

                        xPathSteps = XPathParser.Parse(xPathString);
                    }
                    else
                    {
                        xPathSteps = xPathInfo.XPathSteps;
                    }

                    IEnumerable<object> results = ResolveXPathValues(xPathSteps, orXPathInfoList.OptimizationPayload,
                        expectedType, expectedInterface, property, info, parent);
                    // if (results.Length != 0)
                    // {
                    //     finalResults.AddRange(results);
                    //     break;
                    // }
                    (bool hasElement, IEnumerable<object> elements) = Util.HasAnyElement(results);
                    if (hasElement)
                    {
                        anyResult = true;
                        // finalResults = finalResults.Concat(elements);
                        finalResultsCollected.Add(elements);
                        // Debug.Log($"has value, break on {finalResultsCollected.Count}");
                        break;
                    }
                }
            }

            // return (string.Join("\n", errors), Array.Empty<object>());

            return anyResult
                ? new GetXPathValuesResult
                {
                    XPathError = "",
                    Results = finalResultsCollected.SelectMany(each => each),
                }
                : new GetXPathValuesResult
                {
                    XPathError = string.Join("\n", errors),
                    Results = Array.Empty<object>(),
                };
        }

        internal static (string error, object value) ReadXPathValue(SerializedProperty property, MemberInfo memberInfo, object parent)
        {
            (string getValueError, int _, object curValue) = Util.GetValue(property, memberInfo, parent);
            if (getValueError == "")
            {
                if (curValue is IWrapProp wrapProp)
                {
                    object originalWrapValue = Util.GetWrapValue(wrapProp);
                    return ("", originalWrapValue);
                }
            }
            return (getValueError, curValue);
        }

        public static bool NothingSigner(GetByXPathAttribute getByXPathAttribute)
        {
            return !getByXPathAttribute.AutoResignToValue && !getByXPathAttribute.AutoResignToNull && !getByXPathAttribute.InitSign
                   && !getByXPathAttribute.UseResignButton && !getByXPathAttribute.UseErrorMessage;
        }

        public static (string error, Type expectType, Type expectInterface) GetExpectedTypeOfProp(
            SerializedProperty property, MemberInfo info)
        {
            Type targetType = info is FieldInfo fi ? fi.FieldType : ((PropertyInfo)info).PropertyType;

            Type rawType = SerializedUtils.IsArrayOrDirectlyInsideArray(property)
                ? ReflectUtils.GetElementType(targetType)
                : targetType;

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
            Debug.Log($"targetType={targetType}, rawType={rawType}");
#endif
            if (!typeof(IWrapProp).IsAssignableFrom(rawType))
            {
                return ("", rawType, GetInterface(rawType, property, info));
            }

            // Debug.Log($"Raw Type: {rawType}");

            Type wrapType = ReflectUtils.GetIWrapPropType(rawType);
            if (wrapType == null)
            {
                return ($"Failed to get wrap type from {property.propertyPath}", null, null);
            }

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
            Debug.Log($"wrapType={wrapType}, property={property.propertyPath}");
#endif

            return ("", wrapType, GetInterface(rawType, property, info));
        }


        private static Type GetInterface(Type rawType, SerializedProperty property, MemberInfo info)
        {
            string propertyPath = property.propertyPath;
            (bool _, string[] propPathSegs) = SerializedUtils.TrimEndArray(propertyPath.Split('.'));

            // ReSharper disable once InvertIf
            if (propPathSegs.Length > 0 && propPathSegs[^1].EndsWith(Util.SaintsSerializedVarSuffix))
            {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                Debug.Log($"checking {Util.SaintsSerializedVarSuffix}");
#endif
                SaintsSerializedActualAttribute actualAttribute = ReflectCache
                    .GetCustomAttributes<SaintsSerializedActualAttribute>(info)
                    .FirstOrDefault();

                // ReSharper disable once InvertIf
                if (actualAttribute != null)
                {
                    string actualField = actualAttribute.Name;
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                    Debug.Log($"checking {actualField} target");
#endif
                    (SerializedUtils.FieldOrProp _, object parent) = SerializedUtils.GetFieldInfoAndDirectParent(property);
                    // ReSharper disable once InvertIf
                    if (parent != null)
                    {
                        bool inArray = SerializedUtils.IsArrayOrDirectlyInsideArray(property);

                        // Note: target will NEVER be a parent field. We need not to process base types there
                        Type parentType = parent.GetType();
                        FieldInfo targetFieldInfo = parentType.GetField(actualField, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                        Debug.Log($"checking targetFieldInfo={targetFieldInfo}");
#endif

                        Type wrapTargetType = null;
                        if (targetFieldInfo != null)
                        {
                            wrapTargetType = targetFieldInfo.FieldType;
                        }
                        else
                        {
                            PropertyInfo targetPropertyInfo = parentType.GetProperty(actualField,
                                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                            if (targetPropertyInfo != null)
                            {
                                wrapTargetType = targetPropertyInfo.PropertyType;
                            }
                        }

                        // ReSharper disable once InvertIf
                        if (wrapTargetType != null)
                        {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                            Debug.Log($"checking wrapTargetType={wrapTargetType}, inArray={inArray}");
#endif
                            if (inArray)
                            {
                                wrapTargetType = ReflectUtils.GetElementType(wrapTargetType);


#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                                Debug.Log($"checking unpack array wrapTargetType={wrapTargetType}");
#endif
                            }

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                            Debug.Log($"checking wrapTargetType.IsInterface={wrapTargetType}/{wrapTargetType.IsInterface}");
#endif
                            if (wrapTargetType.IsInterface)
                            {
                                return wrapTargetType;
                            }
                        }
                    }
                }
            }

            return GetInterfaceFromRawType(rawType);
        }

        private static Type GetInterfaceFromRawType(Type rawType)
        {
            Type mostBaseType = ReflectUtils.GetMostBaseType(rawType);
            if (ReflectUtils.IsSubclassOfRawGeneric(typeof(SaintsInterface<,>), mostBaseType))
            {
                return mostBaseType.GetGenericArguments()[1];
            }

            return null;
        }

        private static (bool valid, object value) ValidateXPathResult(System.Object fieldContainingObject, object each, Type expectType, Type expectInterface)
        {
            if(!PrefabCanSignCheck(fieldContainingObject, each))
            {
                return (false, null);
            }

            object result;
            // Debug.Log($"{each}");
            if (expectType.IsInstanceOfType(each))
            {
                result = each;
            }
            else if (each is UnityEngine.Object uObject)
            {
                UnityEngine.Object r = Util.GetTypeFromObj(uObject, expectType);

                if (!r)
                {
                    return (false, null);
                }

                result = r;
            }
            else
            {
                return (false, null);
            }

            if (expectInterface == null)
            {
                return (true, result);
            }

            if (expectInterface.IsInstanceOfType(result))
            {
                return (true, result);
            }

            if (result is GameObject resultGo)
            {
                result = resultGo.transform;
            }
            if(result is Component resultComponent)
            {
                foreach (Component component in resultComponent.GetComponents<Component>())
                {
                    // Debug.Log($"{expectInterface}/{component}")
                    if (!component)  // some broken component
                    {
                        continue;
                    }
                    if (expectInterface.IsAssignableFrom(component.GetType()))
                    {
                        return (true, component);
                    }
                }
            }

            bool valid = expectInterface.IsAssignableFrom(result.GetType());
            return valid ? (true, result) : (false, null);
        }


        internal static IEnumerable<object> ResolveXPathValues(IEnumerable<XPathStep> xPathSteps,
            OptimizationPayload optimizationPayload, Type expectedType, Type expectedInterface,
            SerializedProperty property, MemberInfo info, object parent)
        {
            if (optimizationPayload != null)
            {
                xPathSteps = PrepareShortcutSteps(xPathSteps, expectedType, expectedInterface);
            }
            IEnumerable<PathResolver.Node> accValues = PathResolver.Resolve(xPathSteps,
                PathResolver.CreateContext(property, info, parent), true);
            if (optimizationPayload is GetInSiblingsPayload)
            {
                GameObject self = property.serializedObject.targetObject is GameObject go ? go
                    : (property.serializedObject.targetObject as Component)?.gameObject;
                accValues = accValues.Where(node => (node.Resource is GameObject resultGo ? resultGo
                    : (node.Resource as Component)?.gameObject) != self);
            }
            return accValues
                .Select(each =>
                {
                    // ReSharper disable once InvertIf
                    if (each.ResourceType == PathResolver.ResourceType.File)
                    {
                        string assetPath = string.IsNullOrEmpty(each.FolderPath)
                            ? (string)each.Resource
                            : $"{each.FolderPath}/{each.Resource}";
                        // Debug.Log(assetPath);
                        try
                        {
                            return AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath);
                        }
#pragma warning disable CS0168
                        catch (Exception e)
#pragma warning restore CS0168
                        {
#if SAINTSFIELD_DEBUG
                            Debug.LogException(e);
#endif
                            return null;
                        }
                    }

                    return each.Resource;
                })
                .Where(each => !RuntimeUtil.IsNull(each))
                .Select(each => ValidateXPathResult(property.serializedObject.targetObject, each, expectedType, expectedInterface))
                .Where(each => each.valid)
                .Select(each => each.value);

        }

        internal static (bool hasRoot, GameObject prefabRoot) GetPrefabRoot()
        {
            return PathResolver.GetPrefabRoot();
        }
        internal static bool PrefabCanSignCheck(System.Object signToObj, object signFrom)
        {
            // ReSharper disable once UseNegatedPatternInIsExpression
            if (!(signToObj is Component signToComp))
            {
                return true;
            }

            GameObject signToGo = signToComp.gameObject;
            UnityEngine.SceneManagement.Scene signToScene = signToGo.scene;

            switch (signFrom)
            {
                case GameObject singFromGo:
                    if (!SceneCompare(singFromGo.scene, signToScene))
                    {
                        return false;
                    }

                    break;
                case Component signFromComp:
                    if (!SceneCompare(signFromComp.gameObject.scene, signToScene))
                    {
                        return false;
                    }

                    break;
            }

            return true;
        }

        private static bool SceneCompare(UnityEngine.SceneManagement.Scene signFrom, UnityEngine.SceneManagement.Scene signTo)
        {
            if (signFrom.IsValid())   // `from` is a scene object
            {
                return signFrom == signTo;  // `to` must also be a scene object
            }

            // `from` is an asset
            return true;  // `to` can be anything
        }

        private static IEnumerable<XPathStep> PrepareShortcutSteps(IEnumerable<XPathStep> steps, Type expectedType, Type expectedInterface)
        {
            foreach (XPathStep original in steps)
            {
                XPathStep step = original;
                if (step.Attr is XPathAttrGetComponents components)
                {
                    string typeName = components.TypeName;
                    if (!string.IsNullOrEmpty(typeName))
                    {
                        if (PathResolver.FindTypes(typeName).Contains(typeof(GameObject)))
                        {
                            step.Attr = null;
                            step.CollectionOperations = Array.Empty<XPathCollectionOperation>();
                        }
                    }
                    else if (typeof(Component).IsAssignableFrom(expectedType))
                    {
                        step.Attr = new XPathAttrGetComponents(expectedType.FullName, components.FirstOnly);
                    }
                    else
                    {
                        step.Attr = null;
                        step.CollectionOperations = Array.Empty<XPathCollectionOperation>();
                    }
                    if (step.Attr != null && expectedInterface != null)
                    {
                        step.Predicates = (step.Predicates ?? Array.Empty<IReadOnlyList<XPathPredicate>>()).Concat(new[]
                        {
                            (IReadOnlyList<XPathPredicate>)new[] { new XPathPredicate
                            {
                                Attr = new XPathAttrAs(expectedInterface.FullName),
                                FilterComparer = new FilterComparerTruly(),
                            } },
                        }).ToArray();
                    }
                }
                yield return step;
            }
        }

        internal static bool Mismatch(object originalValue, object targetValue)
        {
            bool equal = Util.GetIsEqual(originalValue, targetValue);
            // ReSharper disable once InvertIf
            if (!equal && originalValue is IWrapProp wrapProp)
            {
                object originalWrapValue = Util.GetWrapValue(wrapProp);
                equal = Util.GetIsEqual(originalWrapValue, targetValue);
            }

            return !equal;
        }

        internal static string DoSignPropertyCacheAction(PropertyCache propertyCache, Action<PropertyCache> sign)
        {
            if (!HelperPreDoSignPropertyCache(propertyCache))
            {
                return string.Empty;
            }
            sign(propertyCache);
            string msg = GetToastMessage(propertyCache);
            HelperPostDoSignPropertyCache(propertyCache);
            return msg;
        }


#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        public static readonly Dictionary<string, GetByXPathAttributeDrawer.GetByXPathGenericCache> SharedCache =
            new Dictionary<string, GetByXPathAttributeDrawer.GetByXPathGenericCache>();

        public static (bool, string noticeMessage) HelperGetArraySize(SerializedProperty arrayProperty, FieldInfo info, bool isImGui)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return (false, string.Empty);
            }

            if (arrayProperty.arraySize > 0)
            {
                return (isImGui, string.Empty);
            }

            string key = arrayProperty.propertyPath;

            GetByXPathAttributeDrawer.GetByXPathGenericCache target = new GetByXPathAttributeDrawer.GetByXPathGenericCache
            {
                // ImGuiRenderCount = 1,
                Error = "",
                // GetByXPathAttributes = attributes,
                ArrayProperty = arrayProperty,
            };

            if (SharedCache.TryGetValue(key, out GetByXPathAttributeDrawer.GetByXPathGenericCache exists))
            {
                target = exists;
            }

            (GetByXPathAttribute[] attributes, object parent) = SerializedUtils.GetAttributesAndDirectParent<GetByXPathAttribute>(arrayProperty);
            target.GetByXPathAttributes = attributes;

            if(GetByXPathUtils.NothingSigner(target.GetByXPathAttributes[0]))
            {
                return (false, string.Empty);
            }

            (string typeError, Type expectType, Type expectInterface) = GetByXPathUtils.GetExpectedTypeOfProp(arrayProperty, info);

            // Debug.Log($"array expectType={expectType}");

            if (typeError != "")
            {
                return (false, string.Empty);
            }

            target.ExpectedType = expectType;
            target.ExpectedInterface = expectInterface;

            // bool refreshResources = true;
            // if (isImGui)
            // {
            //     refreshResources = EditorApplication.timeSinceStartup - target.ImGuiResourcesLastTime > SaintsFieldConfigUtil.GetByXPathLoopIntervalMsIMGUI() / 1000f;
            // }

            IReadOnlyList<object> expandedResults;
            // if(true)
            {

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                Debug.Log($"#GetByXPath# refresh resources for {arrayProperty.propertyPath}");
#endif

                GetByXPathUtils.GetXPathValuesResult iterResults = GetByXPathUtils.CalcXPathValues(
                    target.GetByXPathAttributes
                        .Select(xPathAttribute => new GetByXPathAttributeDrawer.XPathResourceInfo
                        {
                            OptimizationPayload = xPathAttribute.OptimizationPayload,
                            OrXPathInfoList = xPathAttribute.XPathInfoAndList.SelectMany(each => each).ToArray(),
                        })
                        .ToArray(),
                    target.ExpectedType,
                    target.ExpectedInterface,
                    arrayProperty,
                    info,
                    parent);

                expandedResults = iterResults.Results.ToArray();
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                Debug.Log($"#GetByXPath# expandedResults={expandedResults.Count}/{string.Join(", ", expandedResults)}");
#endif
                target.CachedResults = expandedResults;
                // target.ImGuiResourcesLastTime = EditorApplication.timeSinceStartup;
            }
            // else
            // {
            //     expandedResults = target.CachedResults;
            //     Debug.Assert(expandedResults != null);
            // }

            if (expandedResults.Count == 0)
            {
                return (true, string.Empty);
            }

            GetByXPathAttribute getByXPathAttribute = target.GetByXPathAttributes[0];

            // string message = string.Empty;
            List<string> messages = new List<string>();

            if (arrayProperty.arraySize != 0 && arrayProperty.arraySize < expandedResults.Count && !getByXPathAttribute.AutoResignToNull)
            {
            }
            else
            {
                int originalLength = arrayProperty.arraySize;
                arrayProperty.arraySize = expandedResults.Count;
                var message = $"{arrayProperty.displayName} length {originalLength} -> {arrayProperty.arraySize}";
                messages.Add(message);
                // EnqueueSceneViewNotification(
                //     $"Adjust array {arrayProperty.displayName} to length {arrayProperty.arraySize}");
            }
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
            Debug.Log($"#GetByXPath# Helper: Adjust array {arrayProperty.displayName} to length {arrayProperty.arraySize}");
#endif
            arrayProperty.serializedObject.ApplyModifiedProperties();

            if(getByXPathAttribute.InitSign)
            {
                foreach ((object targetResult, int propertyCacheKey) in expandedResults.WithIndex())
                {
                    SerializedProperty processingProperty;
                    try
                    {
                        processingProperty =
                            target.ArrayProperty.GetArrayElementAtIndex(propertyCacheKey);
                    }
#pragma warning disable CS0168
                    catch (NullReferenceException e)
#pragma warning restore CS0168
                    {
#if SAINTSFIELD_DEBUG
                        Debug.LogException(e);
#endif

                        return (false, string.Join("\n", messages));
                    }

                    (SerializedUtils.FieldOrProp fieldOrProp, object fieldParent) =
                        SerializedUtils.GetFieldInfoAndDirectParent(processingProperty);
                    GetByXPathUtils.PropertyCache propertyCache
                        = target.IndexToPropertyCache[propertyCacheKey]
                            = new GetByXPathUtils.PropertyCache
                            {
                                // ReSharper disable once RedundantCast
                                MemberInfo = fieldOrProp.IsField ? (MemberInfo)fieldOrProp.FieldInfo : fieldOrProp.PropertyInfo,
                                Parent = fieldParent,
                                SerializedProperty = processingProperty,
                            };

                    propertyCache.OriginalValue = null;
                    propertyCache.TargetValue = targetResult;
                    bool targetIsNull = RuntimeUtil.IsNull(targetResult);
                    propertyCache.TargetIsNull = targetIsNull;

                    propertyCache.MisMatch = !targetIsNull;

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                    Debug.Log($"#GetByXPath# Helper: Sign {propertyCache.SerializedProperty.propertyPath} from {propertyCache.OriginalValue} to {propertyCache.TargetValue}");
#endif

                    bool canSign = GetByXPathUtils.HelperPreDoSignPropertyCache(propertyCache);

                    // ReSharper disable once InvertIf
                    if (canSign)
                    {
                        string msg = GetByXPathUtils.GetToastMessage(propertyCache);
                        messages.Add(msg);
                        // Toast.Success(msg);
                        GetByXPathUtils.HelperDoSignPropertyCache(propertyCache);
                        GetByXPathUtils.HelperPostDoSignPropertyCache(propertyCache);
                        propertyCache.SerializedProperty.serializedObject.ApplyModifiedProperties();
                    }
                }

#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                Debug.Log($"#GetByXPath# Helper: Apply changes to {arrayProperty.serializedObject.targetObject}");
#endif

                arrayProperty.serializedObject.ApplyModifiedProperties();
            }


            SharedCache[key] = target;

            return (isImGui, string.Join("\n", messages));
        }
    }

}
