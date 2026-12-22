#if UNITY_2021_3_OR_NEWER
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Core;
using SaintsField.Editor.Drawers.AdvancedDropdownDrawer;
using SaintsField.Editor.Utils;
using SaintsField.Events;
using UnityEditor;

namespace SaintsField.Editor.Drawers.SaintsEventBaseTypeDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.ValuePriority)]
#endif
    [CustomPropertyDrawer(typeof(PersistentCall), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class PersistentCallDrawer: SaintsPropertyDrawer
    {

        private readonly struct TypeDropdownInfo: IEquatable<TypeDropdownInfo>
        {
            public readonly string DropPath;
            public readonly Type Type;
            public readonly UnityEngine.Object ObjectRef;

            public TypeDropdownInfo(string dropPath, Type type, UnityEngine.Object objectRef)
            {
                DropPath = dropPath;
                Type = type;
                ObjectRef = objectRef;
            }

            public bool Equals(TypeDropdownInfo other)
            {
                return Type == other.Type;
            }

            public override bool Equals(object obj)
            {
                return obj is TypeDropdownInfo other && Equals(other);
            }

            public override int GetHashCode()
            {
                return Type != null ? Type.GetHashCode() : 0;
            }
        }

        private readonly struct TypeDropdownGroup
        {
            public readonly string GroupName;
            public readonly IReadOnlyList<TypeDropdownInfo> Types;

            public TypeDropdownGroup(string groupName, IReadOnlyList<TypeDropdownInfo> types)
            {
                GroupName = groupName;
                Types = types;
            }
        }

        private readonly struct MethodSelect: IEquatable<MethodSelect>
        {
            public readonly Type Type;
            public readonly MethodInfo MethodInfo;

            public MethodSelect(Type type, MethodInfo methodInfo)
            {
                Type = type;
                MethodInfo = methodInfo;
            }

            public bool Equals(MethodSelect other)
            {
                return Equals(MethodInfo, other.MethodInfo);
            }

            public override bool Equals(object obj)
            {
                return obj is MethodSelect other && Equals(other);
            }

            public override int GetHashCode()
            {
                return Util.CombineHashCode(Type, MethodInfo);
            }
        }


        private static string PropNameCallState() => nameof(PersistentCall.callState);
        // private const string PropNameIsStatic = "_isStatic";
        // private const string PropNameTarget = "_target";
        // private const string PropNameTypeNameAndAssmble = "_staticType._typeNameAndAssembly";
        private const string SubPropNameTypeNameAndAssmble = "._typeNameAndAssembly";
        // private const string PropMethodName = "_methodName";
        // private const string PropNamePersistentArguments = "_persistentArguments";
        // private const string PropNamePersistentArgumentsTypeReferenceNameAndAssmbly = nameof(PersistentArgument.typeReference) + "._typeNameAndAssembly";
        // private const string PropNameReturnTypeNameAndAssmbly = "_returnType._typeNameAndAssembly";
        // private const string PropNamePersistentArgumentIsOptional = nameof(PersistentArgument.isOptional);
        // private const string PropNamePersistentArgumentNameAndAssmbly = nameof(PersistentArgument.typeReference) + "._typeNameAndAssembly";

        private static AdvancedDropdownMetaInfo GetTypeDropdownMeta(Type curType, List<TypeDropdownGroup> typeDropdownGroups)
        {
            AdvancedDropdownList<TypeDropdownInfo> dropdownListValue = new AdvancedDropdownList<TypeDropdownInfo>
            {
                { "[Null]", default },
            };

            TypeDropdownInfo curSelected = default;
            bool hasSelected = false;

            foreach (TypeDropdownGroup typeDropdownGroup in typeDropdownGroups)
            {
                if(!string.IsNullOrEmpty(typeDropdownGroup.GroupName))
                {
                    dropdownListValue.AddSeparator();
                    dropdownListValue.Add(typeDropdownGroup.GroupName, default, true);
                    dropdownListValue.AddSeparator();
                }

                foreach (TypeDropdownInfo typeDropdownInfo in typeDropdownGroup.Types)
                {
                    dropdownListValue.Add(typeDropdownInfo.DropPath, typeDropdownInfo);

                    if (typeDropdownInfo.Type == curType)
                    {
                        curSelected = typeDropdownInfo;
                        hasSelected = true;
                    }
                }
            }

            return new AdvancedDropdownMetaInfo
            {
                Error = "",
                // FieldInfo = field,
                CurDisplay = "",
                CurValues = hasSelected? new object[]{curSelected} :new object[]{},
                DropdownListValue = dropdownListValue,
                SelectStacks = new AdvancedDropdownAttributeDrawer.SelectStack[]
                {

                },
            };
        }

        private static AdvancedDropdownMetaInfo GetMethodDropdownMeta(MethodSelect curMethod,
            IEnumerable<MethodSelect> methodInfos)
        {
            AdvancedDropdownList<MethodSelect> dropdownListValue = new AdvancedDropdownList<MethodSelect>
            {
                { "[Null]", default },
            };

            // Type preType = null;

            foreach (MethodSelect methodSelect in methodInfos)
            {
                // if (methodSelect.Type != preType)
                // {
                //     preType = methodSelect.Type;
                //     // dropdownListValue.AddSeparator();
                //     string typeName = methodSelect.Type.Name;
                //     string typeNamespace = methodSelect.Type.Namespace;
                //     string typeShort = TypeReference.GetShortAssemblyName(methodSelect.Type.Assembly);
                //     string typePath = isImGui
                //         ? $"{typeName}.{typeNamespace}({typeShort})"
                //         : $"{typeShort}/{typeNamespace}/{typeName}";
                //     dropdownListValue.Add(typePath, default, true);
                //     // dropdownListValue.AddSeparator();
                // }
                string typeName = methodSelect.Type.Name;
                string typeNamespace = methodSelect.Type.Namespace;
                string typeShort = TypeReference.GetShortAssemblyName(methodSelect.Type.Assembly);
                MethodInfo methodInfo = methodSelect.MethodInfo;
                string methodPath = StringifyMethod(
                    methodInfo.Name,
                    methodInfo.GetParameters().Select(each => each.ParameterType),
                    methodInfo.ReturnType);

                string fullPath = $"{typeShort}/{typeNamespace}/{typeName}/{methodPath}";

                dropdownListValue.Add(fullPath, methodSelect);
            }

            return new AdvancedDropdownMetaInfo
            {
                Error = "",
                // FieldInfo = field,
                CurDisplay = "",
                CurValues = curMethod.MethodInfo == null? new object[]{} :new object[]{curMethod},
                DropdownListValue = dropdownListValue,
                SelectStacks = new AdvancedDropdownAttributeDrawer.SelectStack[]
                {
                },
            };
        }

        private static string StringifyMethod(string methodName, IEnumerable<Type> methodParams, Type returnType)
        {
            return $"{methodName}({string.Join(", ", methodParams.Select(SaintsEventUtils.StringifyType))}){(returnType == typeof(void)? "": $" => {SaintsEventUtils.StringifyType(returnType)}")}";
        }

        private static (bool isValidMethodInfo, IReadOnlyList<Type> paramTypes, Type returnType) GetMethodParamsType(SerializedProperty property)
        {
            SerializedProperty propPersistentArgumentsArray =
                property.FindPropertyRelative(nameof(PersistentCall.persistentArguments));
            List<Type> persistentArgumentTypes = new List<Type>();
            for (int index = 0; index < propPersistentArgumentsArray.arraySize; index++)
            {
                SerializedProperty eachPropParam = propPersistentArgumentsArray.GetArrayElementAtIndex(index);
                string typeName = eachPropParam.FindPropertyRelative(nameof(PersistentArgument.typeReference) + SubPropNameTypeNameAndAssmble).stringValue;
                if (string.IsNullOrEmpty(typeName))
                {
                    return (false, Array.Empty<Type>(), null);
                }

                Type persistentArgumentType = Type.GetType(typeName);
                if (persistentArgumentType == null)
                {
                    return (false, Array.Empty<Type>(), null);
                }

                persistentArgumentTypes.Add(persistentArgumentType);
            }

            SerializedProperty returnTypeProp = property.FindPropertyRelative(nameof(PersistentCall.returnType) + SubPropNameTypeNameAndAssmble);
            Type returnType = Type.GetType(returnTypeProp.stringValue);

            if (returnType == null)
            {
                return (false, Array.Empty<Type>(), null);
            }

            return (true, persistentArgumentTypes, returnType);
        }
    }
}
#endif
