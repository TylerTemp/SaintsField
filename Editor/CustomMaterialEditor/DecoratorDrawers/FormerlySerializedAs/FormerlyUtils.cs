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

        internal static IEnumerable<(string property, string original)> GetRenames(Shader shader)
        {
            const string prefix = "FormerlySerializedAs(";
            for (int index = 0; index < shader.GetPropertyCount(); index++)
            {
                foreach (string attribute in shader.GetPropertyAttributes(index))
                {
                    if (attribute.StartsWith(prefix, StringComparison.Ordinal) && attribute.EndsWith(")", StringComparison.Ordinal))
                    {
                        string original = attribute.Substring(prefix.Length, attribute.Length - prefix.Length - 1).Trim();
                        if (original.Length > 0)
                        {
                            yield return (shader.GetPropertyName(index), original);
                        }
                    }
                }
            }
        }

        internal static void FixMaterialsOfShader(Shader shader, IEnumerable<UnityEngine.Object> targets)
        {
            if (!shader)
            {
                return;
            }

            List<(string property, string original)> renames = new List<(string property, string original)>(GetRenames(shader));
            foreach (UnityEngine.Object target in targets)
            {
                if (target is Material material && material && material.shader == shader)
                {
                    foreach ((string property, string original) in renames)
                    {
                        CheckRename(material, property, original, true);
                    }
                }
            }
        }

        internal static bool CheckRename(Material material, string property, string original,
            bool apply = false, IReadOnlyList<string> bucketNames = null)
        {
            if (!material || !material.HasProperty(property))
            {
                return false;
            }

            MaterialProperty current = MaterialEditor.GetMaterialProperty(new UnityEngine.Object[] { material }, property);
            using SerializedObject so = new SerializedObject(material);
            SerializedProperty saved = so.FindProperty("m_SavedProperties");
            if (saved == null || current == null)
            {
                return false;
            }

            foreach (string bucketName in bucketNames ?? GetBucketNames(current.propertyType))
            {
                SerializedProperty bucket = saved.FindPropertyRelative(bucketName);
                if (bucket == null)
                {
                    continue;
                }

                for (int i = 0; i < bucket.arraySize; i++)
                {
                    SerializedProperty entry = bucket.GetArrayElementAtIndex(i);
                    if (entry.FindPropertyRelative("first")?.stringValue != original)
                    {
                        continue;
                    }

                    (bool changed, Action assign) = AssignValue(current, entry.FindPropertyRelative("second"), bucketName);
                    // Silent remove is fine when equaled value, even this means this call now has unspecificed side effect
                    if (!changed || apply)
                    {
                        bucket.DeleteArrayElementAtIndex(i);
                        so.ApplyModifiedProperties();
                        if (changed)
                        {
                            assign();
                        }
                    }
                    return changed;
                }
            }

            return false;
        }

        private static (bool needUpdate, Action updateCallback) AssignValue(MaterialProperty thisProperty, SerializedProperty valProp, string bucketName)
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
