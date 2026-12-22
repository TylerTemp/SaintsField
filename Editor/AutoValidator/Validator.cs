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
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public class Validator
    {
        private delegate ValidationCheck PropertyValidator(PropertyAttribute attribute,
            IReadOnlyList<PropertyAttribute> attributes, SerializedProperty property, MemberInfo member, object parent);

        private static readonly ILookup<Type, (PropertyValidator validate, bool validateArray)> PropertyValidators =
            TypeCache.GetMethodsWithAttribute<AutoValidatorAttribute>()
                .SelectMany(method => method.GetCustomAttributes<AutoValidatorAttribute>(),
                    (method, registration) => (method, registration))
                .Where(entry => typeof(PropertyAttribute).IsAssignableFrom(entry.registration.AttributeType))
                .ToLookup(entry => entry.registration.AttributeType, entry =>
                    ((PropertyValidator)entry.method.CreateDelegate(typeof(PropertyValidator)), entry.registration.ValidateArray));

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

        public readonly UnityEvent<ValidationTarget, ValidationCheck> OnResultEvent = new UnityEvent<ValidationTarget, ValidationCheck>();
        public readonly UnityEvent<int> OnTotalEvent = new UnityEvent<int>();
        public readonly UnityEvent<int> OnCurPumpEvent = new UnityEvent<int>();

        private void Emit(ValidationTarget target, string type, string source, string message,
            string executionError = null, Action fix = null)
        {
            Emit(target, type, source, new ValidationCheck
            {
                validateMessage = message,
                executeErrorMessage = executionError,
                Callback = fix,
            });
        }

        private void Emit(ValidationTarget target, string type, string source, ValidationCheck check)
        {
            if (check == null || (string.IsNullOrEmpty(check.validateMessage)
                && string.IsNullOrEmpty(check.executeErrorMessage) && !check.CanFix))
            {
                return;
            }
            check.validateType = type;
            check.validateSource = source;
            check.validateMessage ??= "";
            check.executeErrorMessage ??= "";
            OnResultEvent.Invoke(target, check);
        }

        private void ExecutionError(ValidationTarget target, string source, string message)
        {
            Emit(target, "Execution", source, "", message);
        }

        public IEnumerator RunAsSerialized()
        {
            (IReadOnlyList<SaintsFieldWithInfo> visibleMembers, IReadOnlyList<string> errors) = SaintsEditorUtils.GetVisibleMembers(_members);
            UnityEngine.Object target = _serializedObject.targetObject;
            if (errors.Count > 0)
            {
                ExecutionError(new ValidationTarget(null, target, target, target.GetType().Name, "Object"),
                    nameof(SaintsEditorUtils.GetVisibleMembers), string.Join("\n\n", errors));
            }

            if (target is Component or ScriptableObject)
            {
                ValidateObsoleteType(target.GetType(),
                    new ValidationTarget(null, target, target, target.GetType().Name, "DataTypeMarkedAsObsolete"));
                MethodInfo onValidateMethod = target.GetType()
                    .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy)
                    .FirstOrDefault(method => method.Name == "OnValidate" && !method.IsGenericMethod &&
                                              method.ReturnType == typeof(void) && method.GetParameters().Length == 0);
                // ReSharper disable once InvertIf
                if (onValidateMethod != null)
                {
                    ValidationTarget method = new ValidationTarget(null, target, target, "OnValidate", "Method");
                    using LogScoop logScoop = new LogScoop();
                    try
                    {
                        onValidateMethod.Invoke(target, Array.Empty<object>());
                    }
                    catch (Exception e)
                    {
                        ReportOnValidate(method, e.InnerException?.Message ?? e.Message);
                    }

                    if (logScoop.ErrorLogs.Count > 0)
                    {
                        ReportOnValidate(method, string.Join("\n\n", logScoop.ErrorLogs));
                    }
                }
            }

            return ValidateMembers(visibleMembers, _serializedObject);
        }

        private void ReportOnValidate(ValidationTarget method, string message)
        {
            Emit(method, "OnValidate", "OnValidate", message);
        }

        private IEnumerator ValidateMembers(IReadOnlyList<SaintsFieldWithInfo> members, SerializedObject serializedObject,
            ValidationTarget parent = null)
        {
            OnTotalEvent.Invoke(members.Count);
            foreach (SaintsFieldWithInfo member in members)
            {
                object owner = member.Targets[0];
                if (member.MethodInfo != null)
                {
                    ValidationTarget method = new ValidationTarget(parent, owner, serializedObject.targetObject,
                        member.MethodInfo.Name, "Method");
                    foreach (IPlayaMethodBindAttribute bind in member.PlayaAttributes.OfType<IPlayaMethodBindAttribute>())
                    {
                        OnTotalEvent.Invoke(1);
                        ValidateAttribute(method, bind, () =>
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
                string name = SerializedUtils.TrimKBackingField(declaration.Name);
                string targetType = declaration is PropertyInfo || name != declaration.Name ? "Property" : "Field";
                ValidationTarget field = new ValidationTarget(parent, owner, serializedObject.targetObject,
                    name, targetType, property.propertyPath);
                PropertyAttribute[] attributes = ReflectCache.GetCustomAttributes<PropertyAttribute>(declaration);
                if (!IsVisible(member.PlayaAttributes.OfType<IVisibilityAttribute>(), property, declaration, owner, field)
                    || !IsVisible(attributes.OfType<FieldShowIfAttribute>(), property, declaration, owner, field))
                {
                    OnCurPumpEvent.Invoke(1);
                    yield return null;
                    continue;
                }

                ObsoleteAttribute obsolete = ReflectCache.GetCustomAttributes<ObsoleteAttribute>(declaration).FirstOrDefault();
                if (obsolete != null)
                {
                    AddObsoleteResult(obsolete, property.displayName, field, "ObsoleteTarget");
                }

                Type fieldType = member.FieldInfo.FieldType;
                bool isCollection = property.propertyType == SerializedPropertyType.Generic && property.isArray
                    && !typeof(IDictionary).IsAssignableFrom(fieldType);
                ValidateObsoleteType(isCollection ? ReflectUtils.GetElementType(fieldType) : fieldType, field);

                if (isCollection)
                {
                    foreach (PropertyAttribute attribute in attributes)
                    {
                        foreach ((PropertyValidator validate, bool validateArray) registration in PropertyValidators[attribute.GetType()])
                        {
                            if (registration.validateArray)
                            {
                                ValidateAttribute(field, attribute, () =>
                                    registration.validate(attribute, attributes, property, declaration, owner));
                            }
                        }
                    }

                    OnTotalEvent.Invoke(property.arraySize);
                    yield return null;
                    for (int i = 0; i < property.arraySize; i++)
                    {
                        SerializedProperty element = property.GetArrayElementAtIndex(i);
                        ValidationTarget item = new ValidationTarget(field, owner, serializedObject.targetObject,
                            element.propertyPath, targetType);
                        IEnumerator iter = ValidateProperty(element, member, attributes, item, true);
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
                    IEnumerator iter = ValidateProperty(property, member, attributes, field);
                    while (iter.MoveNext())
                    {
                        yield return iter.Current;
                    }
                }
                OnCurPumpEvent.Invoke(1);
                yield return null;
            }
        }

        private void ValidateAttribute(ValidationTarget branch, object attribute,
            Func<ValidationCheck> validate)
        {
            ValidationCheck result;
            try
            {
                result = validate();
            }
            catch (Exception e)
            {
                Emit(branch, "Attribute", attribute.GetType().Name, "", e.GetBaseException().Message);
                return;
            }

            Emit(branch, "Attribute", attribute.GetType().Name, result);
        }

        private void ValidateObsoleteType(Type type, ValidationTarget branch)
        {
            ObsoleteAttribute obsolete = ReflectCache.GetTypeCustomAttributes<ObsoleteAttribute>(type, false).FirstOrDefault();
            if (obsolete != null)
            {
                AddObsoleteResult(obsolete, type.Name, branch, "ObsoleteDataType");
            }
        }

        private void AddObsoleteResult(ObsoleteAttribute obsolete, string fallbackName,
            ValidationTarget branch, string validateType)
        {
            string message = string.IsNullOrEmpty(obsolete.Message) ? $"Obsolete: {fallbackName}" : obsolete.Message;
            Emit(branch, validateType, "Obsolete", message);
        }

        private bool IsVisible(IEnumerable<IVisibilityAttribute> conditions, SerializedProperty property,
            MemberInfo declaration, object owner, ValidationTarget branch)
        {
            (string error, bool show) = VisibilityAttributeDrawer.GetShow(conditions, property, declaration, owner);
            if (error != "")
            {
                Emit(branch, "Attribute", conditions.FirstOrDefault()?.GetType().Name ?? "Visibility", "", error);
            }
            return show;
        }

        private IEnumerator ValidateProperty(SerializedProperty property, SaintsFieldWithInfo member, PropertyAttribute[] attributes,
            ValidationTarget branch, bool arrayElement = false)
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
                    ValidateAttribute(branch, attribute, () =>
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
                ExecutionError(branch, nameof(Util.GetValue), error);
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
                    ValidateObsoleteType(value.GetType(), branch);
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
                ExecutionError(branch, nameof(SaintsEditorUtils.GetVisibleMembers), nestedError);
            }
            IEnumerator iter = ValidateMembers(visibleMembers, property.serializedObject, branch);
            while (iter.MoveNext())
            {
                yield return iter.Current;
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
                        string message = $"Migrate saved value from {original} to {property}.";
                        ValidationTarget target = new ValidationTarget(null, material, material, property, "Property");
                        Emit(target, "Attribute", "FormerlySerializedAs", message, fix: () =>
                        {
                            if (material && material.shader == shader)
                            {
                                FormerlyUtils.CheckRename(material, property, original, true);
                            }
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
