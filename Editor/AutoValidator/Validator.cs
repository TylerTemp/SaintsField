using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
#if UNITY_6000_1_OR_NEWER && SAINTSFIELD_MATERIAL_EDITOR_APPLY
using SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.FormerlySerializedAs;
#endif
using SaintsField.Editor.Drawers.VisibilityDrawers.VisibilityDrawer;
using SaintsField.Editor.Playa;
using SaintsField.Editor.Playa.Renderer.MethodBindFakeRenderer;
using SaintsField.Editor.Playa.Utils;
using SaintsField.Editor.Utils;
using SaintsField.Interfaces;
using SaintsField.Playa;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

namespace SaintsField.Editor.AutoValidator
{
    public class Validator
    {
        private delegate AutoValidatorFixerResult PropertyValidator(PropertyAttribute attribute,
            IReadOnlyList<PropertyAttribute> attributes, SerializedProperty property, MemberInfo member, object parent);

        private static readonly ILookup<Type, (PropertyValidator validate, bool validateArray)> PropertyValidators =
            TypeCache.GetMethodsWithAttribute<AutoValidatorAttribute>()
                .SelectMany(method => method.GetCustomAttributes<AutoValidatorAttribute>(),
                    (method, registration) => (method, registration))
                .Where(entry => typeof(PropertyAttribute).IsAssignableFrom(entry.registration.AttributeType))
                .ToLookup(entry => entry.registration.AttributeType, entry =>
                    ((PropertyValidator)entry.method.CreateDelegate(typeof(PropertyValidator)), entry.registration.ValidateArray));

        public readonly List<AutoValidatorFixerResult> Results = new List<AutoValidatorFixerResult>();
        private readonly HashSet<object> _validated;
        private readonly SerializedObject _serializedObject;
        private readonly IEnumerable<SaintsFieldWithInfo> _members;


        public Validator(SerializedObject serializedObject, HashSet<object> validated)
            : this(serializedObject, validated, targetAlreadyAdded: false)
        {
        }

        internal Validator(SerializedObject serializedObject, HashSet<object> validated, bool targetAlreadyAdded)
        {
            _serializedObject = serializedObject;
            _validated = validated;

            if (!targetAlreadyAdded && !_validated.Add(serializedObject.targetObject))
            {
                return;
            }

            Dictionary<string, SerializedProperty> properties = SaintsEditor.GetSerializedProperties(serializedObject)
                .ToDictionary(name => name, serializedObject.FindProperty);

            _members = SaintsEditor.HelperGetSaintsFieldWithInfo(
                serializedObject, properties, null, null, -1,
                new object[] { serializedObject.targetObject });
        }

        public readonly UnityEvent<string> OnErrorEvent = new UnityEvent<string>();
        public readonly UnityEvent<int> OnTotalEvent = new UnityEvent<int>();
        public readonly UnityEvent<int> OnCurPumpEvent = new UnityEvent<int>();

        public IEnumerator RunAsSerialized()
        {
            (IReadOnlyList<SaintsFieldWithInfo> visibleMembers, IReadOnlyList<string> errors) = SaintsEditorUtils.GetVisibleMembers(_members);
            // RootErrors = string.Join("\n\n", errors);
            if (errors.Count > 0)
            {
                OnErrorEvent.Invoke(string.Join("\n\n", errors));
            }

            // ReSharper disable once InvertIf
            UnityEngine.Object target = _serializedObject.targetObject;
            if (target is Component or ScriptableObject)
            {
                ValidateObsoleteType(target.GetType(), target.GetType().Name);
                MethodInfo onValidateMethod = target.GetType()
                    .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy)
                    .FirstOrDefault(method => method.Name == "OnValidate" && !method.IsGenericMethod &&
                                              method.ReturnType == typeof(void) && method.GetParameters().Length == 0);
                // ReSharper disable once InvertIf
                if (onValidateMethod != null)
                {
                    using LogScoop logScoop = new LogScoop();
                    try
                    {
                        onValidateMethod.Invoke(target, Array.Empty<object>());
                    }
                    catch (Exception e)
                    {
                        OnErrorEvent.Invoke("OnValidate: " + (e.InnerException?.Message ?? e.Message));
                    }

                    if (logScoop.ErrorLogs.Count > 0)
                    {
                        OnErrorEvent.Invoke("OnValidate: " + string.Join("\n\n", logScoop.ErrorLogs));
                    }
                }
            }

            return ValidateMembers(visibleMembers, _serializedObject);
        }

