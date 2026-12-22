using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.Drawers.HandleDrawers.SphereHandleCapDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.WrapperPriority)]
#endif
    [CustomPropertyDrawer(typeof(SphereHandleCapAttribute), true)]
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public partial class SphereHandleCapAttributeDrawer: SaintsPropertyDrawer
    {
        private class SphereInfo
        {
            public SphereHandleCapAttribute SphereHandleCapAttribute;
            public SerializedProperty SerializedProperty;
            public MemberInfo MemberInfo;
            public object Parent;

            public IReadOnlyList<SphereHandleCapShowIfAttribute> ShowHideAttributes;

            public string Error;
            public Util.TargetWorldPosInfo TargetWorldPosInfo;
            public Transform SpaceTransform;
            public Renderer[] SpaceRenderers;

            public float Radius;
            public Color Color;
            public Vector3 Center;

            public string Id;
        }

        private static SphereInfo CreateSphereInfo(SphereHandleCapAttribute sphereHandleCapAttribute, SerializedProperty serializedProperty, MemberInfo memberInfo, object parent, IReadOnlyList<Attribute> allAttributes)
        {
            return new SphereInfo
            {
                Error = "",

                SphereHandleCapAttribute = sphereHandleCapAttribute,
                SerializedProperty = serializedProperty,
                MemberInfo = memberInfo,
                Parent = parent,
                ShowHideAttributes = allAttributes.OfType<SphereHandleCapShowIfAttribute>().ToArray(),
                Radius = sphereHandleCapAttribute.Radius,
                Color = sphereHandleCapAttribute.Color,
                // TargetWorldPosInfo = Util.GetPropertyTargetWorldPosInfoSpace(drawWireDiscAttribute.Space, serializedProperty, memberInfo, parent),

                Id = SerializedUtils.GetUniqueId(serializedProperty),
            };
        }

        private static void OnSceneGUIInternal(SceneView _, SphereInfo sphereInfo)
        {
            if (!HandleVisibility.IsShowByCondition(sphereInfo.ShowHideAttributes, sphereInfo.SerializedProperty, sphereInfo.MemberInfo, sphereInfo.Parent))
            {
                return;
            }

            UpdateSphereInfo(sphereInfo);

            if (!string.IsNullOrEmpty(sphereInfo.TargetWorldPosInfo.Error))
            {
                HandleVisibility.SetOutView(sphereInfo.Id);
                return;
            }

            HandleVisibility.SetInView(sphereInfo.Id, sphereInfo.SerializedProperty.propertyPath, sphereInfo.SerializedProperty.serializedObject.targetObject.name, EditorGUIUtility.IconContent("PreMatSphere").image as Texture2D);

            if (HandleVisibility.IsHidden(sphereInfo.Id))
            {
                return;
            }

            // using(new GiamosColorScoop(sphereInfo.Color))
            // {
            //     Gizmos.DrawSphere(sphereInfo.Center, sphereInfo.Radius);
            // }
            // Handles.Draw
            using(new HandleColorScoop(sphereInfo.Color))
            {
                Handles.SphereHandleCap(
                    0,
                    sphereInfo.Center,
                    Quaternion.identity,
                    sphereInfo.Radius,
                    EventType.Repaint
                );
            }
        }

        private static void UpdateSphereInfo(SphereInfo sphereInfo)
        {
            Type rawType = sphereInfo.MemberInfo is FieldInfo fi
                ? fi.FieldType
                : ((PropertyInfo)sphereInfo.MemberInfo).PropertyType;
            Type fieldType = SerializedUtils.IsArrayOrDirectlyInsideArray(sphereInfo.SerializedProperty)? ReflectUtils.GetElementType(rawType): rawType;
            bool filedIsNumber = fieldType == typeof(float) || fieldType == typeof(double) || fieldType == typeof(int) || fieldType == typeof(long) || fieldType == typeof(short);

            if(filedIsNumber)
            {
                // ReSharper disable once ConvertSwitchStatementToSwitchExpression
                // ReSharper disable once SwitchStatementHandlesSomeKnownEnumValuesWithDefault
                switch (sphereInfo.SerializedProperty.propertyType)
                {
                    case SerializedPropertyType.Integer:
                        sphereInfo.Radius = sphereInfo.SerializedProperty.intValue;
                        break;
                    case SerializedPropertyType.Float:
                        sphereInfo.Radius = sphereInfo.SerializedProperty.floatValue;
                        break;
#if UNITY_2021_2_OR_NEWER
                    case SerializedPropertyType.Enum:
                        sphereInfo.Radius = sphereInfo.SerializedProperty.enumValueFlag;
                        break;
#endif
                    default:
                        throw new ArgumentOutOfRangeException(nameof(sphereInfo.SerializedProperty.propertyType), sphereInfo.SerializedProperty.propertyType, null);
                }

            }
            else if(!string.IsNullOrEmpty(sphereInfo.SphereHandleCapAttribute.RadiusCallback))
            {
                (string error, MemberInfo _, float result) = Util.GetOf(sphereInfo.SphereHandleCapAttribute.RadiusCallback, sphereInfo.SphereHandleCapAttribute.Radius, sphereInfo.SerializedProperty, sphereInfo.MemberInfo, sphereInfo.Parent, null);
                if (error != "")
                {
#if SAINTSFIELD_DEBUG
                    Debug.LogError(error);
#endif
                    sphereInfo.Error = error;
                    return;
                }

                sphereInfo.Radius = result;
            }

            if (!string.IsNullOrEmpty(sphereInfo.SphereHandleCapAttribute.ColorCallback))
            {
                (string error, MemberInfo _, Color result) = Util.GetOf(sphereInfo.SphereHandleCapAttribute.ColorCallback, sphereInfo.SphereHandleCapAttribute.Color, sphereInfo.SerializedProperty, sphereInfo.MemberInfo, sphereInfo.Parent, null);
                if (error != "")
                {
#if SAINTSFIELD_DEBUG
                    Debug.LogError(error);
#endif
                    sphereInfo.Error = error;
                    return;
                }

                // wireDiscInfo.Error = "";
                sphereInfo.Color = result;
            }

            if (!sphereInfo.TargetWorldPosInfo.IsTransform)
            {
                if(filedIsNumber)
                {
                    UpdateSphereInfoSpaceTrans(sphereInfo);
                    if (sphereInfo.Error != "")
                    {
#if SAINTSFIELD_DEBUG
                        Debug.LogError(sphereInfo.Error);
#endif
                        return;
                    }

                    sphereInfo.TargetWorldPosInfo = new Util.TargetWorldPosInfo
                    {
                        Error = "",
                        IsTransform = true,
                        Transform = sphereInfo.SpaceTransform,
                        Renderers = sphereInfo.SpaceRenderers,
                    };
                }
                else
                {
                    sphereInfo.TargetWorldPosInfo = Util.GetPropertyTargetWorldPosInfoSpace(
                        sphereInfo.SphereHandleCapAttribute.Space, sphereInfo.SerializedProperty,
                        sphereInfo.MemberInfo, sphereInfo.Parent);
                    if (sphereInfo.TargetWorldPosInfo.Error != "")
                    {
                        // Debug.Log(wireDiscInfo.TargetWorldPosInfo.Error);
                        sphereInfo.Error = sphereInfo.TargetWorldPosInfo.Error;
#if SAINTSFIELD_DEBUG
                        Debug.LogError(sphereInfo.Error);
#endif
                        return;
                    }
                }
            }

            // Debug.Log(wireDiscInfo.TargetWorldPosInfo.IsTransform);
            Vector3 center = sphereInfo.TargetWorldPosInfo.IsTransform
                ? Util.GetHandleCenter(sphereInfo.TargetWorldPosInfo.Transform,
                    sphereInfo.TargetWorldPosInfo.Renderers)
                : sphereInfo.TargetWorldPosInfo.WorldPos;

            Vector3 positionOffset = sphereInfo.SphereHandleCapAttribute.PosOffset;
            if (!string.IsNullOrEmpty(sphereInfo.SphereHandleCapAttribute.PosOffsetCallback))
            {
                (string error, MemberInfo _, Vector3 result) = Util.GetOf(sphereInfo.SphereHandleCapAttribute.PosOffsetCallback, positionOffset, sphereInfo.SerializedProperty, sphereInfo.MemberInfo, sphereInfo.Parent, null);
                if (error != "")
                {
#if SAINTSFIELD_DEBUG
                    Debug.LogError(error);
#endif
                    sphereInfo.Error = error;
                    return;
                }

                // wireDiscInfo.Error = "";
                positionOffset = result;
            }

            Vector3 scale = Vector3.one;
            if(sphereInfo.SphereHandleCapAttribute.Space != null && positionOffset.sqrMagnitude > Mathf.Epsilon)
            {
                if (sphereInfo.TargetWorldPosInfo.IsTransform)
                {
                    scale = HandleUtils.GetLocalToWorldScale(sphereInfo.TargetWorldPosInfo.Transform);
                }
                else
                {
                    UpdateSphereInfoSpaceTrans(sphereInfo);
                    if (sphereInfo.Error != "")
                    {
#if SAINTSFIELD_DEBUG
                        Debug.LogError(sphereInfo.Error);
#endif
                        return;
                    }
                    scale = HandleUtils.GetLocalToWorldScale(sphereInfo.SpaceTransform);
                }
            }

            sphereInfo.Center = center + Vector3.Scale(positionOffset, scale);
            sphereInfo.Error = "";
        }

        private static void UpdateSphereInfoSpaceTrans(SphereInfo sphereInfo)
        {
            if (sphereInfo.SpaceTransform != null)
            {
                return;
            }

            (string error, Transform trans) = HandleUtils.GetSpaceTransformCheckingTarget(sphereInfo.TargetWorldPosInfo,
                sphereInfo.SphereHandleCapAttribute.Space, sphereInfo.SerializedProperty, sphereInfo.MemberInfo,
                sphereInfo.Parent);

            if (error != "")
            {
                sphereInfo.Error = error;
                return;
            }

            sphereInfo.SpaceTransform = trans;
            sphereInfo.SpaceRenderers = trans.GetComponentsInChildren<Renderer>(includeInactive: false);
        }
    }
}
