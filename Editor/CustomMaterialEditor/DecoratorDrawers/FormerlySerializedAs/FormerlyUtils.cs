#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.FormerlySerializedAs
{
    internal static class FormerlyUtils
    {
        private const string BucketFloats = "m_Floats";
        private const string BucketInts = "m_Ints";

        internal static IReadOnlyList<string> GetBucketNames(ShaderPropertyType curType)
        {
            return curType switch
            {
                ShaderPropertyType.Color => new[]{"m_Colors"},
                ShaderPropertyType.Vector => new[]{"m_Colors"},
                ShaderPropertyType.Float or ShaderPropertyType.Range => new[]{BucketFloats, BucketInts},
                ShaderPropertyType.Texture => new[]{"m_TexEnvs"},
                ShaderPropertyType.Int => new[]{BucketInts, BucketFloats},
                _ => throw new ArgumentOutOfRangeException(nameof(curType), curType, null),
            };
        }

        internal static IEnumerable<(SerializedObject so, SerializedProperty valProp, string bucketName)> FindOriginalProp(UnityEngine.Object target, IReadOnlyList<string> bucketNames, string originalField)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty savedProps = so.FindProperty("m_SavedProperties");

            if (savedProps == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.Log($"[{target.name}] m_SavedProperties not found");
#endif
                so.Dispose();
                yield break;
            }

            bool found = false;

            foreach (string bucketName in bucketNames)
            {
                SerializedProperty bucket = savedProps.FindPropertyRelative(bucketName);
                if (bucket == null)
                {
                    continue;
                }

                for (int i = 0; i < bucket.arraySize; i++)
                {
                    SerializedProperty elem = bucket.GetArrayElementAtIndex(i);
                    string propName = elem.FindPropertyRelative("first")?.stringValue;
                    if (propName == originalField)
                    {
                        SerializedProperty valProp = elem.FindPropertyRelative("second");
                        found = true;
                        yield return (so, valProp, bucketName);
                    }
                }
            }

            if(!found)
            {
                so.Dispose();
            }
        }

        internal static void DeleteOriginalProp(SerializedObject so, IReadOnlyList<string> bucketNames, string originalField)
        {
            SerializedProperty savedProps = so.FindProperty("m_SavedProperties");

            if (savedProps == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.Log($"unable to find m_SavedProperties");
#endif
                return;
            }

            foreach (string bucketName in bucketNames)
            {
                SerializedProperty bucket = savedProps.FindPropertyRelative(bucketName);
                if (bucket == null)
                {
#if SAINTSFIELD_DEBUG
                    Debug.Log($"unable to find m_SavedProperties.bucketName in {bucketName}");
#endif
                    continue;
                }

                for (int i = 0; i < bucket.arraySize; i++)
                {
                    SerializedProperty elem = bucket.GetArrayElementAtIndex(i);
                    string propName = elem.FindPropertyRelative("first")?.stringValue;
                    if (propName == originalField)
                    {
#if SAINTSFIELD_DEBUG
                        Debug.Log($"deleted {i} in {bucketName}");
#endif
                        bucket.DeleteArrayElementAtIndex(i);
                        return;
                    }
                }
            }

#if SAINTSFIELD_DEBUG
            Debug.Log($"unable to find {originalField}");
#endif
        }


        internal static void FixThisMaterial(Shader shader, IReadOnlyList<UnityEngine.Object> targets)
        {
            for (int propIndex = 0; propIndex < shader.GetPropertyCount(); propIndex++)
            {
                string[] attributes = shader.GetPropertyAttributes(propIndex);
                string formerly = null;
                foreach (string attribute in attributes)
                {
                    // string attrLow = attribute.ToLower(CultureInfo.InvariantCulture);
                    const string formerPrefix = "FormerlySerializedAs(";
                    // ReSharper disable once InvertIf
                    if (attribute.StartsWith(formerPrefix))
                    {
                        int preLength = formerPrefix.Length;
                        formerly = attribute.Substring(preLength, attribute.Length - preLength - 1);
#if SAINTSFIELD_DEBUG
                        Debug.Log($"found formerly {formerly}");
#endif
                        break;
                    }
                }

                if (formerly == null)
                {
                    continue;
                }

                string propName = shader.GetPropertyName(propIndex);

                foreach (UnityEngine.Object editorTarget in targets)
                {
                    MaterialProperty thisProp = MaterialEditor.GetMaterialProperty(new[] { editorTarget }, propName);
                    IReadOnlyList<string> bucketNames = GetBucketNames(thisProp.propertyType);

                    SerializedObject foundSo = null;
                    foreach ((SerializedObject so, SerializedProperty valProp, string bucketName) in
                             FindOriginalProp(editorTarget, bucketNames, formerly))
                    {
#if SAINTSFIELD_DEBUG
                        Debug.Log($"found {valProp.propertyPath}");
#endif
                        foundSo = so;
                        (bool needUpdate, Action updateCallback) = AssignValue(thisProp, valProp, bucketName);
                        if (needUpdate)
                        {
                            DeleteOriginalProp(so, bucketNames, formerly);
                            so.ApplyModifiedProperties();
                            updateCallback.Invoke();
                            break;
                        }
                    }

                    foundSo?.Dispose();

                }
            }
        }

        internal static (bool needUpdate, Action updateCallback) AssignValue(MaterialProperty thisProperty, SerializedProperty valProp, string bucketName)
        {
            switch (thisProperty.propertyType)
            {
                case ShaderPropertyType.Color:
                {
                    Color colorValue = valProp.colorValue;
                    return (thisProperty.colorValue != colorValue,
                        () => thisProperty.colorValue = colorValue);
                }
                case ShaderPropertyType.Vector:
                {
                    Vector4 vectorValue = valProp.vector4Value;
                    return (thisProperty.vectorValue != vectorValue,
                        () => thisProperty.vectorValue = vectorValue);
                }
                case ShaderPropertyType.Float:
                case ShaderPropertyType.Range:
                {
                    float floatValue = bucketName == BucketInts
                        ? valProp.intValue
                        : valProp.floatValue;
                    // ReSharper disable once CompareOfFloatsByEqualityOperator
                    return (thisProperty.floatValue != floatValue,
                        () => thisProperty.floatValue = floatValue);
                }
                case ShaderPropertyType.Texture:
                {
                    Texture texValue = valProp.FindPropertyRelative("m_Texture")?.objectReferenceValue as Texture;
                    Vector2 scale = valProp.FindPropertyRelative("m_Scale")?.vector2Value ?? Vector2.one;
                    Vector2 offset = valProp.FindPropertyRelative("m_Offset")?.vector2Value ?? Vector2.zero;
                    Vector4 scaleOffset = new Vector4(scale.x, scale.y, offset.x, offset.y);
                    return (thisProperty.textureValue != texValue || thisProperty.textureScaleAndOffset != scaleOffset,
                        () =>
                        {
                            thisProperty.textureValue = texValue;
                            thisProperty.textureScaleAndOffset = scaleOffset;
                        });
                }
                case ShaderPropertyType.Int:
                {
                    int intValue = bucketName == BucketFloats
                        ? (int)valProp.floatValue
                        : valProp.intValue;
                    return (thisProperty.intValue != intValue,
                        () => thisProperty.intValue = intValue);
                }
                default:
                    throw new ArgumentOutOfRangeException(nameof(thisProperty.propertyType), thisProperty.propertyType, null);
            }
        }
    }
}
#endif
