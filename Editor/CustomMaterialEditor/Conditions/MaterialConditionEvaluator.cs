#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SaintsField.Editor.CustomMaterialEditor.Conditions
{
    public static class MaterialConditionEvaluator
    {
        public static (bool shown, bool disabled) Evaluate(
            IReadOnlyList<MaterialConditionAttr> conditions,
            Material material,
            IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            List<bool> showResults = new List<bool>();
            bool disable = false;
            bool enable = true;

            foreach (MaterialConditionAttr condition in conditions)
            {
                bool all = true;
                bool any = false;

                foreach (MaterialConditionTarget target in condition.Targets)
                {
                    #region EvaluateOneTarget

                    bool targetResult;
                    switch (target.Source)
                    {
                        case EMaterialConditionSource.Texture:
                        {
                            bool found = propsLookup.TryGetValue(target.Name, out MaterialProperty prop);
                            targetResult = found
                                           && prop.propertyType == ShaderPropertyType.Texture
                                           && prop.textureValue != null;
#if SAINTSFIELD_DEBUG
                            if (!found)
                            {
                                Debug.LogWarning($"property `{target.Name}` not found on {material}, read as false");
                            }
                            else if (prop.propertyType != ShaderPropertyType.Texture)
                            {
                                Debug.LogWarning($"property `{target.Name}` is {prop.propertyType}, not Texture, read as false");
                            }
#endif
                        }
                            break;
                        case EMaterialConditionSource.Keyword:
                            targetResult = material.IsKeywordEnabled(target.Name);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(target.Source), target.Source, null);
                    }
                    #endregion

                    all &= targetResult;
                    any |= targetResult;
                }

                switch (condition.Kind)
                {
                    case EMaterialConditionKind.Show:
                        showResults.Add(all);
                        break;
                    case EMaterialConditionKind.Hide:
                        showResults.Add(!any);
                        break;
                    case EMaterialConditionKind.Disable:
                        if (all)
                        {
                            disable = true;
                        }
                        break;
                    case EMaterialConditionKind.Enable:
                        if (!any)
                        {
                            enable = false;
                        }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(condition.Kind), condition.Kind, null);
                }
            }

            bool shown = showResults.Count == 0 || showResults.Any(each => each);
            return (shown, disable || !enable);
        }
    }
}
#endif
