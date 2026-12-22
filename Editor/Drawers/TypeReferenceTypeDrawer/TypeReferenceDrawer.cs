using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Core;
using SaintsField.Editor.Drawers.AdvancedDropdownDrawer;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.Drawers.TypeReferenceTypeDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.AttributePriority)]
#endif
    [CustomPropertyDrawer(typeof(TypeReference), true)]
    // [CustomPropertyDrawer(typeof(TypeReferenceAttribute), true)]
    public partial class TypeReferenceDrawer: SaintsPropertyDrawer
    {
        private const string PropNameTypeNameAndAssembly = "_typeNameAndAssembly";
        private const string PropNameMonoScriptGuid = "_monoScriptGuid";

#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static IReadOnlyList<Assembly> _allAssemblies;

#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.OnCodeUnloading]
#endif
        private static void ClearAssemblyCache()
        {
            _allAssemblies = null;
            InfoCacheIMGUI.Clear();
        }

#if !UNITY_6000_5_OR_NEWER
        [InitializeOnLoadMethod]
        private static void RegisterAssemblyCacheCleanup()
        {
            AssemblyReloadEvents.beforeAssemblyReload -= ClearAssemblyCache;
            AssemblyReloadEvents.beforeAssemblyReload += ClearAssemblyCache;
        }
#endif

        internal readonly struct TypeReferenceContext
        {
            public readonly string Error;
            public readonly SerializedProperty TypeNameAndAssemblyProp;
            public readonly SerializedProperty MonoScriptGuidProp;

            public TypeReferenceContext(string error, SerializedProperty typeNameAndAssemblyProp,
                SerializedProperty monoScriptGuidProp)
            {
                Error = error;
                TypeNameAndAssemblyProp = typeNameAndAssemblyProp;
                MonoScriptGuidProp = monoScriptGuidProp;
            }
        }

        internal static (string error, TypeReferenceContext context) GetTypeReferenceContext(
            SerializedProperty property)
        {
            SerializedProperty typeNameAndAssemblyProp =
                property.FindPropertyRelative(PropNameTypeNameAndAssembly);
            if (typeNameAndAssemblyProp == null)
            {
                string error = $"{PropNameTypeNameAndAssembly} not found in {property.propertyPath}";
                return (error, new TypeReferenceContext(error, null, null));
            }

            SerializedProperty monoScriptGuidProp = property.FindPropertyRelative(PropNameMonoScriptGuid);
            if (monoScriptGuidProp == null)
            {
                string error = $"{PropNameMonoScriptGuid} not found in {property.propertyPath}";
                return (error, new TypeReferenceContext(error, typeNameAndAssemblyProp, null));
            }

            return ("", new TypeReferenceContext("", typeNameAndAssemblyProp, monoScriptGuidProp));
        }

        public static IEnumerable<Assembly> GetAssemblyOfName(IReadOnlyList<string> names)
        {
            // ReSharper disable once ConvertIfStatementToNullCoalescingAssignment
            if (_allAssemblies == null)
            {
                _allAssemblies = Util.GetAssemblies();
            }

            foreach (Assembly assembly in _allAssemblies)
            {
                string assemblyName = assembly.GetName().Name;
                if (names.Contains(assemblyName))
                {
                    yield return assembly;
                }
            }
        }

        public static IEnumerable<Assembly> GetAssembly(TypeReferenceAttribute typeReferenceAttribute, object parent)
        {
            HashSet<Assembly> yieldAss = new HashSet<Assembly>();
            // EType.Current
            // ReSharper disable once MergeIntoPattern
            // ReSharper disable once MergeSequentialChecks
            if (typeReferenceAttribute != null && typeReferenceAttribute.OnlyAssemblies != null)
            {
                foreach (Assembly assembly in GetAssemblyOfName(typeReferenceAttribute.OnlyAssemblies))
                {
                    if (!yieldAss.Add(assembly))
                    {
                        continue;
                    }
                    string assemblyName = assembly.GetName().Name;
                    if (typeReferenceAttribute.OnlyAssemblies.Contains(assemblyName))
                    {
                        yield return assembly;
                    }
                }
                yield break;
            }

            EType eTypeFilter = typeReferenceAttribute?.EType ?? EType.Current;

            if (eTypeFilter.HasFlagFast(EType.CurrentOnly))
            {
                Assembly parentAss = parent.GetType().Assembly;
                if (yieldAss.Add(parentAss))
                {
                    yield return parentAss;
                }
            }

            if (eTypeFilter.HasFlagFast(EType.CurrentReferenced))
            {
                foreach (AssemblyName assemblyName in parent.GetType().Assembly.GetReferencedAssemblies())
                {
                    Assembly ass = Assembly.Load(assemblyName);
                    if (yieldAss.Add(ass))
                    {
                        yield return ass;
                    }
                }
            }

            EType eTypeFullSearchFilter = eTypeFilter & EType.AllAssembly;

            // ReSharper disable once InvertIf
            if (eTypeFullSearchFilter != 0)
            {
                // ReSharper disable once ConvertIfStatementToNullCoalescingAssignment
                if (_allAssemblies == null)
                {
                    _allAssemblies = Util.GetAssemblies();
                }

                foreach (Assembly assembly in _allAssemblies)
                {
                    string assemblyName = assembly.GetName().Name;
                    if (assemblyName == "mscorlib" && eTypeFullSearchFilter.HasFlagFast(EType.MsCorLib)
                        || assemblyName == "System" && eTypeFullSearchFilter.HasFlagFast(EType.System)
                        || assemblyName == "System.Core" && eTypeFullSearchFilter.HasFlagFast(EType.SystemCore)
                        || eTypeFullSearchFilter.HasFlagFast(EType.NonEssential))
                    {
                        if (yieldAss.Add(assembly))
                        {
                            yield return assembly;
                        }
                    }
                }
            }

            // ReSharper disable once InvertIf
            if (typeReferenceAttribute?.ExtraAssemblies != null)
            {
                foreach (Assembly assembly in GetAssemblyOfName(typeReferenceAttribute.ExtraAssemblies))
                {
                    if (yieldAss.Add(assembly))
                    {
                        yield return assembly;
                    }
                }
            }
        }


        public static void FillAssembliesTypes(IEnumerable<Assembly> assemblies, Dictionary<Assembly, Type[]> toFill)
        {
            foreach (Assembly assembly in assemblies)
            {
                if (!toFill.ContainsKey(assembly))
                {
                    toFill[assembly] = Util.GetAssemblyTypesSafe(assembly);
                }
            }
        }

        private static AdvancedDropdownMetaInfo GetDropdownMetaInfo(Type selected, TypeReferenceAttribute typeRefAttr, IReadOnlyList<Assembly> cachedAssemblies, IReadOnlyDictionary<Assembly, Type[]> cachedAsssembliesTypes, bool isImGui, object parent)
        {
            // ReSharper disable once MergeConditionalExpression
            EType eTypeFilter = typeRefAttr == null
                ? EType.Current
                : typeRefAttr.EType;

            AdvancedDropdownList<Type> dropdownList = new AdvancedDropdownList<Type>
            {
                {"[Null]", null},
            };

            // int count = 0;

            // ReSharper disable once ConvertIfStatementToNullCoalescingAssignment
            if (cachedAssemblies == null)
            {
                cachedAssemblies = GetAssembly(typeRefAttr, parent).ToArray();
            }

            bool allowInternal = eTypeFilter.HasFlagFast(EType.AllowInternal);

            // bool flatListRendering = !eTypeFilter.HasFlagFast(EType.GroupAssembly | EType.GroupNameSpace);

            foreach (Assembly assembly in cachedAssemblies)
            {
                Type[] types = cachedAsssembliesTypes[assembly];

                List<Type> visibleItems = new List<Type>(types.Length);
                List<Type> invisibleItems = new List<Type>(types.Length);

                foreach (Type type in types)
                {
                    if (type.IsVisible)
                    {
                        if(FilterSuperTypes(type, typeRefAttr?.SuperTypes))
                        {
                            visibleItems.Add(type);
                        }
                    }
                    else
                    {
                        if(allowInternal && FilterSuperTypes(type, typeRefAttr?.SuperTypes))
                        {
                            invisibleItems.Add(type);
                        }
                    }
                }

                // Debug.Log(visibleItems.Count > 0);
                // Debug.Log(invisibleItems.Count > 0);
                // Debug.Log((eTypeFilter & (EType.GroupAssmbly | EType.GroupNameSpace)));
                // Debug.Log((eTypeFilter & (EType.GroupAssmbly | EType.GroupNameSpace)) == 0);
                // if (flatListRendering && cachedAssemblies.Count > 1 && (visibleItems.Count > 0 || invisibleItems.Count > 0))
                // {
                //     // Debug.Log("Sep main");
                //     dropdownList.AddSeparator();
                //     dropdownList.Add(new AdvancedDropdownList<Type>(TypeReference.GetShortAssemblyName(assembly), true));
                //     dropdownList.AddSeparator();
                // }
                if (visibleItems.Count > 0 || invisibleItems.Count > 0)
                {
                    // var header = new AdvancedDropdownList<Type>(TypeReference.GetShortAssemblyName(assembly));


                    foreach (Type visibleItem in visibleItems)
                    {
                        dropdownList.Add(FormatPath(visibleItem, eTypeFilter, allowInternal, isImGui), visibleItem);
                    }
                    foreach (Type invisibleItem in invisibleItems)
                    {
                        dropdownList.Add(FormatPath(invisibleItem, eTypeFilter, allowInternal, isImGui), invisibleItem);
                    }

                    // dropdownList.Add(header);
                }

                // foreach (Type visibleItem in visibleItems)
                // {
                //     dropdownList.Add(FormatPath(visibleItem, eTypeFilter, isImGui), visibleItem);
                // }
                //
                // // if(visibleItems.Count > 0 && invisibleItems.Count > 0)
                // // {
                // //     Debug.Log("Sep visible");
                // //     dropdownList.AddSeparator();
                // // }
                //
                // foreach (Type invisibleItem in invisibleItems)
                // {
                //     dropdownList.Add(FormatPath(invisibleItem, eTypeFilter, isImGui), invisibleItem);
                // }
            }

            return new AdvancedDropdownMetaInfo
            {
                Error = "",
                CurDisplay = selected == null
                    ? "null"
                    : FormatName(selected, isImGui),
                CurValues = selected == null? Array.Empty<object>(): new []{selected},
                DropdownListValue = dropdownList,
                SelectStacks = Array.Empty<AdvancedDropdownAttributeDrawer.SelectStack>(),
            };
        }

        private static bool FilterSuperTypes(Type type, IReadOnlyList<Type> superTypes)
        {
            if (superTypes == null || superTypes.Count == 0)
            {
                return true;
            }

            return superTypes.Any(superType => superType.IsAssignableFrom(type));
        }

        private const string GrayHtmlColor = "#7f7f7f";

        private static string FormatName(Type loadedType, bool imGui) =>
            imGui
                ? $"{loadedType.Name}:{loadedType.Namespace}({TypeReference.GetShortAssemblyName(loadedType)})"
                : $"{loadedType.Name} <color={GrayHtmlColor}>{loadedType.Namespace}({TypeReference.GetShortAssemblyName(loadedType)})</color>";

        public static string FormatPath(Type loadedType, EType eType, bool allowInternal, bool imGui)
        {
            string ass = TypeReference.GetShortAssemblyName(loadedType);
            string nameSpace = loadedType.Namespace;
            string name = loadedType.Name;

            if (!imGui)
            {
                string internalTag = "";
                if (allowInternal)
                {
                    internalTag = $"{(loadedType.IsVisible ? "Visible" : "<color=grey>Internal</color>")}/";
                }

                return $"{ass}/{nameSpace}/{internalTag}{name}";
            }

#pragma warning disable CS0618 // Type or member is obsolete
            if (eType.HasFlagFast(EType.GroupAssembly))
            {
                // ReSharper disable once ConvertIfStatementToReturnStatement
                if (eType.HasFlagFast(EType.GroupNameSpace))
                {
                    return $"{ass}/{nameSpace}/{name}";
                }

                return $"{ass}/{name}:{nameSpace}";
            }

            // ReSharper disable once ConvertIfStatementToReturnStatement
            if (eType.HasFlagFast(EType.GroupNameSpace))
            {
                return $"{ass}:{nameSpace}/{name}";
            }
#pragma warning restore CS0618 // Type or member is obsolete

            return $"{name}:{nameSpace}({ass})";
        }

        private static (string error, Type type) GetSelectedType(TypeReferenceContext context)
        {
            if (context.Error != "")
            {
                return (context.Error, null);
            }

            string typeNameAndAssembly = context.TypeNameAndAssemblyProp.stringValue;
            string monoScriptGuid = context.MonoScriptGuidProp.stringValue;

            if (string.IsNullOrEmpty(typeNameAndAssembly))
            {
                return ("", null);
            }

            Type loadedType = Type.GetType(typeNameAndAssembly);
            if(loadedType == null && !string.IsNullOrEmpty(monoScriptGuid))
            {
                loadedType = TypeReference.EditorGetMonoType(monoScriptGuid);
            }

            if (loadedType == null)
            {
                // SetHelpBox(helpBox, $"No type found for `{typeNameAndAssembly}({monoScriptGuid})`");
                // return;
                return ($"No type found for `{typeNameAndAssembly}({monoScriptGuid})`", null);
            }

            return ("", loadedType);
        }

        private static (string error, Type type) GetSelectedType(SerializedProperty property)
        {
            (string error, TypeReferenceContext context) = GetTypeReferenceContext(property);
            return error == "" ? GetSelectedType(context) : (error, null);
        }

        private static TypeReference SetValue(TypeReferenceContext context, Type curType)
        {
            if (curType == null)
            {
                context.TypeNameAndAssemblyProp.stringValue = "";
                context.MonoScriptGuidProp.stringValue = "";
                context.TypeNameAndAssemblyProp.serializedObject.ApplyModifiedProperties();
                return new TypeReference();
            }

            context.TypeNameAndAssemblyProp.stringValue = TypeReference.GetTypeNameAndAssembly(curType);
            context.MonoScriptGuidProp.stringValue = TypeReference.EditorGetMonoGuid(curType);
            context.TypeNameAndAssemblyProp.serializedObject.ApplyModifiedProperties();
            return new TypeReference(curType);
        }

        private static TypeReference SetValue(SerializedProperty property, Type curType)
        {
            (string error, TypeReferenceContext context) = GetTypeReferenceContext(property);
            return error == "" ? SetValue(context, curType) : new TypeReference();
        }

        private static TypeReferenceAttribute GetTypeReferenceAttribute(IEnumerable<Attribute> allAttributes)
        {
            foreach (Attribute attr in allAttributes)
            {
                if(attr is TypeReferenceAttribute typeReferenceAttribute)
                {
                    return typeReferenceAttribute;
                }
            }

            return null;
        }
    }
}
