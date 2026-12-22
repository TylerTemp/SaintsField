using System;
using System.Collections.Generic;
using System.Reflection;
using SaintsField.Editor.AutoValidator;
using SaintsField.Editor.Core;
using UnityEditor;
using UnityEngine;


namespace SaintsField.Editor.Drawers.LayerDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.AttributePriority)]
#endif
    [CustomPropertyDrawer(typeof(LayerAttribute), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class LayerAttributeDrawer: SaintsPropertyDrawer
    {
        private static string GetErrorMessage(SerializedProperty property)
        {
            IReadOnlyList<LayerUtils.LayerInfo> allLayers = LayerUtils.GetAllLayers();

            // ReSharper disable once SwitchStatementHandlesSomeKnownEnumValuesWithDefault
            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                {
                    int curValue = property.intValue;
                    // ReSharper disable once LoopCanBeConvertedToQuery
                    foreach (LayerUtils.LayerInfo layerInfo in allLayers)
                    {
                        // ReSharper disable once InvertIf
                        if(layerInfo.Value == curValue)
                        {
                            return string.Empty;
                        }
                    }
                    return $"Layer {curValue} is not a valid layer number";
                }
                case SerializedPropertyType.String:
                {
                    string curName = property.stringValue;
                    if (string.IsNullOrEmpty(curName))
                    {
                        return string.Empty;
                    }
                    // ReSharper disable once LoopCanBeConvertedToQuery
                    foreach (LayerUtils.LayerInfo layerInfo in allLayers)
                    {
                        // ReSharper disable once InvertIf
                        if(layerInfo.Name == curName)
                        {
                            return string.Empty;
                        }
                    }
                    return $"Layer {curName} is not a valid layer name";
                }
                case SerializedPropertyType.LayerMask:
                {
                    int curMask = property.intValue;
                    // ReSharper disable once LoopCanBeConvertedToQuery
                    foreach (LayerUtils.LayerInfo layerInfo in allLayers)
                    {
                        // ReSharper disable once InvertIf
                        if(layerInfo.Mask == curMask)
                        {
                            return string.Empty;
                        }
                    }

                    return $"Layer {curMask} is not a valid single layer";
                }
                default:
                    return $"Layer {property.propertyType} is not a supported type ({property.propertyPath})";
            }
        }

        [AutoValidator(typeof(LayerAttribute))]
        public static ValidationCheck AutoRunFix(PropertyAttribute propertyAttribute, IReadOnlyList<PropertyAttribute> allAttributes,
            SerializedProperty property, MemberInfo memberInfo, object parent)
        {

            string errorMessage;
            try
            {
                errorMessage = GetErrorMessage(property);
            }
            catch (Exception e)
            {
                return new ValidationCheck
                {
                    executeErrorMessage = e.Message,
                };
            }
            if (string.IsNullOrEmpty(errorMessage))
            {
                return null;
            }

            return new ValidationCheck
            {
                validateMessage = errorMessage,
            };
        }
    }
}