        private IEnumerator ValidateMembers(IReadOnlyList<SaintsFieldWithInfo> members, SerializedObject serializedObject)
        {
            OnTotalEvent.Invoke(members.Count);
            foreach (SaintsFieldWithInfo member in members)
            {
                object owner = member.Targets[0];
                if (member.MethodInfo != null)
                {
                    foreach (IPlayaMethodBindAttribute bind in member.PlayaAttributes.OfType<IPlayaMethodBindAttribute>())
                    {
                        OnTotalEvent.Invoke(1);
                        AddResult(member.MethodInfo.Name,
                            MethodBindRenderer.AutoRunFix(bind, member.MethodInfo, serializedObject.targetObject, owner));
                        OnCurPumpEvent.Invoke(1);
                        yield return null;
                    }
                }

                SerializedProperty property = member.SerializedProperty;
                if (property == null)
                {
                    OnCurPumpEvent.Invoke(1);
                    yield return null;
                    continue;
                }

                MemberInfo declaration = member.AttributeMemberInfo ?? member.FieldInfo;
                PropertyAttribute[] attributes = ReflectCache.GetCustomAttributes<PropertyAttribute>(declaration);
                if (!IsVisible(member.PlayaAttributes.OfType<IVisibilityAttribute>(), property, declaration, owner)
                    || !IsVisible(attributes.OfType<FieldShowIfAttribute>(), property, declaration, owner))
                {
                    OnCurPumpEvent.Invoke(1);
                    yield return null;
                    continue;
                }

                ObsoleteAttribute obsolete = ReflectCache.GetCustomAttributes<ObsoleteAttribute>(declaration).FirstOrDefault();
                if (obsolete != null)
                {
                    AddObsoleteResult(property.propertyPath, obsolete, property.displayName);
                }

                Type fieldType = member.FieldInfo.FieldType;
                bool isCollection = property.propertyType == SerializedPropertyType.Generic && property.isArray
                    && !typeof(IDictionary).IsAssignableFrom(fieldType);
                ValidateObsoleteType(isCollection ? ReflectUtils.GetElementType(fieldType) : fieldType, property.propertyPath);

                if (isCollection)
                {
                    foreach (PropertyAttribute attribute in attributes)
                    {
                        foreach ((PropertyValidator validate, bool validateArray) registration in PropertyValidators[attribute.GetType()])
                        {
                            if (registration.validateArray)
                            {
                                AddResult(property.propertyPath,
                                    registration.validate(attribute, attributes, property, declaration, owner));
                            }
                        }
                    }

                    OnTotalEvent.Invoke(property.arraySize);
                    yield return null;
                    for (int i = 0; i < property.arraySize; i++)
                    {
                        IEnumerator iter = ValidateProperty(property.GetArrayElementAtIndex(i), member, attributes, true);
                        while (iter.MoveNext())
                        {
                            yield return iter.Current;
                        }

                        OnCurPumpEvent.Invoke(1);
                        yield return null;
                    }
                }
                else
                {
                    IEnumerator iter = ValidateProperty(property, member, attributes);
                    while (iter.MoveNext())
                    {
                        yield return iter.Current;
                    }
                }
                OnCurPumpEvent.Invoke(1);
                yield return null;
            }
        }

        private void ValidateObsoleteType(Type type, string path)
        {
            ObsoleteAttribute obsolete = ReflectCache.GetTypeCustomAttributes<ObsoleteAttribute>(type, false).FirstOrDefault();
            if (obsolete != null)
            {
                AddObsoleteResult(path, obsolete, type.Name);
            }
        }

        private void AddObsoleteResult(string path, ObsoleteAttribute obsolete, string fallbackName)
        {
            AddResult(path, new AutoValidatorFixerResult
            {
                Error = string.IsNullOrEmpty(obsolete.Message) ? $"Obsolete: {fallbackName}" : obsolete.Message,
            });
        }

        private bool IsVisible(IEnumerable<IVisibilityAttribute> conditions, SerializedProperty property,
            MemberInfo declaration, object owner)
        {
            (string error, bool show) = VisibilityAttributeDrawer.GetShow(conditions, property, declaration, owner);
            if (error != "")
            {
                OnErrorEvent.Invoke($"{property.propertyPath}: {error}");
            }
            return show;
        }

