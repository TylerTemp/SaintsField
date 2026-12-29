using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Drawers.LayerDrawer;
using SaintsField.Editor.Drawers.SaintsRowDrawer;
using SaintsField.Playa;
using SaintsField.Utils;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.Utils
{
    public static class SerializedUtils
    {
        public static readonly char[] DotSplitSeparator = { '.' };

        internal static Type ResolveManagedReferenceType(string typeName)
        {
            if (string.IsNullOrEmpty(typeName))
            {
                return null;
            }

            int separator = typeName.IndexOf(' ');
            if (separator <= 0 || separator == typeName.Length - 1)
            {
                return null;
            }

            string assemblyName = typeName.Substring(0, separator);
            // Unity separates nested types with '/', while reflection expects '+'.
            string className = typeName.Substring(separator + 1).Replace('/', '+');
            return Type.GetType($"{className}, {assemblyName}");
        }

        public static SerializedProperty FindPropertyByAutoPropertyName(SerializedObject obj, string propName)
        {
            return obj.FindProperty(RuntimeUtil.GetAutoPropertyName(propName));
        }

        public static SerializedProperty FindPropertyByAutoPropertyName(SerializedProperty property, string propName)
        {
            return property.FindPropertyRelative(RuntimeUtil.GetAutoPropertyName(propName));
        }

        public static string TrimKBackingField(string oriName)
        {
            const string suffix = ">k__BackingField";  // 16 chars
            const int suffixLength = 16;

            const int minLength = 1 + suffixLength;

            int originalLength = oriName.Length;
            if (originalLength <= minLength)
            {
                return oriName;
            }

            ReadOnlySpan<char> span = oriName.AsSpan();

            if (span[0] != '<' || !span.EndsWith(suffix))
            {
                return oriName;
            }

            ReadOnlySpan<char> sliced = span.Slice(1, originalLength - minLength);
            return new string(sliced);
        }

        public static bool IsArrayOrDirectlyInsideArray(SerializedProperty property)
        {
            bool extractFromArrayType = property.propertyType == SerializedPropertyType.Generic && property.isArray;
            if (extractFromArrayType)
            {
                return true;
            }
            int index = PropertyPathIndex(property.propertyPath);
            return index >= 0;
        }

        public readonly struct FieldOrProp
        {
            public readonly bool IsField;
            public readonly FieldInfo FieldInfo;
            public readonly PropertyInfo PropertyInfo;

            public FieldOrProp(FieldInfo fieldInfo)
            {
                IsField = true;
                FieldInfo = fieldInfo;
                PropertyInfo = null;
            }

            public FieldOrProp(PropertyInfo propertyInfo)
            {
                IsField = false;
                FieldInfo = null;
                PropertyInfo = propertyInfo;
            }

            public override string ToString()
            {
                return IsField ? FieldInfo.ToString() : PropertyInfo.ToString();
            }
        }

        public static (FieldOrProp fieldOrProp, object parent) GetFieldInfoAndDirectParent(SerializedProperty property)
        {
            string originPath = property.propertyPath;
            string[] propPaths = originPath.Split(DotSplitSeparator);
            (bool arrayTrim, string[] propPathSegments) = TrimEndArray(propPaths);
            if (arrayTrim)
            {
                propPaths = propPathSegments;
            }

            return GetFieldInfoAndDirectParentByPathSegments(property, propPaths);
        }

        public static (FieldOrProp fieldOrProp, object parent) GetFieldInfoAndDirectParentByPathSegments(
            SerializedProperty property, IEnumerable<string> pathSegments)
        {
            return GetFieldInfoAndParentListByPathSegments(property.serializedObject.targetObject, pathSegments)[0];
            // object sourceObj = property.serializedObject.targetObject;
            // FieldOrProp fieldOrProp = default;
            //
            // bool preNameIsArray = false;
            // foreach (string propSegName in pathSegments)
            // {
            //     // Debug.Log($"check key {propSegName}");
            //     if(propSegName == "Array")
            //     {
            //         preNameIsArray = true;
            //         continue;
            //     }
            //     if (propSegName.StartsWith("data[") && propSegName.EndsWith("]"))
            //     {
            //         Debug.Assert(preNameIsArray);
            //         // Debug.Log(propSegName);
            //         // Debug.Assert(targetProp != null);
            //         preNameIsArray = false;
            //
            //         int elemIndex = Convert.ToInt32(propSegName.Substring(5, propSegName.Length - 6));
            //
            //         object useObject;
            //
            //         if(fieldOrProp.FieldInfo is null && fieldOrProp.PropertyInfo is null)
            //         {
            //             useObject = sourceObj;
            //         }
            //         else
            //         {
            //             useObject = fieldOrProp.IsField
            //                 // ReSharper disable once PossibleNullReferenceException
            //                 ? fieldOrProp.FieldInfo.GetValue(sourceObj)
            //                 : fieldOrProp.PropertyInfo.GetValue(sourceObj);
            //         }
            //
            //         // Debug.Log($"Get index from obj {useObject}[{elemIndex}]");
            //         sourceObj = Util.GetValueAtIndex(useObject, elemIndex).Item2;
            //         // Debug.Log($"Get index from obj `{useObject}` returns {sourceObj}");
            //         fieldOrProp = default;
            //         // Debug.Log($"[index={elemIndex}]={targetObj}");
            //         continue;
            //     }
            //
            //     preNameIsArray = false;
            //
            //     // if (propSegName.StartsWith("<") && propSegName.EndsWith(">k__BackingField"))
            //     // {
            //     //     propSegName = propSegName.Substring(1, propSegName.Length - 17);
            //     // }
            //
            //     // Debug.Log($"get obj {sourceObj}.{propSegName}")
            //     //
            //     if (sourceObj == null)  // TODO: better error handling
            //     {
            //         return (default, null);
            //     }
            //     // ;
            //     // ReSharper disable once UseNegatedPatternInIsExpression
            //     if (!(fieldOrProp.FieldInfo is null)
            //         // ReSharper disable once UseNegatedPatternInIsExpression
            //         || !(fieldOrProp.PropertyInfo is null))
            //     {
            //         sourceObj = fieldOrProp.IsField
            //             // ReSharper disable once PossibleNullReferenceException
            //             ? fieldOrProp.FieldInfo.GetValue(sourceObj)
            //             : fieldOrProp.PropertyInfo.GetValue(sourceObj);
            //         // Debug.Log($"get key {propSegName} sourceObj = {sourceObj}");
            //     }
            //
            //     fieldOrProp = GetFileOrProp(sourceObj, propSegName);
            // }
            //
            // return (fieldOrProp, sourceObj);
        }

        public static IReadOnlyList<(FieldOrProp fieldOrProp, object parent)> GetFieldInfoAndParentListByPathSegments(
            object sourceObj, IEnumerable<string> pathSegments)
        {
            List<(FieldOrProp fieldOrProp, object parent)> results =
                new List<(FieldOrProp fieldOrProp, object parent)>();
            // object sourceObj = property.serializedObject.targetObject;
            FieldOrProp fieldOrProp = default;

            bool preNameIsArray = false;
            foreach (string propSegName in pathSegments)
            {
                // Debug.Log($"check key {propSegName}");
                if(propSegName == "Array")
                {
                    preNameIsArray = true;
                    continue;
                }
                if (propSegName.StartsWith("data[") && propSegName.EndsWith("]"))
                {
                    Debug.Assert(preNameIsArray);
                    // Debug.Log(propSegName);
                    // Debug.Assert(targetProp != null);
                    preNameIsArray = false;

                    int elemIndex = Convert.ToInt32(propSegName.Substring(5, propSegName.Length - 6));

                    object useObject;

                    if(fieldOrProp.FieldInfo is null && fieldOrProp.PropertyInfo is null)
                    {
                        useObject = sourceObj;
                    }
                    else
                    {
                        useObject = fieldOrProp.IsField
                            // ReSharper disable once PossibleNullReferenceException
                            ? fieldOrProp.FieldInfo.GetValue(sourceObj)
                            : fieldOrProp.PropertyInfo.GetValue(sourceObj);
                    }

                    // Debug.Log($"Get index from obj {useObject}[{elemIndex}]");
                    sourceObj = Util.GetValueAtIndexFromCollection(useObject, elemIndex).Item2;
                    // Debug.Log($"Get index from obj `{useObject}` returns {sourceObj}");
                    fieldOrProp = default;
                    // Debug.Log($"[index={elemIndex}]={targetObj}");
                    continue;
                }

                preNameIsArray = false;

                // if (propSegName.StartsWith("<") && propSegName.EndsWith(">k__BackingField"))
                // {
                //     propSegName = propSegName.Substring(1, propSegName.Length - 17);
                // }

                // Debug.Log($"get obj {sourceObj}.{propSegName}")
                //
                if (sourceObj == null)  // TODO: better error handling
                {
                    break;
                    // return (default, null);
                }
                // ;
                // ReSharper disable once UseNegatedPatternInIsExpression
                if (!(fieldOrProp.FieldInfo is null)
                    // ReSharper disable once UseNegatedPatternInIsExpression
                    || !(fieldOrProp.PropertyInfo is null))
                {
                    sourceObj = fieldOrProp.IsField
                        // ReSharper disable once PossibleNullReferenceException
                        ? fieldOrProp.FieldInfo.GetValue(sourceObj)
                        : fieldOrProp.PropertyInfo.GetValue(sourceObj);
                    // Debug.Log($"get key {propSegName} sourceObj = {sourceObj}");
                }

                fieldOrProp = GetFileOrProp(sourceObj, propSegName);
                results.Add((fieldOrProp, sourceObj));
            }

            results.Reverse();
            return results;
            // return (fieldOrProp, sourceObj);
        }

        public static string GetUniqueIdArray(SerializedProperty property)
        {
            string[] paths = property.propertyPath.Split(DotSplitSeparator);

            (bool _, string[] propPathSegments) = TrimEndArray(paths);

#if UNITY_6000_4_OR_NEWER
            EntityId
#else
            int
#endif
                objectId = property.serializedObject.targetObject.
#if UNITY_6000_4_OR_NEWER
                    GetEntityId
#else
                    GetInstanceID
#endif
                        ();

            return $"{objectId}_{string.Join(".", propPathSegments)}";
        }

        public static (string error, SerializedProperty property) GetArrayProperty(SerializedProperty property)
        {
            // Debug.Log(property.propertyPath);
            string[] paths = property.propertyPath.Split(DotSplitSeparator);

            (bool arrayTrim, string[] propPathSegments) = TrimEndArray(paths);
            if (!arrayTrim)
            {
                return ($"{property.propertyPath} is not an array/list.", null);
            }

            string arrayPath = string.Join(".", propPathSegments);
            SerializedProperty arrayProp = property.serializedObject.FindProperty(arrayPath);
            if (arrayProp == null)
            {
                return ($"Can't find {arrayPath} on {property.serializedObject}", null);
            }

            if (!arrayProp.isArray)
            {
                return ($"{arrayPath} on {property.serializedObject} is not an array/list", null);
            }

            return ("", arrayProp);
        }

        public static (bool trimed, string[] propPathSegs) TrimEndArray(string[] propPathSegments)
        {

            int usePathLength = propPathSegments.Length;

            if (usePathLength <= 2)
            {
                return (false, propPathSegments);
            }

            string lastPart = propPathSegments[usePathLength - 1];
            string secLastPart = propPathSegments[usePathLength - 2];
            bool isArray = secLastPart == "Array" && lastPart.StartsWith("data[") && lastPart.EndsWith("]");
            if (!isArray)
            {
                return (false, propPathSegments);
            }

            // old Unity does not have SkipLast
            string[] propPaths = new string[usePathLength - 2];
            Array.Copy(propPathSegments, 0, propPaths, 0, usePathLength - 2);
            return (true, propPaths);
        }

        public static (T[] attributes, object parent) GetAttributesAndDirectParent<T>(SerializedProperty property) where T : class
        {
            (FieldOrProp fieldOrProp, object sourceObj) = GetFieldInfoAndDirectParent(property);
            if (sourceObj is null)
            {
                return (Array.Empty<T>(), null);
            }
            // Debug.Log(fieldOrProp.IsField);
            // Debug.Log(fieldOrProp.PropertyInfo);
            // Debug.Log(fieldOrProp.PropertyInfo.GetCustomAttributes());
            // this does not work with interface type
            // Debug.Log(fieldOrProp.FieldInfo.GetCustomAttributes(typeof(ISaintsAttribute)));
            // Debug.Log(fieldOrProp.FieldInfo.GetCustomAttributes());
            // ReSharper disable once RedundantCast
            MemberInfo memberInfo = fieldOrProp.IsField ? (MemberInfo)fieldOrProp.FieldInfo : fieldOrProp.PropertyInfo;
            return (ReflectCache.GetCustomAttributes<T>(memberInfo), sourceObj);
        }

        private static FieldOrProp GetFileOrProp(object source, string name)
        {
            Type type = source.GetType();
            // Debug.Log($"get type {type}");

            while (type != null)
            {
                FieldInfo field = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                if (field != null)
                {
                    // Debug.Log($"return field {field.Name} by {name}");
                    return new FieldOrProp(field);
                }

                PropertyInfo property = type.GetProperty(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                if (property != null)
                {
                    // return property.GetValue(source, null);
                    // Debug.Log($"return prop {property.Name} by {name}");
                    return new FieldOrProp(property);
                }

                type = type.BaseType;
            }


            throw new Exception($"Unable to get {name} from {source}");
        }

        public static int PropertyPathIndex(string propertyPath)
        {
            string[] propPaths = propertyPath.Split(DotSplitSeparator);
            // ReSharper disable once UseIndexFromEndExpression
            string lastPropPath = propPaths[propPaths.Length - 1];
            if (lastPropPath.StartsWith("data[") && lastPropPath.EndsWith("]"))
            {
                return int.Parse(lastPropPath.Substring(5, lastPropPath.Length - 6));
            }

            return -1;
        }

        public static IEnumerable<SerializedProperty> GetPropertyChildren(SerializedProperty property)
        {
            if (property == null || string.IsNullOrEmpty(property.propertyPath))
            {
                yield break;
            }

            // ReSharper disable once ConvertToUsingDeclaration
            using (SerializedProperty iterator = property.Copy())
            {
                if (!iterator.NextVisible(true))
                {
                    yield break;
                }

                do
                {
                    SerializedProperty childProperty = property.FindPropertyRelative(iterator.name);
                    if(childProperty != null)
                    {
                        yield return childProperty;
                    }
                } while (iterator.NextVisible(false));
            }
        }

        public static string GetUniqueId(SerializedProperty property)
        {
#if UNITY_6000_4_OR_NEWER
            EntityId
#else
            int
#endif
                objectId = property.serializedObject.targetObject.
#if UNITY_6000_4_OR_NEWER
                GetEntityId
#else
                GetInstanceID
#endif
                ();

            return $"{objectId}_{property.propertyPath}";
        }

        public static bool IsOk(SerializedProperty property)
        {
            try
            {
                string _ = GetUniqueId(property);
                string __ = property.displayName;
            }
            catch (NullReferenceException)
            {
                return false;
            }
            catch (ObjectDisposedException)
            {
                return false;
            }
            catch (ArgumentNullException)
            {
                return false;
            }
            catch (InvalidOperationException)
            {
                return false;
            }

            return true;
        }

        public static Object GetSerObject(SerializedProperty property, MemberInfo info, object parent)
        {
            if (property.propertyType != SerializedPropertyType.Generic)
            {
                return property.objectReferenceValue;
            }

            (string error, int _, object propertyValue) = Util.GetValue(property, info, parent);

            if (error == "" && propertyValue is IWrapProp wrapProp)
            {
                return (Object)Util.GetWrapValue(wrapProp);
            }

            return null;
        }

        public static IEnumerable<SerializedProperty> GetAllField(SerializedObject obj)
        {
            obj.UpdateIfRequiredOrScript();
            SerializedProperty iterator = obj.GetIterator();
            for (bool enterChildren = true; iterator.NextVisible(enterChildren); enterChildren = false)
            {
                // using (new EditorGUI.DisabledScope("m_Script" == iterator.propertyPath))
                if("m_Script" != iterator.propertyPath)
                {
                    yield return iterator;
                }
            }
        }

        public static IEnumerable<ListSearchToken> ParseSearch(string search)
        {
            // TODO: support web search,including "search whole", -exclude, -"exclude whole"
            return search.Split(' ').Select(segment => new ListSearchToken(ListSearchType.Include, segment));
        }

        // Note: This WILL contain -1 for the sake of async searching...
        public static IEnumerable<int> SearchArrayProperty(SerializedProperty property, string searchFull, bool objectNestSearch)
        {
            IReadOnlyList<ListSearchToken> searchTokens = ParseSearch(searchFull).ToArray();
            for (int arrayElementIndex = 0; arrayElementIndex < property.arraySize; arrayElementIndex++)
            {
                SerializedProperty childProperty = property.GetArrayElementAtIndex(arrayElementIndex);
                bool all = SearchArrayPropertyItem(childProperty, searchTokens, objectNestSearch);
                if (all)
                {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_LIST_DRAWER_SETTINGS
                    Debug.Log($"found: {childProperty.propertyPath}");
#endif
                    yield return arrayElementIndex;
                }
                else
                {
                    yield return -1;
                }
            }
        }

        public static bool SearchArrayPropertyItem(SerializedProperty childProperty, IReadOnlyList<ListSearchToken> searchTokens, bool objectNestSearch)
        {
            bool all = true;
            HashSet<object>[] searchedObjectsArray = Enumerable.Range(0, searchTokens.Count)
                .Select(_ => new HashSet<object>())
                .ToArray();
            for (int tokenIndex = 0; tokenIndex < searchTokens.Count; tokenIndex++)
            {
                ListSearchToken search = searchTokens[tokenIndex];
                HashSet<object> searchedObjects = searchedObjectsArray[tokenIndex];
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_SEARCH
                    Debug.Log($"#Search# searching token@{tokenIndex}={search.Token} of property={property.name}@{arrayElementIndex} with seachedObjects={string.Join(",", searchedObjects)}");
#endif
                if (!SearchProp(childProperty, search.Token, objectNestSearch, searchedObjects))
                {
                    all = false;
                    break;
                }
            }

            return all;
        }

        public static bool SearchProp(SerializedProperty property, string rawToken, bool objectNestSearch, HashSet<object> searchedObjects)
        {
            SerializedPropertyType propertyType;
            try
            {
                propertyType = property.propertyType;
            }
            catch (ObjectDisposedException)
            {
                return false;
            }
            catch (NullReferenceException)
            {
                return false;
            }

            string token = rawToken.ToLower();

            // Debug.Log($"{property.propertyPath} is {propertyType}");

            switch (propertyType)
            {
                case SerializedPropertyType.Integer:
                    return property.intValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.Boolean:
                    return property.boolValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.Float:
                    // ReSharper disable once SpecifyACultureInStringConversionExplicitly
                    return property.floatValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.String:
                    return property.stringValue?.ToLower().Contains(token) ?? false;
                case SerializedPropertyType.Color:
                    return property.colorValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.ObjectReference:
                    if (RuntimeUtil.IsNull(property.objectReferenceValue))
                    {
                        return false;
                    }

                    // ReSharper disable once Unity.NoNullPropagation
                    if (objectNestSearch && property.objectReferenceValue is ScriptableObject so)
                    {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_SEARCH
                        Debug.Log($"#Search# nested search {so.name} with searchedObjects={string.Join(",", searchedObjects)}");
#endif

                        return SearchUnityObjectProp(so, token, searchedObjects);
                    }
                    return property.objectReferenceValue.name.ToLower().Contains(token);
                case SerializedPropertyType.LayerMask:
                    return property.intValue.ToString().Contains(token);
                case SerializedPropertyType.Enum:
                    // ReSharper disable once ConvertIfStatementToReturnStatement
                    if(property.enumNames.Length <= property.enumValueIndex || property.enumValueIndex < 0)
                    {
                        return false;
                    }
                    return property.enumNames[property.enumValueIndex].ToLower().Contains(token);
                case SerializedPropertyType.Vector2:
                    return property.vector2Value.ToString().ToLower().Contains(token);
                case SerializedPropertyType.Vector3:
                    return property.vector3Value.ToString().ToLower().Contains(token);
                case SerializedPropertyType.Vector4:
                    return property.vector4Value.ToString().ToLower().Contains(token);
                case SerializedPropertyType.Rect:
                    return property.rectValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.ArraySize:
                    if (property.isArray)
                    {
                        return property.arraySize.ToString().ToLower().Contains(token);
                    }
                    goto default;
                case SerializedPropertyType.Character:
                    return property.intValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.AnimationCurve:
                    return property.animationCurveValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.Bounds:
                    return property.boundsValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.Quaternion:
                    return property.quaternionValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.ExposedReference:
                    // ReSharper disable once Unity.NoNullPropagation
                    return property.exposedReferenceValue?.name.ToLower().Contains(token) ?? false;
                case SerializedPropertyType.FixedBufferSize:
                    return property.fixedBufferSize.ToString().ToLower().Contains(token);
                case SerializedPropertyType.Vector2Int:
                    return property.vector2IntValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.Vector3Int:
                    return property.vector3IntValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.RectInt:
                    return property.rectIntValue.ToString().ToLower().Contains(token);
                case SerializedPropertyType.BoundsInt:
                    return property.boundsIntValue.ToString().ToLower().Contains(token);
#if UNITY_2019_3_OR_NEWER
                case SerializedPropertyType.ManagedReference:
                    // if (property.managedReferenceFullTypename.Contains(token))
                    // {
                    //     return true;
                    // }
#if UNITY_2021_3_OR_NEWER
                    if (!searchedObjects.Add(property.managedReferenceValue))
                    {
                        return false;
                    }
#endif

                    foreach ((string _, SerializedProperty subProp)  in SaintsRowAttributeDrawer.GetSerializableFieldInfo(property))
                    {
                        if (SearchProp(subProp, token, objectNestSearch, searchedObjects))
                        {
                            return true;
                        }
                    }

                    return false;
#endif
                case SerializedPropertyType.Generic:
                {
                    if (property.isArray)
                    {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_LIST_DRAWER_SETTINGS
                        Debug.Log($"is array {property.arraySize}: {property.propertyPath}");
#endif
                        for (int i = 0; i < property.arraySize; i++)
                        {
                            if (SearchProp(property.GetArrayElementAtIndex(i), token, objectNestSearch, searchedObjects))
                            {
                                return true;
                            }
                        }
                        return false;
                    }

                    // ReSharper disable once LoopCanBeConvertedToQuery
                    foreach (SerializedProperty child in GetPropertyChildren(property))
                    {
                        if(SearchProp(child, token, objectNestSearch, searchedObjects))
                        {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_LIST_DRAWER_SETTINGS
                            Debug.Log($"found child: {child.propertyPath}");
#endif
                            return true;
                        }
                    }

                    return false;
                }
#if UNITY_6000_0_OR_NEWER
                case SerializedPropertyType.RenderingLayerMask:
                {
                    if (property.uintValue.ToString().Contains(token))
                    {
                        return true;
                    }

                    foreach (RenderingLayerMaskUtils.RenderingLayerInfo layerInfo in RenderingLayerMaskUtils.GetAllRenderingLayers())
                    {
                        if ((layerInfo.Mask & property.uintValue) != 0 && layerInfo.Name.ToLower().Contains(token))
                        {
                            return true;
                        }
                    }

                    return false;
                }
#endif
                case SerializedPropertyType.Gradient:
#if UNITY_2021_1_OR_NEWER
                case SerializedPropertyType.Hash128:
#endif
                default:
                    return false;
            }
        }

        public static bool SearchUnityObjectProp(Object uObject, string search, HashSet<object> searchedObjects)
        {
            if (!searchedObjects.Add(uObject))
            {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_SEARCH
                Debug.Log($"#Search# skip {so.name} as already searched in searchedObjects={string.Join(",", searchedObjects)}");
#endif
                return false;
            }

            // ReSharper disable once ConvertToUsingDeclaration
            using(SerializedObject serializedObject = new SerializedObject(uObject))
            {
                SerializedProperty iterator = serializedObject.GetIterator();
                while (iterator.NextVisible(true))
                {
                    if (SearchProp(iterator, search, true, searchedObjects))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public static (bool, object) GetPropertyValue(SerializedProperty property)
        {
            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                    return (true, property.intValue);
                case SerializedPropertyType.Boolean:
                    return (true, property.boolValue);
                case SerializedPropertyType.Float:
                    return (true, property.floatValue);
                case SerializedPropertyType.String:
                    return (true, property.stringValue);
                case SerializedPropertyType.Color:
                    return (true, property.colorValue);
                case SerializedPropertyType.ObjectReference:
                    return (true, property.objectReferenceValue);
                case SerializedPropertyType.LayerMask:
                    return (true, property.intValue);
#if UNITY_6000_0_OR_NEWER
                case SerializedPropertyType.RenderingLayerMask:
                    return (true, property.uintValue);
#endif
                case SerializedPropertyType.Enum:
                    return (true, property.intValue);
                case SerializedPropertyType.Vector2:
                    return (true, property.vector2Value);
                case SerializedPropertyType.Vector3:
                    return (true, property.vector3Value);
                case SerializedPropertyType.Vector4:
                    return (true, property.vector4Value);
                case SerializedPropertyType.Rect:
                    return (true, property.rectValue);
                case SerializedPropertyType.ArraySize:
                    if (property.isArray)
                    {
                        return (true, property.arraySize);
                    }
                    return (false, null);
                case SerializedPropertyType.Character:
                    return (true, property.intValue);
                case SerializedPropertyType.AnimationCurve:
                    return (true, property.animationCurveValue);
                case SerializedPropertyType.Bounds:
                    return (true, property.boundsValue);
                case SerializedPropertyType.Quaternion:
                    return (true, property.quaternionValue);
                case SerializedPropertyType.ExposedReference:
                    return (true, property.exposedReferenceValue);
                case SerializedPropertyType.FixedBufferSize:
                    return (true, property.fixedBufferSize);
                case SerializedPropertyType.Vector2Int:
                    return (true, property.vector2IntValue);
                case SerializedPropertyType.Vector3Int:
                    return (true, property.vector3IntValue);
                case SerializedPropertyType.RectInt:
                    return (true, property.rectIntValue);
                case SerializedPropertyType.BoundsInt:
                    return (true, property.boundsIntValue);
#if UNITY_2019_3_OR_NEWER
                case SerializedPropertyType.ManagedReference:
                    return (true, property.managedReferenceValue);
#endif
                case SerializedPropertyType.Generic:
                {
                    return (false, null);
                }
                case SerializedPropertyType.Gradient:
                    return (true, property.gradientValue);
#if UNITY_2021_1_OR_NEWER
                case SerializedPropertyType.Hash128:
                    return (true, property.hash128Value);
#endif
                default:
                    return (false, null);
            }
        }
    }
}
