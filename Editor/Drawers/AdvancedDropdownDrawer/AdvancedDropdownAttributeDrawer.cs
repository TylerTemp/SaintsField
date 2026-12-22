using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using SaintsField.DropdownBase;
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using SaintsField.Editor.Utils.WaitableUtils;
using SaintsField.Interfaces;
using SaintsField.Utils;
using UnityEditor;
using UnityEngine;

#if SAINTSFIELD_UNITASK && !SAINTSFIELD_UNITASK_DISABLE
using Cysharp.Threading.Tasks;
#endif

namespace SaintsField.Editor.Drawers.AdvancedDropdownDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.AttributePriority)]
#endif
    [CustomPropertyDrawer(typeof(AdvancedDropdownAttribute), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class AdvancedDropdownAttributeDrawer: SaintsPropertyDrawer
    {
        public struct SelectStack : IEquatable<SelectStack>
        {
            // ReSharper disable InconsistentNaming
            public int Index;
            public string Display;
            public string Icon;
            // public object Value;
            // ReSharper enable InconsistentNaming
            public bool Equals(SelectStack other)
            {
                return Index == other.Index && Display == other.Display && Icon == other.Icon;
            }

            public override bool Equals(object obj)
            {
                return obj is SelectStack other && Equals(other);
            }

            public override int GetHashCode()
            {
                return Util.CombineHashCode(Index, Display, Icon);
            }

            public override string ToString()
            {
                return $"[{Index}]{Display}";
            }
        }

        private static AdvancedDropdownMetaInfo GetMetaInfoWithDropdown(IDropdown dropdownListValue,
            SerializedProperty property, IPathedDropdownAttribute advancedDropdownAttribute, MemberInfo field,
            object parentObj, MemberInfo dropdownMemberInfo = null)
        {
            if(dropdownListValue == null)
            {
                return new AdvancedDropdownMetaInfo
                {
                    Error = "dropdownList is null",
                    MemberInfo = dropdownMemberInfo,
                    CurDisplay = "[Error]",
                    CurValues = Array.Empty<object>(),
                    DropdownListValue = null,
                    SelectStacks = Array.Empty<SelectStack>(),
                };
            }

            #region Get Cur Value

            (string curError, int _, object curValue)  = Util.GetValue(property, field, parentObj);
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_ADVANCED_DROPDOWN
            Debug.Log($"get cur value {curValue}, {parentObj}->{field}");
#endif
            if (curError != "")
            {
                return new AdvancedDropdownMetaInfo
                {
                    Error = curError,
                    MemberInfo = dropdownMemberInfo,
                    CurDisplay = "[Error]",
                    CurValues = Array.Empty<object>(),
                    DropdownListValue = null,
                    SelectStacks = Array.Empty<SelectStack>(),
                };
            }
            if (curValue is IWrapProp wrapProp)
            {
                curValue = Util.GetWrapValue(wrapProp);
            }

            // process the unique options
            (string uniqueError, IDropdown dropdownListValueUnique) = GetUniqueList(dropdownListValue, advancedDropdownAttribute.EUnique, curValue, property, field, parentObj);

            if (uniqueError != "")
            {
                return new AdvancedDropdownMetaInfo
                {
                    Error = curError,
                    MemberInfo = dropdownMemberInfo,
                    CurDisplay = "[Error]",
                    CurValues = Array.Empty<object>(),
                    DropdownListValue = null,
                    SelectStacks = Array.Empty<SelectStack>(),
                };
            }

            // string curDisplay = "";
            (IReadOnlyList<SelectStack> curSelected, string display) = AdvancedDropdownUtil.GetSelected(curValue, Array.Empty<SelectStack>(), dropdownListValueUnique);
            #endregion

            return new AdvancedDropdownMetaInfo
            {
                Error = "",
                MemberInfo = dropdownMemberInfo,
                CurDisplay = display,
                CurValues = new[]{curValue},
                DropdownListValue = dropdownListValueUnique,
                SelectStacks = curSelected,
            };
        }

        public static void GetMetaInfoAsync(Util.ITicker ticker, Action<AdvancedDropdownMetaInfo> callback,
            SerializedProperty property, IPathedDropdownAttribute pathedDropdown, MemberInfo field,
            object parentObj, bool isImGui, EObsolete eObsolete = EObsolete.Remove, IReadOnlyList<object> overrideParams=null)
        {
            string funcName = pathedDropdown.FuncName;

            // ReSharper disable once ConvertIfStatementToSwitchStatement
            if (pathedDropdown.PathedMode == PathedMode.Options)
            {
                Dropdown<object> optionsDropdown = new Dropdown<object>(isImGui? "Pick an Option": "");
                foreach (object value in pathedDropdown.Options)
                {
                    optionsDropdown.Add(RuntimeUtil.IsNull(value)? "[Null]": value.ToString(), value);
                }

                callback.Invoke(GetMetaInfoWithDropdown(optionsDropdown, property, pathedDropdown, field, parentObj));
                return;
            }

            if (pathedDropdown.PathedMode == PathedMode.Tuples)
            {
                Dropdown<object> tuplesDropdown = new Dropdown<object>(isImGui? "Pick an Option": "");
                foreach ((string path, object value) in pathedDropdown.Tuples)
                {
                    tuplesDropdown.Add(path, value);
                }

                callback.Invoke(GetMetaInfoWithDropdown(tuplesDropdown, property, pathedDropdown, field, parentObj));
                return;
            }

            if (funcName is null)
            {
                Type memberInfoType = field is FieldInfo fInfo
                    ? fInfo.FieldType
                    : ((PropertyInfo)field).PropertyType;

                Type elementType = SerializedUtils.IsArrayOrDirectlyInsideArray(property)
                    ? ReflectUtils.GetElementType(memberInfoType)
                    : memberInfoType;

                // Debug.Log(elementType);
                if (elementType == typeof(bool))
                {
                    Dropdown<object> boolDropdown = new Dropdown<object>(isImGui? "Pick an Enum": "")
                    {
                        {"True", true },
                        {"False", false },
                    };

                    callback.Invoke(GetMetaInfoWithDropdown(boolDropdown, property, pathedDropdown, field, parentObj));
                    return;
                }

                if(elementType.IsEnum)
                {
                    Dropdown<object> enumDropdown = new Dropdown<object>(isImGui? "Pick an Enum": "");
                    foreach ((object enumValue, string enumLabel, string enumRichLabel, bool obsolete) in
                             Util.GetEnumValues(elementType))
                    {
                        if (obsolete && eObsolete == EObsolete.Remove)
                        {
                            continue;
                        }

                        // Debug.Log($"enum={enumLabel}, rich={enumRichLabel}");
                        HashSet<string> extraSearches = enumRichLabel == enumLabel
                            ? new HashSet<string>
                            {
                                enumValue.ToString(),
                            }
                            : new HashSet<string>();
                        bool disabled = obsolete && eObsolete == EObsolete.Disable;
                        Dropdown<object> enumValueDropdown;
                        if (pathedDropdown.slashAsSub)
                        {
                            enumValueDropdown = enumDropdown.Add(enumRichLabel ?? enumLabel, enumValue, disabled,
                                extraSearches: extraSearches);
                        }
                        else
                        {
                            enumValueDropdown = new Dropdown<object>(enumRichLabel ?? enumLabel, enumValue, disabled)
                            {
                                ExtraSearches = extraSearches,
                            };
                            enumDropdown.Add(enumValueDropdown);
                        }
                        enumValueDropdown.obsolete = obsolete;
                    }

                    callback.Invoke(GetMetaInfoWithDropdown(enumDropdown, property, pathedDropdown, field,
                        parentObj));
                    return;
                }

                Dropdown<object> staticDropdown = new Dropdown<object>(isImGui? $"Pick a {elementType.Name}": "");

                Dictionary<object, List<string>> valueToNames = new Dictionary<object, List<string>>();

                // Get static fields
                FieldInfo[] staticFields = elementType.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                foreach (FieldInfo eachField in staticFields)
                {
                    object value = eachField.GetValue(null);
                    // ReSharper disable once InvertIf
                    if (value != null && elementType.IsAssignableFrom(value.GetType()))
                    {
                        if (!valueToNames.TryGetValue(value, out List<string> names))
                        {
                            valueToNames[value] = names = new List<string>();
                        }
                        names.Add(eachField.Name);
                    }
                }

                // Get static properties
                PropertyInfo[] staticProperties = elementType.GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                foreach (PropertyInfo eachProp in staticProperties)
                {
                    object value = eachProp.GetValue(null);
                    if (elementType.IsAssignableFrom(value.GetType()))
                    {
                        if (!valueToNames.TryGetValue(value, out List<string> names))
                        {
                            valueToNames[value] = names = new List<string>();
                        }
                        names.Add(eachProp.Name);
                    }
                }

                // ReSharper disable once UseDeconstruction
                foreach (KeyValuePair<object, List<string>> kv in valueToNames)
                {
                    object value = kv.Key;
                    List<string> names = kv.Value;
                    names.Sort();
                    string displayName;
                    if (isImGui)
                    {
                        displayName = names[0] + (names.Count <= 1? "": $" ({string.Join(",", names.Skip(1))})");
                    }
                    else
                    {
                        displayName = names[0] + (names.Count <= 1? "": $" <color=#808080ff>({string.Join(",", names.Skip(1))})</color>");
                    }

                    staticDropdown.Add(new Dropdown<object>(displayName, value));
                }

                callback.Invoke(GetMetaInfoWithDropdown(staticDropdown, property, pathedDropdown, field, parentObj));
                return;
                // error = $"{property.displayName}({elementType}) is not a enum";
            }

            (string getOfError, MemberInfo dropdownMemberInfo, object obj) =
                Util.GetOf<object>(funcName, null, property, field, parentObj, overrideParams);
            if (getOfError != "")
            {
                callback.Invoke(new AdvancedDropdownMetaInfo
                {
                    Error = getOfError,
                    MemberInfo = dropdownMemberInfo,
                    CurDisplay = "[Error]",
                    CurValues = Array.Empty<object>(),
                    DropdownListValue = null,
                    SelectStacks = Array.Empty<SelectStack>(),
                });
                return;
            }

            if (RuntimeUtil.IsNull(obj))
            {
                callback.Invoke(new AdvancedDropdownMetaInfo
                {
                    Error = $"value from {funcName} is null",
                    MemberInfo = dropdownMemberInfo,
                    CurDisplay = "[Error]",
                    CurValues = Array.Empty<object>(),
                    DropdownListValue = null,
                    SelectStacks = Array.Empty<SelectStack>(),
                });
                return;
            }

            string propPath = property.propertyPath;
            UnityEngine.Object[] targetObjects = property.serializedObject.targetObjects;

            if (obj is Task dropdownTask)
            {
                Type returnType = Waiter.GetTaskReturnType(dropdownTask.GetType());
                if (returnType == null)
                {
                    callback.Invoke(new AdvancedDropdownMetaInfo
                    {
                        MemberInfo = dropdownMemberInfo,
                        Error =
                            $"Unsupported type {dropdownTask.GetType()}, requires Task<Dropdown<T>> type for task",
                    });
                    return;
                }

                Debug.Assert(ticker != null);
                Waiter waiter = new Waiter(dropdownTask, returnType);
                ticker.StartTrack(waiter, taskResult =>
                    {
                        if (taskResult is IDropdown dropdown)
                        {
                            SerializedObject serObj = null;
                            if (!SerializedUtils.IsOk(property))
                            {
                                // https://github.com/TylerTemp/SaintsField/issues/367
                                // Also happens in async...
                                UnityEngine.Object[] inspecting = targetObjects
                                    .Where(each => each != null).ToArray();
                                if (inspecting.Length == 0)
                                {
#if SAINTSFIELD_DEBUG
                                    Debug.Log("No inspecting");
#endif
                                    return;
                                }

                                serObj = new SerializedObject(inspecting);
                                property = serObj.FindProperty(propPath);
                            }
                            callback.Invoke(GetMetaInfoWithDropdown(dropdown, property, pathedDropdown, field, parentObj, dropdownMemberInfo));
                            serObj?.Dispose();
                        }
                        else
                        {
                            callback.Invoke(new AdvancedDropdownMetaInfo
                            {
                                MemberInfo = dropdownMemberInfo,
                                Error = $"Return value {taskResult} is not a Dropdown<T> type",
                                CurDisplay = "[Error]",
                                CurValues = Array.Empty<object>(),
                                DropdownListValue = null,
                                SelectStacks = Array.Empty<SelectStack>(),
                            });
                        }
                    });
                return;
            }

#if UNITY_6000_0_OR_NEWER
            {
                if (obj is Awaitable)
                {
                    callback.Invoke(new AdvancedDropdownMetaInfo
                    {
                        MemberInfo = dropdownMemberInfo,
                        Error = $"Awaitable is not supported, please use Awaitable<Dropdown<T>>",
                        CurDisplay = "[Error]",
                        CurValues = Array.Empty<object>(),
                        DropdownListValue = null,
                        SelectStacks = Array.Empty<SelectStack>(),
                    });
                    return;
                }

                bool returnIsAwaitable = false;
                Type returnAwaitableValueType = null;

                foreach (Type genBaseType in ReflectUtils.GetGenBaseTypes(obj.GetType()))
                {
                    if (genBaseType.GetGenericTypeDefinition() == typeof(Awaitable<>))
                    {
                        returnIsAwaitable = true;
                        returnAwaitableValueType = genBaseType.GetGenericArguments()[0];
                    }
                }

                if (returnIsAwaitable)
                {
                    if (!typeof(IDropdown).IsAssignableFrom(returnAwaitableValueType))
                    {
                        callback.Invoke(new AdvancedDropdownMetaInfo
                        {
                            MemberInfo = dropdownMemberInfo,
                            Error = $"Awaitable<{returnAwaitableValueType.FullName}> is not supported, please use UniTask<Dropdown<T>>",
                            CurDisplay = "[Error]",
                            CurValues = Array.Empty<object>(),
                            DropdownListValue = null,
                            SelectStacks = Array.Empty<SelectStack>(),
                        });
                        return;
                    }

                    Debug.Assert(ticker != null);
                    Waiter waiter = Waiter.AwaitableT(obj, returnAwaitableValueType);
                    ticker.StartTrack(waiter, taskResult =>
                    {
                        if (taskResult is IDropdown dropdown)
                        {
                            SerializedObject serObj = null;
                            if (!SerializedUtils.IsOk(property))
                            {
                                // https://github.com/TylerTemp/SaintsField/issues/367
                                // Also happens in async...
                                UnityEngine.Object[] inspecting = targetObjects
                                    .Where(each => each != null).ToArray();
                                if (inspecting.Length == 0)
                                {
#if SAINTSFIELD_DEBUG
                                    Debug.Log("No inspecting");
#endif
                                    return;
                                }

                                serObj = new SerializedObject(inspecting);
                                property = serObj.FindProperty(propPath);
                            }
                            callback.Invoke(GetMetaInfoWithDropdown(dropdown, property, pathedDropdown, field, parentObj, dropdownMemberInfo));
                            serObj?.Dispose();
                        }
                        else
                        {
                            callback.Invoke(new AdvancedDropdownMetaInfo
                            {
                                MemberInfo = dropdownMemberInfo,
                                Error = $"Return value {taskResult} is not a Dropdown<T> type",
                                CurDisplay = "[Error]",
                                CurValues = Array.Empty<object>(),
                                DropdownListValue = null,
                                SelectStacks = Array.Empty<SelectStack>(),
                            });
                        }
                    });
                    return;
                }
            }
#endif

#if SAINTSFIELD_UNITASK && !SAINTSFIELD_UNITASK_DISABLE
            {
                bool returnIsUniTask = false;
                Type returnUniTaskValueType = null;
                foreach (Type genBaseType in ReflectUtils.GetGenBaseTypes(obj.GetType()))
                {
                    if (genBaseType.GetGenericTypeDefinition() == typeof(UniTask<>))
                    {
                        returnIsUniTask = true;
                        returnUniTaskValueType = genBaseType.GetGenericArguments()[0];
                    }
                }

                if (returnIsUniTask)
                {
                    if (!typeof(IDropdown).IsAssignableFrom(returnUniTaskValueType))
                    {
                        callback.Invoke(new AdvancedDropdownMetaInfo
                        {
                            MemberInfo = dropdownMemberInfo,
                            Error = $"UniTask<{returnUniTaskValueType.FullName}> is not supported, please use UniTask<Dropdown<T>>",
                            CurDisplay = "[Error]",
                            CurValues = Array.Empty<object>(),
                            DropdownListValue = null,
                            SelectStacks = Array.Empty<SelectStack>(),
                        });
                        return;
                    }

                    Debug.Assert(ticker != null);
                    Waiter waiter = Waiter.UniTaskWithValue(obj, returnUniTaskValueType);
                    ticker.StartTrack(waiter, taskResult =>
                    {
                        if (taskResult is IDropdown dropdown)
                        {
                            SerializedObject serObj = null;
                            if (!SerializedUtils.IsOk(property))
                            {
                                // https://github.com/TylerTemp/SaintsField/issues/367
                                // Also happens in async...
                                UnityEngine.Object[] inspecting = targetObjects
                                    .Where(each => each != null).ToArray();
                                if (inspecting.Length == 0)
                                {
#if SAINTSFIELD_DEBUG
                                    Debug.Log("No inspecting");
#endif
                                    return;
                                }

                                serObj = new SerializedObject(inspecting);
                                property = serObj.FindProperty(propPath);
                            }
                            callback.Invoke(GetMetaInfoWithDropdown(dropdown, property, pathedDropdown, field, parentObj, dropdownMemberInfo));
                            serObj?.Dispose();
                        }
                        else
                        {
                            callback.Invoke(new AdvancedDropdownMetaInfo
                            {
                                MemberInfo = dropdownMemberInfo,
                                Error = $"Return value {taskResult} is not a Dropdown<T> type",
                                CurDisplay = "[Error]",
                                CurValues = Array.Empty<object>(),
                                DropdownListValue = null,
                                SelectStacks = Array.Empty<SelectStack>(),
                            });
                        }
                    });
                    return;
                }
            }
#endif

            if (obj is IDropdown getOfDropdownListValue)
            {
                getOfDropdownListValue.SelfCompact();
                callback.Invoke(GetMetaInfoWithDropdown(getOfDropdownListValue, property, pathedDropdown, field, parentObj, dropdownMemberInfo));
                return;
            }

            if (obj is IMenuDropdown md)
            {
                Debug.LogWarning($"{obj.GetType()} is deprecated. Use `Dropdown<>` instead");
                Dropdown<object> menuDropdown = ConvertDeprecatedMenuDropdown(md, isImGui);
                callback.Invoke(GetMetaInfoWithDropdown(menuDropdown, property, pathedDropdown, field, parentObj, dropdownMemberInfo));
                return;
            }

            if (obj is IEnumerable ieObj)
            {
                Dropdown<object> list = new Dropdown<object>(isImGui? "Pick an item": "");
                foreach (object each in ieObj)
                {
                    if (pathedDropdown.slashAsSub)
                    {
                        list.Add($"{each}", each);
                    }
                    else
                    {
                        list.Add(new Dropdown<object>($"{each}", each));
                    }
                }

                callback.Invoke(GetMetaInfoWithDropdown(list, property, pathedDropdown, field, parentObj, dropdownMemberInfo));
                return;
            }

            if (obj is IEnumerator ie)
            {
                Debug.Assert(ticker != null);
                Waiter waiter = new Waiter(ie);
                ticker.StartTrack(waiter, taskResult =>
                    {
                        if (taskResult is IDropdown dropdown)
                        {
                            SerializedObject serObj = null;
                            if (!SerializedUtils.IsOk(property))
                            {
                                // https://github.com/TylerTemp/SaintsField/issues/367
                                // Also happens in async...
                                UnityEngine.Object[] inspecting = targetObjects
                                    .Where(each => each != null).ToArray();
                                if (inspecting.Length == 0)
                                {
#if SAINTSFIELD_DEBUG
                                    Debug.Log("No inspecting");
#endif
                                    return;
                                }

                                serObj = new SerializedObject(inspecting);
                                property = serObj.FindProperty(propPath);
                            }
                            callback.Invoke(GetMetaInfoWithDropdown(dropdown, property, pathedDropdown, field, parentObj, dropdownMemberInfo));
                            serObj?.Dispose();
                        }
                        else
                        {
                            callback.Invoke(new AdvancedDropdownMetaInfo
                            {
                                MemberInfo = dropdownMemberInfo,
                                Error = $"Return value {taskResult} is not a Dropdown<T> type",
                                CurDisplay = "[Error]",
                                CurValues = Array.Empty<object>(),
                                DropdownListValue = null,
                                SelectStacks = Array.Empty<SelectStack>(),
                            });
                        }
                    });
                return;
            }

            callback.Invoke(new AdvancedDropdownMetaInfo
            {
                MemberInfo = dropdownMemberInfo,
                Error = $"{funcName} return value is not a AdvancedDropdownList",
                CurDisplay = "[Error]",
                CurValues = Array.Empty<object>(),
                DropdownListValue = null,
                SelectStacks = Array.Empty<SelectStack>(),
            });
        }

        private static (string error, IDropdown dropdownList) GetUniqueList(IDropdown dropdownListValue, EUnique eUnique, object curValue, SerializedProperty property, MemberInfo info, object parent)
        {
            if(eUnique == EUnique.None)
            {
                return ("", dropdownListValue);
            }

            int arrayIndex = SerializedUtils.PropertyPathIndex(property.propertyPath);
            if (arrayIndex == -1)
            {
                return ("", dropdownListValue);
            }

            (SerializedProperty arrProp, int _, string error) = Util.GetArrayProperty(property, info, parent);
            if (error != "")
            {
                return (error, null);
            }

            List<object> existsValues = new List<object>();

            foreach (SerializedProperty element in Enumerable.Range(0, arrProp.arraySize).Where(index => index != arrayIndex).Select(arrProp.GetArrayElementAtIndex))
            {
                (string otherError, int _, object otherValue) = Util.GetValue(element, info, parent);
                if (otherError != "")
                {
                    return (otherError, null);
                }

                if (otherValue is IWrapProp wrapProp)
                {
                    otherValue = Util.GetWrapValue(wrapProp);
                }

                existsValues.Add(otherValue);
            }

            // if (eUnique == EUnique.Remove)
            // {
            //     existsValues.Remove(curValue);
            // }

            return ("", ReWrapUniqueList(dropdownListValue, eUnique, existsValues, true, curValue));
        }

        public static (string error, IDropdown dropdownList) GetUniqueListForArray(
            IDropdown dropdownListValue, EUnique eUnique, SerializedProperty arrayProperty, MemberInfo info,
            object parent)
        {
            if (eUnique == EUnique.None)
            {
                return ("", dropdownListValue);
            }

            if (!arrayProperty.isArray)
            {
                return ($"{arrayProperty.propertyPath} is not an array or list", null);
            }

            List<object> existsValues = new List<object>();
            for (int index = 0; index < arrayProperty.arraySize; index++)
            {
                SerializedProperty element = arrayProperty.GetArrayElementAtIndex(index);
                (string elementError, int _, object elementValue) = Util.GetValue(element, info, parent);
                if (elementError != "")
                {
                    return (elementError, null);
                }

                if (elementValue is IWrapProp wrapProp)
                {
                    elementValue = Util.GetWrapValue(wrapProp);
                }

                existsValues.Add(elementValue);
            }

            return ("", ReWrapUniqueList(dropdownListValue, eUnique, existsValues, false, null));
        }

        public static AdvancedDropdownMetaInfo GetMetaInfoShowInInspector(Type elementType,
            IPathedDropdownAttribute advancedDropdownAttribute, object v, object parentObj, bool isImGui,
            bool flat=false, EObsolete eObsolete = EObsolete.Remove)
        {
            string funcName = advancedDropdownAttribute.FuncName;

            string error;
            IDropdown dropdownListValue = null;
            // ReSharper disable once ConvertIfStatementToSwitchStatement
            if (advancedDropdownAttribute.PathedMode == PathedMode.Options)
            {
                Dropdown<object> optionsDropdown = new Dropdown<object>(isImGui? "Pick an Option": "");
                foreach (object value in advancedDropdownAttribute.Options)
                {
                    optionsDropdown.Add(RuntimeUtil.IsNull(value)? "[Null]": value.ToString(), value);
                }

                error = "";
                dropdownListValue = optionsDropdown;
            }
            else if (advancedDropdownAttribute.PathedMode == PathedMode.Tuples)
            {
                Dropdown<object> tuplesDropdown = new Dropdown<object>(isImGui? "Pick an Option": "");
                foreach ((string path, object value) in advancedDropdownAttribute.Tuples)
                {
                    tuplesDropdown.Add(path, value);
                }

                error = "";
                dropdownListValue = tuplesDropdown;
            }
            else if (funcName is null)
            {
                if (elementType == typeof(bool))
                {
                    Dropdown<object> boolDropdown = new Dropdown<object>(isImGui? "Pick an Enum": "")
                    {
                        {"True", true },
                        {"False", false },
                    };

                    error = "";
                    dropdownListValue = boolDropdown;
                }
                else if(elementType.IsEnum)
                {
                    Dropdown<object> enumDropdown = new Dropdown<object>(isImGui? "Pick an Enum": "");
                    foreach ((object enumValue, string enumLabel, string enumRichLabel, bool obsolete) in Util.GetEnumValues(elementType))
                    {
                        if (obsolete && eObsolete == EObsolete.Remove)
                        {
                            continue;
                        }

                        Dropdown<object> enumValueDropdown;
                        if (flat)
                        {
                            bool disabled = obsolete && eObsolete == EObsolete.Disable;
                            enumValueDropdown = new Dropdown<object>(enumRichLabel ?? enumLabel, enumValue, disabled);
                            enumDropdown.Add(enumValueDropdown);
                        }
                        else {
                            enumValueDropdown = enumDropdown.Add(enumRichLabel ?? enumLabel, enumValue,
                                obsolete && eObsolete == EObsolete.Disable);
                        }
                        enumValueDropdown.obsolete = obsolete;
                    }

                    error = "";
                    dropdownListValue = enumDropdown;
                }
                else
                {
                    Dropdown<object> staticDropdown = new Dropdown<object>(isImGui? $"Pick a {elementType.Name}": "");

                    Dictionary<object, List<string>> valueToNames = new Dictionary<object, List<string>>();

                    // Get static fields
                    FieldInfo[] staticFields = elementType.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                    foreach (FieldInfo eachField in staticFields)
                    {
                        object value = eachField.GetValue(null);
                        // ReSharper disable once InvertIf
                        if (value != null && elementType.IsAssignableFrom(value.GetType()))
                        {
                            if (!valueToNames.TryGetValue(value, out List<string> names))
                            {
                                valueToNames[value] = names = new List<string>();
                            }
                            names.Add(eachField.Name);
                        }
                    }

                    // Get static properties
                    PropertyInfo[] staticProperties = elementType.GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                    foreach (PropertyInfo eachProp in staticProperties)
                    {
                        object value = eachProp.GetValue(null);
                        if (elementType.IsAssignableFrom(value.GetType()))
                        {
                            if (!valueToNames.TryGetValue(value, out List<string> names))
                            {
                                valueToNames[value] = names = new List<string>();
                            }
                            names.Add(eachProp.Name);
                        }
                    }

                    // ReSharper disable once UseDeconstruction
                    foreach (KeyValuePair<object, List<string>> kv in valueToNames)
                    {
                        object value = kv.Key;
                        List<string> names = kv.Value;
                        names.Sort();
                        string displayName;
                        if (isImGui)
                        {
                            displayName = names[0] + (names.Count <= 1? "": $" ({string.Join(",", names.Skip(1))})");
                        }
                        else
                        {
                            displayName = names[0] + (names.Count <= 1? "": $" <color=#808080ff>({string.Join(",", names.Skip(1))})</color>");
                        }

                        staticDropdown.Add(new Dropdown<object>(displayName, value));
                    }

                    error = "";
                    dropdownListValue = staticDropdown;
                    // error = $"{property.displayName}({elementType}) is not a enum";
                }
            }
            else
            {
                (object obj, string getOfError) = GetCallbackForShowInInspector(funcName, v, parentObj);
                    // Util.GetOf<object>(funcName, null, property, field, parentObj);
                error = getOfError;
                if (obj is IDropdown getOfDropdownListValue)
                {
                    getOfDropdownListValue.SelfCompact();
                    dropdownListValue = getOfDropdownListValue;
                }
                else if (obj is IMenuDropdown md)
                {
                    Debug.LogWarning($"{obj.GetType()} is deprecated. Use `Dropdown<>` instead");
                    dropdownListValue = ConvertDeprecatedMenuDropdown(md, isImGui);
                }
                else if (obj is IEnumerable ieObj)
                {
                    Dropdown<object> list = new Dropdown<object>(isImGui? "Pick an item": "");
                    foreach (object each in ieObj)
                    {
                        if (flat)
                        {
                            list.Add(new Dropdown<object>($"{each}", each));
                        }
                        else
                        {
                            list.Add($"{each}", each);
                        }
                    }

                    dropdownListValue = list;
                }
                else
                {
                    error = $"{funcName} return value is not a Dropdown<T>";
                }
            }
            if(dropdownListValue == null || error != "")
            {
                return new AdvancedDropdownMetaInfo
                {
                    Error = error == ""? $"dropdownList is null from `{funcName}` on target `{parentObj}`": error,
                    CurDisplay = "[Error]",
                    CurValues = Array.Empty<object>(),
                    DropdownListValue = null,
                    SelectStacks = Array.Empty<SelectStack>(),
                };
            }

            #region Get Cur Value

            // process the unique options
            // This won't work for ShowInInspector because we can not find siblings
            // (string uniqueError, IDropdown dropdownListValueUnique) =
            //     GetUniqueListShowInInspector(dropdownListValue, advancedDropdownAttribute.EUnique, curValue, field, parentObj);
            //
            // if (uniqueError != "")
            // {
            //     return new AdvancedDropdownMetaInfo
            //     {
            //         Error = uniqueError,
            //         CurDisplay = "[Error]",
            //         CurValues = Array.Empty<object>(),
            //         DropdownListValue = null,
            //         SelectStacks = Array.Empty<SelectStack>(),
            //     };
            // }

            // string curDisplay = "";
            (IReadOnlyList<SelectStack> curSelected, string display) = AdvancedDropdownUtil.GetSelected(v, Array.Empty<SelectStack>(), dropdownListValue);
            #endregion

            return new AdvancedDropdownMetaInfo
            {
                Error = "",
                // FieldInfo = field,
                CurDisplay = display,
                CurValues = new[] { v },
                DropdownListValue = dropdownListValue,
                SelectStacks = curSelected,
            };
        }



        private static (object getValue, string getError) GetCallbackForShowInInspector(string callback, object curValue, object target)
        {
            foreach (Type type in ReflectUtils.GetSelfAndBaseTypesFromInstance(target))
            {
                (ReflectUtils.GetPropType getPropType, object fieldOrMethodInfo) = ReflectUtils.GetProp(type, callback);

                switch (getPropType)
                {
                    case ReflectUtils.GetPropType.NotFound:
                        continue;

                    case ReflectUtils.GetPropType.Property:
                    {
                        object genResult = ((PropertyInfo)fieldOrMethodInfo).GetValue(target);
                        if(genResult != null)
                        {
                            return (genResult, "");
                        }
                    }
                        break;
                    case ReflectUtils.GetPropType.Field:
                    {
                        FieldInfo fInfo = (FieldInfo)fieldOrMethodInfo;
                        object genResult = fInfo.GetValue(target);
                        if(genResult != null)
                        {
                            return (genResult, "");
                        }
                        // Debug.Log($"{fInfo}/{fInfo.Name}, target={target} genResult={genResult}");
                    }
                        break;
                    case ReflectUtils.GetPropType.Method:
                    {
                        MethodInfo methodInfo = (MethodInfo)fieldOrMethodInfo;

                        (string error, object[] passParams) = ReflectUtils.MethodParamsFill(methodInfo.GetParameters(), new[]
                        {
                            curValue,
                        });

                        if (error != "")
                        {
                            continue;
                        }


                        object genResult;
                        try
                        {
                            genResult = methodInfo.Invoke(target, passParams);
                        }
                        catch (TargetInvocationException e)
                        {
                            return (e.InnerException?.Message ?? e.Message, null);
                        }
                        catch (Exception e)
                        {
                            return (e.Message, null);
                        }

                        if (genResult != null)
                        {
                            return (genResult, "");
                        }

                        break;
                    }
                    default:
                        throw new ArgumentOutOfRangeException(nameof(getPropType), getPropType, null);
                }
            }

            return ($"Target `{callback}` not found", null);
        }

        private static Dropdown<object> ReWrapUniqueList(IDropdown dropdownListValue, EUnique eUnique,
            IReadOnlyList<object> existsValues, bool preserveCurrentValue, object curValue)
        {
            Dropdown<object> dropdownList = new Dropdown<object>(dropdownListValue.displayName,
                dropdownListValue.disabled, dropdownListValue.icon)
            {
                obsolete = dropdownListValue.obsolete,
            };
            IReadOnlyList<Dropdown<object>> children = ReWrapUniqueChildren(dropdownListValue.children, eUnique,
                existsValues, preserveCurrentValue, curValue);
            dropdownList.SetChildren(children.ToList());
            return dropdownList;
        }

        private static IReadOnlyList<Dropdown<object>> ReWrapUniqueChildren(IReadOnlyList<IDropdown> children,
            EUnique eUnique, IReadOnlyList<object> existsValues, bool preserveCurrentValue, object curValue)
        {
            List<Dropdown<object>> newChildren = new List<Dropdown<object>>();
            foreach (IDropdown originChild in children)
            {
                if (originChild.isSeparator)
                {
                    newChildren.Add(Dropdown<object>.Separator());
                }
                else if (originChild.ChildCount() > 0)  // has sub child
                {
                    IReadOnlyList<Dropdown<object>> subChildren = ReWrapUniqueChildren(originChild.children, eUnique,
                        existsValues, preserveCurrentValue, curValue);
                    if (subChildren.Any(each => !each.isSeparator))
                    {
                        bool isDisabled = originChild.disabled ||
                                          subChildren.All(each => each.isSeparator || each.disabled);
                        Dropdown<object> newChild = new Dropdown<object>(originChild.displayName, isDisabled,
                            originChild.icon)
                        {
                            obsolete = originChild.obsolete,
                        };
                        newChild.SetChildren(subChildren.ToList());
                        newChildren.Add(newChild);
                    }
                }
                else
                {
                    object childValue = originChild.value;
                    bool exists = existsValues.Any(each => Util.GetIsEqual(each, childValue));
                    if (!exists)
                    {
                        newChildren.Add(new Dropdown<object>(
                            originChild.displayName,
                            originChild.value,
                            originChild.disabled,
                            originChild.icon,
                            originChild.color,
                            originChild.isSeparator)
                        {
                            obsolete = originChild.obsolete,
                        });
                    }
                    else if (eUnique == EUnique.Disable)
                    {
                        newChildren.Add(new Dropdown<object>(
                            originChild.displayName,
                            originChild.value,
                            true,
                            originChild.icon,
                            originChild.color,
                            originChild.isSeparator)
                        {
                            obsolete = originChild.obsolete,
                        });
                    }
                    else if (eUnique == EUnique.Remove)
                    {
                        if (preserveCurrentValue && Util.GetIsEqual(originChild.value, curValue))
                        {
                            newChildren.Add(new Dropdown<object>(
                                originChild.displayName,
                                originChild.value,
                                true,
                                originChild.icon,
                                originChild.color,
                                originChild.isSeparator)
                            {
                                obsolete = originChild.obsolete,
                            });
                        }
                    }
                }
            }

            if (newChildren.All(each => each.isSeparator))
            {
                newChildren.Clear();
            }

            return newChildren;
        }

        private static Dropdown<object> ConvertDeprecatedMenuDropdown(IMenuDropdown menuDropdown, bool isImGui)
        {
            Dropdown<object> dropdown = new Dropdown<object>(isImGui ? "Pick an item" : "");
            foreach ((string displayName, object value, bool disabled, bool isSeparator) in menuDropdown)
            {
                if (isSeparator)
                {
                    dropdown.Add(displayName ?? "");
                }
                else
                {
                    dropdown.Add(displayName ?? "", value, disabled);
                }
            }

            return dropdown;
        }

        public static string GetMetaStackDisplay(AdvancedDropdownMetaInfo metaInfo)
        {
            return metaInfo.SelectStacks.Count == 0
                ? "-"
                : string.Join("/", metaInfo.SelectStacks.Skip(1).Select(each => each.Display).Append(metaInfo.CurDisplay));
        }


        // private static IEnumerable<(IReadOnlyList<string> stackDisplays, string display, string icon, bool disabled, object value)> FlattenChild(IReadOnlyList<string> stackDisplays, IEnumerable<IDropdown> children)
        private static IEnumerable<FlattenInfo> FlattenChild(IReadOnlyList<string> stackDisplays, IEnumerable<IDropdown> children)
        {
            foreach (IDropdown child in children)
            {
                if (child.ChildCount() > 0)
                {
                    // List<(string, object, List<object>, bool, string, bool)> grandChildren = child.Item3.Cast<(string, object, List<object>, bool, string, bool)>().ToList();
                    foreach (FlattenInfo grandChild in FlattenChild(Prefix(stackDisplays, child.displayName), child.children.Where(each => !each.isSeparator)))
                    {
                        yield return grandChild;
                    }
                }
                else
                {
                    yield return new FlattenInfo(
                        Prefix(stackDisplays, child.displayName),
                        child.displayName,
                        child.icon,
                        child.color,
                        child.disabled,
                        child.value,
                        child.ExtraSearches);
                }
            }
        }

        public readonly struct FlattenInfo
        {
            public readonly IReadOnlyList<string> stackDisplays;
            public readonly string display;
            public readonly string icon;
            public readonly Color? color;
            public readonly bool disabled;
            public readonly object value;
            public readonly ICollection<string> extraSearches;

            public FlattenInfo(IReadOnlyList<string> stackDisplays, string display, string icon, Color? color, bool disabled, object value, ICollection<string> extraSearches)
            {
                this.stackDisplays = stackDisplays;
                this.display = display;
                this.icon = icon;
                this.color = color;
                this.disabled = disabled;
                this.value = value;
                this.extraSearches = extraSearches;
            }
        }

        // public static IEnumerable<(IReadOnlyList<string> stackDisplays, string display, string icon, bool disabled, object value)> Flatten(IDropdown roots)
        public static IEnumerable<FlattenInfo> Flatten(IDropdown roots)
        {
            foreach (IDropdown root in roots)
            {
                if (root.ChildCount() > 0)
                {
                    // IDropdown children = root.Item3.Cast<(string, object, List<object>, bool, string, bool)>().ToList();
                    foreach (FlattenInfo child in FlattenChild(new[]{root.displayName}, root.children.Where(each => !each.isSeparator)))
                    {
                        yield return child;
                    }
                }
                else
                {
                    yield return new FlattenInfo(
                        new []{root.displayName},
                        root.displayName,
                        root.icon,
                        root.color,
                        root.disabled,
                        root.value,
                        root.ExtraSearches);
                }
            }
        }

        private static IReadOnlyList<string> Prefix(IReadOnlyList<string> stackDisplays, string value)
        {
            return stackDisplays == null ? new[] { value } : stackDisplays.Append(value).ToArray();
        }

    }
}
