using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.AutoRunner;
using SaintsField.Editor.Playa;
using SaintsField.Editor.Playa.Renderer.MethodBindFakeRenderer;
using SaintsField.Editor.Playa.Utils;
using SaintsField.Editor.Utils;
using SaintsField.Playa;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

namespace SaintsField.Editor.AutoValidator
{
    public class Validator
    {
        private delegate AutoRunnerFixerResult PropertyValidator(PropertyAttribute attribute,
            IReadOnlyList<PropertyAttribute> attributes, SerializedProperty property, MemberInfo member, object parent);

        private static readonly ILookup<Type, PropertyValidator> PropertyValidators =
            TypeCache.GetMethodsWithAttribute<AutoValidatorAttribute>()
                .Select(method => (method, type: method.GetCustomAttribute<AutoValidatorAttribute>().AttributeType))
                .Where(entry => typeof(PropertyAttribute).IsAssignableFrom(entry.type))
                .ToLookup(entry => entry.type, entry => (PropertyValidator)entry.method.CreateDelegate(typeof(PropertyValidator)));

        // public readonly List<string> RootErrors = new List<string>();
        public readonly List<AutoRunnerFixerResult> Results = new List<AutoRunnerFixerResult>();
        private readonly HashSet<object> _validated;
        private readonly SerializedObject _serializedObject;
        private readonly IEnumerable<SaintsFieldWithInfo> _members;


        public Validator(SerializedObject serializedObject, HashSet<object> validated)
        {
            _serializedObject = serializedObject;
            _validated = validated;

            if (!_validated.Add(serializedObject.targetObject))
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

        public IEnumerator Run()
        {
            (IReadOnlyList<SaintsFieldWithInfo> visibleMembers, IReadOnlyList<string> errors) = SaintsEditorUtils.GetVisibleMembers(_members);
            // RootErrors = string.Join("\n\n", errors);
            if (errors.Count > 0)
            {
                OnErrorEvent.Invoke(string.Join("\n\n", errors));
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
                        AddResult(MethodBindRenderer.AutoRunFix(bind, member.MethodInfo, serializedObject.targetObject, owner));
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
                if (property.propertyType == SerializedPropertyType.Generic
                    && property.isArray
                    && !typeof(IDictionary).IsAssignableFrom(member.FieldInfo.FieldType))
                {
                    OnTotalEvent.Invoke(property.arraySize);
                    yield return null;
                    for (int i = 0; i < property.arraySize; i++)
                    {
                        IEnumerator iter = ValidateProperty(property.GetArrayElementAtIndex(i), member, attributes);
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

        private IEnumerator ValidateProperty(SerializedProperty property, SaintsFieldWithInfo member, PropertyAttribute[] attributes)
        {
            object owner = member.Targets[0];

            OnTotalEvent.Invoke(attributes.Length);
            yield return null;
            foreach (PropertyAttribute attribute in attributes)
            {
                foreach (PropertyValidator validate in PropertyValidators[attribute.GetType()])
                {
                    AddResult(validate(attribute, attributes, property, member.AttributeMemberInfo ?? member.FieldInfo, owner));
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
            (IReadOnlyList<SaintsFieldWithInfo> visibleMembers, _) = SaintsEditorUtils.GetVisibleMembers(nested);
            yield return ValidateMembers(visibleMembers, property.serializedObject);
        }

        public readonly UnityEvent<AutoRunnerFixerResult> OnResultEvent = new UnityEvent<AutoRunnerFixerResult>();
        private void AddResult(AutoRunnerFixerResult result)
        {
            if (result != null)
            {
                OnResultEvent.Invoke(result);
            }
        }

#if SAINTSFIELD_MATERIAL_EDITOR_APPLY
        public Validator(Shader shaderFile)
        {
            // TODO
        }
#endif
    }
}
