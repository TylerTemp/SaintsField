#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.FormerlySerializedAs
{
    [SaintsMaterialDecorator("FormerlySerializedAs")]
    public class FormerlySerializedAsDrawer: ISaintsMaterialDecorator
    {
        public virtual bool IsBelow() => true;

        private readonly string _originalField;
        private readonly SaintsMaterialEditor _editor;
        private readonly IReadOnlyList<string> _bucketNames;
        // private readonly MaterialProperty _prop;
        private readonly string _propName;

        private const string BucketFloats = "m_Floats";
        private const string BucketInts = "m_Ints";

        public FormerlySerializedAsDrawer(Init init)
        {
            _originalField = init.AttrArgs;
            _editor = init.Editor;
            // _prop = init.Prop;
            _propName = init.Prop.name;

            _bucketNames = FormerlyUtils.GetBucketNames(init.Prop.propertyType);
        }

        private readonly Dictionary<Object, FormerlySerializedAsElement> _targetToElement = new Dictionary<Object, FormerlySerializedAsElement>();

        private VisualElement _root;

        public VisualElement CreateElement()
        {
            _root = new VisualElement();
            foreach (Object editorTarget in _editor.targets)
            {
                FormerlySerializedAsElement element = new FormerlySerializedAsElement(
                    _editor,
                    MaterialEditor.GetMaterialProperty(new[] { editorTarget }, _propName),
                    _originalField,
                    editorTarget,
                    _bucketNames
                );
                _root.Add(element);
                _targetToElement[editorTarget] = element;
            }

            return _root;
//             return new Button(() =>
//             {
//
//                 foreach (Object target in _editor.targets)
//                 {
//                     using (SerializedObject so = new SerializedObject(target))
//                     {
//                         SerializedProperty savedProps = so.FindProperty("m_SavedProperties");
//                         if (savedProps == null)
//                         {
// #if SAINTSFIELD_DEBUG
//                             Debug.Log($"[{target.name}] m_SavedProperties not found");
// #endif
//                             continue;
//                         }
//
//                         foreach (string bucketName in _bucketNames)
//                         {
//                             SerializedProperty bucket = savedProps.FindPropertyRelative(bucketName);
//                             if (bucket == null)
//                             {
//                                 continue;
//                             }
//
//                             for (int i = 0; i < bucket.arraySize; i++)
//                             {
//                                 SerializedProperty elem = bucket.GetArrayElementAtIndex(i);
//                                 string propName = elem.FindPropertyRelative("first")?.stringValue;
//                                 if (propName == _originalField)
//                                 {
//                                     SerializedProperty valProp = elem.FindPropertyRelative("second");
//                                     Debug.Log($"[{target}] {bucketName}.{_originalField} = {valProp}");
//                                     MaterialProperty thisProp = MaterialEditor.GetMaterialProperty(new[] { target }, _propName);
//                                     if (thisProp == null)
//                                     {
//                                         continue;
//                                     }
//
//                                     AssignValue(thisProp, valProp, bucketName);
//                                     _editor.PropertiesChanged();
//                                     break;
//                                 }
//                             }
//                         }
//                     }
//                 }
//             })
//             {
//                 text = _originalField,
//             };
        }

        private static void AssignValue(MaterialProperty thisProperty, SerializedProperty valProp, string bucketName)
        {

            switch (thisProperty.propertyType)
            {
                case ShaderPropertyType.Color:
                    thisProperty.colorValue = valProp.colorValue;
                    break;
                case ShaderPropertyType.Vector:
                    thisProperty.vectorValue = valProp.vector4Value;
                    break;
                case ShaderPropertyType.Float:
                case ShaderPropertyType.Range:
                    if (bucketName == BucketInts)
                    {
                        thisProperty.floatValue = valProp.intValue;
                    }
                    else
                    {
                        thisProperty.floatValue = valProp.floatValue;
                    }
                    break;
                case ShaderPropertyType.Texture:
                    thisProperty.textureValue = valProp.FindPropertyRelative("m_Texture")?.objectReferenceValue as Texture;
                    Vector2 scale = valProp.FindPropertyRelative("m_Scale")?.vector2Value ?? Vector2.one;
                    Vector2 offset = valProp.FindPropertyRelative("m_Offset")?.vector2Value ?? Vector2.zero;
                    thisProperty.textureScaleAndOffset = new Vector4(scale.x, scale.y, offset.x, offset.y);
                    break;
                case ShaderPropertyType.Int:
                    if (bucketName == BucketFloats)
                    {
                        thisProperty.intValue = (int) valProp.floatValue;
                    }
                    else
                    {
                        thisProperty.intValue = valProp.intValue;
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(thisProperty.propertyType), thisProperty.propertyType, null);
            }
        }

        public virtual void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            // ReSharper disable once InvertIf
            if (propsLookup.TryGetValue(_propName, out MaterialProperty prop))
            {
                foreach (FormerlySerializedAsElement element in _targetToElement.Values)
                {
                    element.TickProp(prop);
                }
            }
        }
    }
}
#endif
