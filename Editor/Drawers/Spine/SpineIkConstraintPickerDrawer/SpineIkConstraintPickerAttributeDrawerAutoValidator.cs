using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.AutoValidator;
using SaintsField.Spine;
using Spine;
using Spine.Unity;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.Drawers.Spine.SpineIkConstraintPickerDrawer
{
    public partial class SpineIkConstraintPickerAttributeDrawer
    {
        [AutoValidator(typeof(SpineIkConstraintPickerAttribute))]
        public static AutoValidatorFixerResult AutoRunFix(PropertyAttribute propertyAttribute, IReadOnlyList<PropertyAttribute> allAttributes,
            SerializedProperty property, MemberInfo memberInfo, object parent)
        {
            if (string.IsNullOrEmpty(property.stringValue))
            {
                return null;
            }

            SpineBonePickerAttribute spineBonePickerAttribute = allAttributes.OfType<SpineBonePickerAttribute>().First();

            (string error, SkeletonDataAsset skeletonDataAsset) = SpineUtils.GetSkeletonDataAsset(spineBonePickerAttribute.SkeletonTarget, property, memberInfo,
                parent);
            if (error != "")
            {
                return new AutoValidatorFixerResult
                {
                    CanFix = false,
                    Error = "",
                    ExecError = error,
                };
            }

            SkeletonData skeletonData = skeletonDataAsset.GetSkeletonData(false);
            if (skeletonData == null)
            {
                return new AutoValidatorFixerResult
                {
                    CanFix = false,
                    Error = "",
                    ExecError = error,
                };
            }

            HashSet<string> foundNames = new HashSet<string>();

            foreach (IkConstraintData ikConstraint in GetIkConstraintData(skeletonData))
            {
                string ikConstraintName = ikConstraint.Name;
                if (ikConstraintName == property.stringValue)
                {
                    return null;
                }

                foundNames.Add(ikConstraintName);
            }

            return new AutoValidatorFixerResult
            {
                CanFix = false,
                ExecError = "",
                Error = $"{property.stringValue} not found. Options are: {string.Join(", ", foundNames)}",
            };
        }

        private static IEnumerable<IkConstraintData> GetIkConstraintData(SkeletonData skeletonData)
        {
#if SAINTSFIELD_SPINE_UNITY_4_3_0_OR_NEWER
            return SpineUtils.GetConstraintData<IkConstraintData>(skeletonData);
#else
            for (int i = 0; i < skeletonData.IkConstraints.Count; i++)
            {
                yield return skeletonData.IkConstraints.Items[i];
            }
#endif
        }
    }
}