        private IEnumerator ValidateProperty(SerializedProperty property, SaintsFieldWithInfo member, PropertyAttribute[] attributes, bool arrayElement = false)
        {
            object owner = member.Targets[0];

            OnTotalEvent.Invoke(attributes.Length);
            yield return null;
            foreach (PropertyAttribute attribute in attributes)
            {
                foreach ((PropertyValidator validate, bool validateArray) in PropertyValidators[attribute.GetType()])
                {
                    if (arrayElement && validateArray)
                    {
                        continue;
                    }
                    AddResult(property.propertyPath,
                        validate(attribute, attributes, property, member.AttributeMemberInfo ?? member.FieldInfo, owner));
                }
                OnCurPumpEvent.Invoke(1);
                yield return null;
            }

            if (property.propertyType != SerializedPropertyType.Generic
                && property.propertyType != SerializedPropertyType.ManagedReference)
            {
                yield break;
            }

            (string error, int index, object value) = Util.GetValue(property, member.FieldInfo, owner);
            if (error != "")
            {
                OnErrorEvent.Invoke(error);
                yield return null;
                yield break;
            }

            if (value is null or IDictionary)
            {
                yield break;
            }
            if (property.propertyType == SerializedPropertyType.ManagedReference)
            {
                Type declaredType = arrayElement ? ReflectUtils.GetElementType(member.FieldInfo.FieldType) : member.FieldInfo.FieldType;
                if (value.GetType() != declaredType)
                {
                    ValidateObsoleteType(value.GetType(), property.propertyPath);
                }
            }
            if (!value.GetType().IsValueType && !_validated.Add(value))
            {
                yield break;
            }

            Dictionary<string, SerializedProperty> children = new Dictionary<string, SerializedProperty>();
            using (SerializedProperty iterator = property.Copy())
            {
                bool hasChild = iterator.NextVisible(true);
                while (hasChild && iterator.depth > property.depth)
                {
                    children.Add(iterator.name, iterator.Copy());
                    hasChild = iterator.NextVisible(false);
                }
            }
            IEnumerable<SaintsFieldWithInfo> nested = SaintsEditor.HelperGetSaintsFieldWithInfo(property.serializedObject, children,
                owner, member.FieldInfo, index, new[] { value });
            (IReadOnlyList<SaintsFieldWithInfo> visibleMembers, IReadOnlyList<string> errors) = SaintsEditorUtils.GetVisibleMembers(nested);
            foreach (string nestedError in errors)
            {
                OnErrorEvent.Invoke(nestedError);
            }
            IEnumerator iter = ValidateMembers(visibleMembers, property.serializedObject);
            while (iter.MoveNext())
            {
                yield return iter.Current;
            }
        }

        public readonly UnityEvent<AutoValidatorResult> OnResultEvent = new UnityEvent<AutoValidatorResult>();
        private void AddResult(string path, AutoValidatorFixerResult result)
        {
            AddTargetResult(_serializedObject.targetObject, path, result);
        }

        private void AddTargetResult(UnityEngine.Object target, string path, AutoValidatorFixerResult result)
        {
            if (result != null)
            {
                Results.Add(result);
                OnResultEvent.Invoke(new AutoValidatorResult
                {
                    subTarget = target,
                    propertyPath = path,
                    FixerResult = result,
                });
            }
        }

#if UNITY_6000_1_OR_NEWER && SAINTSFIELD_MATERIAL_EDITOR_APPLY
        private readonly Material _material;
        private readonly Shader _shader;

        public Validator(Material material)
        {
            _material = material;
        }

        internal Validator(Shader shaderFile, HashSet<object> validated)
        {
            _shader = shaderFile;
            _validated = validated;
        }

        private IEnumerator RunAsMaterial()
        {
            Shader shader = _material ? _material.shader : _shader;
            if (!shader)
            {
                yield break;
            }

            (string property, string original)[] renames = FormerlyUtils.GetRenames(shader).ToArray();
            if (renames.Length == 0)
            {
                yield break;
            }

            IEnumerable<Material> materials = _material ? new[] { _material } : Util.GetMaterialOfShader(shader);
            foreach (Material material in materials)
            {
                if (!_material && !_validated.Add(material))
                {
                    continue;
                }

                OnTotalEvent.Invoke(renames.Length);
                foreach ((string property, string original) in renames)
                {
                    if (FormerlyUtils.CheckRename(material, property, original))
                    {
                        AddTargetResult(material, property, new AutoValidatorFixerResult
                        {
                            CanFix = true,
                            Error = $"Migrate saved value from {original} to {property}.",
                            Callback = () =>
                            {
                                if (material && material.shader == shader)
                                {
                                    FormerlyUtils.CheckRename(material, property, original, true);
                                }
                            },
                        });
                    }

                    OnCurPumpEvent.Invoke(1);
                    yield return null;
                }
            }
        }
#endif

        public IEnumerator Run()
        {
#if UNITY_6000_1_OR_NEWER && SAINTSFIELD_MATERIAL_EDITOR_APPLY
            if (_serializedObject == null)
            {
                return RunAsMaterial();
            }
#endif
            return RunAsSerialized();
        }
    }
}
