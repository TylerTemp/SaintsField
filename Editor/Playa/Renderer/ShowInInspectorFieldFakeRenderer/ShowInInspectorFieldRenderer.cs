using System;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Playa.Renderer.BaseRenderer;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.Playa.Renderer.ShowInInspectorFieldFakeRenderer
{
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class ShowInInspectorFieldRenderer: AbsRenderer
    {
        protected override bool AllowGuiColor => true;

        public ShowInInspectorFieldRenderer(SerializedObject serializedObject, SaintsFieldWithInfo fieldWithInfo) : base(serializedObject, fieldWithInfo)
        {
        }

#if UNITY_2021_3_OR_NEWER
        private Func<string, bool> _searchFunc;
#endif
        public override bool OnSearchField(string searchString)
        {
#if UNITY_2021_3_OR_NEWER
            return _searchFunc?.Invoke(searchString) ?? false;
#endif

#pragma warning disable CS0162 // Unreachable code detected
            // ReSharper disable once HeuristicUnreachableCode
            return false;
#pragma warning restore CS0162 // Unreachable code detected
        }

        private static (string error, object value) GetValue(SaintsFieldWithInfo fieldWithInfo)
        {
            (object _, object useTarget) = GetRefreshedTarget(fieldWithInfo, fieldWithInfo.Targets[0]);

            if (fieldWithInfo.FieldInfo != null)
            {
                // Debug.Log($"getting {fieldWithInfo.FieldInfo.Name}");
                object fieldValue;
                try
                {
                    fieldValue = fieldWithInfo.FieldInfo.GetValue(useTarget);
                }
                catch (Exception e)
                {
#if SAINTSFIELD_DEBUG
                    Debug.LogWarning(e);
#endif
                    return (e.Message, null);
                }
                return ("", fieldValue);
            }

            if (fieldWithInfo.PropertyInfo.CanRead)
            {
                // Debug.Log($"getting {fieldWithInfo.PropertyInfo.Name}");
                try
                {
                    return ("", fieldWithInfo.PropertyInfo.GetValue(useTarget));
                }
                catch (Exception e)
                {
#if SAINTSFIELD_DEBUG
                    Debug.LogWarning(e);
#endif
                    string message = e.InnerException?.Message ?? e.Message;
                    return (message, null);
                }
            }

            return ("Can not get value", null);
        }

        private static string GetName(SaintsFieldWithInfo fieldWithInfo) =>
            fieldWithInfo.PropertyInfo?.Name ?? fieldWithInfo.FieldInfo.Name;

        private static string GetNiceName(SaintsFieldWithInfo fieldWithInfo) =>
            ObjectNames.NicifyVariableName(GetName(fieldWithInfo));

        private Action<object> GetSetterOrNull(SaintsFieldWithInfo fieldWithInfo)
        {
            OnValueChangedAttribute onValueChanged = fieldWithInfo.PlayaAttributes?.OfType<OnValueChangedAttribute>().FirstOrDefault();
            string callback = "";
            if (onValueChanged != null)
            {
                callback = onValueChanged.Callback;
            }

            if (fieldWithInfo.FieldInfo != null)
            {
                if (fieldWithInfo.FieldInfo.IsLiteral || fieldWithInfo.FieldInfo.IsInitOnly)
                {
                    return null;
                }
                return value =>
                {
                    (object rawMemberValue, object useTarget) = GetRefreshedTarget(fieldWithInfo, fieldWithInfo.Targets[0]);
                    fieldWithInfo.FieldInfo.SetValue(useTarget, value);
                    if (!string.IsNullOrEmpty(callback))
                    {
                        (string error, MemberInfo _, object _) = Util.GetOf<object>(callback, null, fieldWithInfo.SerializedProperty,
                            (MemberInfo)fieldWithInfo.FieldInfo ?? fieldWithInfo.PropertyInfo, useTarget, new[]{value});
                        if (error != "")
                        {
                            Debug.LogError(error);
                        }
                    }
                    if (ReflectUtils.TypeIsStruct(fieldWithInfo.Targets[0].GetType()))
                    {
                        BackWriteCallback(rawMemberValue, useTarget);
                    }
                    // Debug.Log(fieldWithInfo.SaintsSerializedProp?.propertyPath);
                    // SetAndApplySaintsSerialization(fieldWithInfo.SaintsSerializedProp, fieldWithInfo.FieldInfo.Name, value);
                };
            }

            if (fieldWithInfo.PropertyInfo.CanWrite)
            {
                return value =>
                {
                    (object rawMemberValue, object useTarget) = GetRefreshedTarget(fieldWithInfo, fieldWithInfo.Targets[0]);
                    fieldWithInfo.PropertyInfo.SetValue(useTarget, value);
                    if (!string.IsNullOrEmpty(callback))
                    {
                        (string error, MemberInfo _, object _) = Util.GetOf<object>(callback, null, fieldWithInfo.SerializedProperty,
                            (MemberInfo)fieldWithInfo.FieldInfo ?? fieldWithInfo.PropertyInfo, useTarget,
                            new[] { value });
                        if (error != "")
                        {
                            Debug.LogError(error);
                        }
                    }
                    if (ReflectUtils.TypeIsStruct(fieldWithInfo.Targets[0].GetType()))
                    {
                        BackWriteCallback(rawMemberValue, useTarget);
                    }
                };
            }

            return null;
        }

//         private static void SetAndApplySaintsSerialization(SerializedProperty saintsSerializedProp, string fieldInfoName, object value)
//         {
//             // if (EditorApplication.isPlayingOrWillChangePlaymode)
//             // {
//             //     return;
//             // }
//
//             if (saintsSerializedProp == null || !SerializedUtils.IsOk(saintsSerializedProp))
//             {
//                 // Debug.Log($"Not valid {saintsSerializedProp}");
//                 return;
//             }
//
//             SerializedProperty targetContainer = null;
//             for (int index = 0; index < saintsSerializedProp.arraySize; index++)
//             {
//                 SerializedProperty checkProp = saintsSerializedProp.GetArrayElementAtIndex(index);
//                 if (checkProp.FindPropertyRelative(nameof(SaintsSerializedProperty.name)).stringValue == fieldInfoName)
//                 {
//                     targetContainer = checkProp;
//                     break;
//                 }
//             }
//
//             if (targetContainer == null)
//             {
//                 // Debug.Log($"Nothing found for {fieldInfoName} in {saintsSerializedProp.propertyPath}");
//                 return;
//             }
//
//             if (targetContainer.FindPropertyRelative(nameof(SaintsSerializedProperty.propertyType)).intValue == (int)SaintsPropertyType.EnumLong)
//             {
//                 targetContainer.FindPropertyRelative(nameof(SaintsSerializedProperty.longValue)).longValue = Convert.ToInt64(value);
//                 targetContainer.serializedObject.ApplyModifiedProperties();
//             }
//             else if (targetContainer.FindPropertyRelative(nameof(SaintsSerializedProperty.propertyType)).intValue == (int)SaintsPropertyType.EnumULong)
//             {
//                 bool changed = false;
//                 if(targetContainer.FindPropertyRelative(nameof(SaintsSerializedProperty.collectionType)).intValue == (int) CollectionType.Default)
//                 {
// #if UNITY_2022_1_OR_NEWER
//                     targetContainer.FindPropertyRelative(nameof(SaintsSerializedProperty.uLongValue)).ulongValue =
//                         Convert.ToUInt64(value);
//                     changed = true;
// #endif
//                 }
//                 else
//                 {
//                     SerializedProperty uLongValuesProp = targetContainer.FindPropertyRelative(nameof(SaintsSerializedProperty.uLongValues));
//                     int arraySize = uLongValuesProp.arraySize;
//                     int index = 0;
//                     foreach (object v in (IEnumerable)value)
//                     {
//                         if (index >= arraySize)
//                         {
//                             uLongValuesProp.InsertArrayElementAtIndex(index);
//                             changed = true;
//                         }
//
// #if UNITY_2022_1_OR_NEWER
//                         SerializedProperty targetElement = uLongValuesProp.GetArrayElementAtIndex(index);
//                         ulong targetNewValue = Convert.ToUInt64(v);
//                         if (targetElement.ulongValue != targetNewValue)
//                         {
//                             targetElement.ulongValue = targetNewValue;
//                             changed = true;
//                         }
// #endif
//                         index++;
//                     }
//
//                     if (index < uLongValuesProp.arraySize)
//                     {
//                         uLongValuesProp.arraySize = index;
//                         changed = true;
//                     }
//                 }
//
//                 if(changed)
//                 {
//                     targetContainer.serializedObject.ApplyModifiedProperties();
//                 }
//             }
//             else if (targetContainer.FindPropertyRelative(nameof(SaintsSerializedProperty.propertyType)).intValue == (int)SaintsPropertyType.EnumLong)
//             {
//                 bool changed = false;
//                 if(targetContainer.FindPropertyRelative(nameof(SaintsSerializedProperty.collectionType)).intValue == (int) CollectionType.Default)
//                 {
//                     targetContainer.FindPropertyRelative(nameof(SaintsSerializedProperty.longValue)).longValue = Convert.ToInt64(value);
//                     changed = true;
//                 }
//                 else
//                 {
//                     SerializedProperty longValuesProp = targetContainer.FindPropertyRelative(nameof(SaintsSerializedProperty.longValues));
//                     int arraySize = longValuesProp.arraySize;
//                     int index = 0;
//                     foreach (object v in (IEnumerable)value)
//                     {
//                         if (index >= arraySize)
//                         {
//                             longValuesProp.InsertArrayElementAtIndex(index);
//                             changed = true;
//                         }
//
// #if UNITY_2022_1_OR_NEWER
//                         SerializedProperty targetElement = longValuesProp.GetArrayElementAtIndex(index);
//                         long targetNewValue = Convert.ToInt64(v);
//                         if (targetElement.longValue != targetNewValue)
//                         {
//                             targetElement.longValue = targetNewValue;
//                             changed = true;
//                         }
// #endif
//                         index++;
//                     }
//
//                     if (index < longValuesProp.arraySize)
//                     {
//                         longValuesProp.arraySize = index;
//                         changed = true;
//                     }
//                 }
//
//                 if(changed)
//                 {
//                     targetContainer.serializedObject.ApplyModifiedProperties();
//                 }
//             }
//         }

        private static Type GetFieldType(SaintsFieldWithInfo fieldWithInfo) =>
            fieldWithInfo.FieldInfo?.FieldType ?? fieldWithInfo.PropertyInfo.PropertyType;

        public override string ToString()
        {
            return $"<NativeFP {GetFriendlyName(FieldWithInfo)}/>";
        }
    }
}
