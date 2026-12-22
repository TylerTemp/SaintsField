#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.CustomMaterialEditor
{
    public readonly struct ShaderNumberSpec
    {
        public readonly bool IsProp;
        public readonly float ConstantValue;
        public readonly string PropName;

        private ShaderNumberSpec(bool isProp, float constantValue, string propName)
        {
            IsProp = isProp;
            ConstantValue = constantValue;
            PropName = propName;
        }

        public static ShaderNumberSpec Parse(string raw)
        {
            string trimmed = raw?.Trim() ?? "";
            if (trimmed.StartsWith("_", StringComparison.Ordinal))
            {
                if (float.TryParse("-" + trimmed.Substring(1), NumberStyles.Float, CultureInfo.InvariantCulture, out float negValue)
                    && !float.IsNaN(negValue)
                    && !float.IsInfinity(negValue))
                {
                    return new ShaderNumberSpec(false, negValue, null);
                }

                return new ShaderNumberSpec(true, 0f, trimmed);
            }

            if (float.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
                && !float.IsNaN(value)
                && !float.IsInfinity(value))
            {
                return new ShaderNumberSpec(false, value, null);
            }

            return new ShaderNumberSpec(true, 0f, trimmed);
        }

        public (bool ok, float value, string error) Resolve(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (!IsProp)
            {
                return (true, ConstantValue, "");
            }

            if (!propsLookup.TryGetValue(PropName, out MaterialProperty boundProp))
            {
                return (false, 0f, $"Property `{PropName}` not found");
            }

            switch (boundProp.propertyType)
            {
                case ShaderPropertyType.Int:
                    return (true, boundProp.intValue, "");
                case ShaderPropertyType.Float:
                case ShaderPropertyType.Range:
                    return (true, boundProp.floatValue, "");
                default:
                    return (false, 0f, $"Property `{PropName}` must be Int, Float, or Range, got {boundProp.propertyType}");
            }
        }
    }

#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class Utils
    {
        #region MaterialProperty internals

        private static readonly Type PropertyDataType =
            typeof(MaterialProperty).GetNestedType("PropertyData", BindingFlags.NonPublic);
        private static readonly FieldInfo StackField =
            typeof(MaterialProperty).GetField("s_PropertyStack", BindingFlags.NonPublic | BindingFlags.Static);
        private static readonly FieldInfo CopyPasteCacheField =
            typeof(MaterialProperty).GetField("s_CopyPasteCache", BindingFlags.NonPublic | BindingFlags.Static);
        private static readonly MethodInfo MergeStackMethod =
            PropertyDataType?.GetMethod("MergeStack", BindingFlags.NonPublic | BindingFlags.Static);
        private static readonly MethodInfo DoRegularMenuMethod =
            PropertyDataType?.GetMethod("DoRegularMenu", BindingFlags.NonPublic | BindingFlags.Static);
        private static readonly MethodInfo DoLockPropertiesMenuMethod =
            PropertyDataType?.GetMethod("DoLockPropertiesMenu", BindingFlags.NonPublic | BindingFlags.Static);
        private static readonly MethodInfo GotoLockOriginMethod =
            PropertyDataType?.GetMethod("GotoLockOriginAction", BindingFlags.NonPublic | BindingFlags.Static);
        private static readonly MethodInfo InitMethod =
            PropertyDataType?.GetMethod("Init", BindingFlags.Public | BindingFlags.Instance);

        private const BindingFlags DataFieldFlags =
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        private static readonly FieldInfo DataPropertyField = PropertyDataType?.GetField("property", DataFieldFlags);
        private static readonly FieldInfo DataSerializedPropertyField = PropertyDataType?.GetField("serializedProperty", DataFieldFlags);
        private static readonly FieldInfo DataTargetsField = PropertyDataType?.GetField("targets", DataFieldFlags);
        private static readonly FieldInfo DataStartYField = PropertyDataType?.GetField("startY", DataFieldFlags);
        private static readonly FieldInfo DataPositionField = PropertyDataType?.GetField("position", DataFieldFlags);
        private static readonly FieldInfo DataAllowLockingField = PropertyDataType?.GetField("allowLocking", DataFieldFlags);

        private static readonly bool Ready =
            PropertyDataType != null
            && StackField != null
            && CopyPasteCacheField != null
            && MergeStackMethod != null
            && DoRegularMenuMethod != null
            && DoLockPropertiesMenuMethod != null
            && GotoLockOriginMethod != null
            && InitMethod != null
            && DataPropertyField != null
            && DataSerializedPropertyField != null
            && DataTargetsField != null
            && DataStartYField != null
            && DataPositionField != null
            && DataAllowLockingField != null;

        #endregion


        public static string ToXml(string dsl) => ShaderRichTextDsl.ToXml(dsl);

        public static IEnumerable<RichTextDrawer.RichTextChunk> XmlToChunks(string xml, string label) =>
            RichTextDrawer.ParseRichXmlWithProvider(xml, new RichTextDrawer.EmptyRichTextTagProvider(label));

        public static string XmlToUnityRichText(string xml, string label)
        {
            StringBuilder result = new StringBuilder(xml.Length);
            foreach (RichTextDrawer.RichTextChunk chunk in XmlToChunks(xml, label))
            {
                if (!chunk.IsIcon)
                {
                    result.Append(chunk.Content);
                }
            }

            return result.ToString();
        }

        public static string ToRichText(string dsl, string label) => XmlToUnityRichText(ToXml(dsl), label);

        public static void PopulateMaterialPropertyMenu(ContextualMenuPopulateEvent evt, MaterialProperty prop, bool lockMenusOnly = false)
        {
            if (!Ready)
            {
                return;
            }

            IList stack = (IList)StackField.GetValue(null);

            #region PropertyData
            object data = Activator.CreateInstance(PropertyDataType);
            DataPropertyField.SetValue(data, prop);
            DataSerializedPropertyField.SetValue(data, Enum.ToObject(DataSerializedPropertyField.FieldType, 0));
            DataTargetsField.SetValue(data, prop.targets);
            DataStartYField.SetValue(data, -1f);
            DataPositionField.SetValue(data, Rect.zero);
            InitMethod.Invoke(data, null);
            stack.Add(data);
            #endregion

            try
            {
                object[] mergeArgs = { false, false, false };
                MergeStackMethod.Invoke(null, mergeArgs);
                bool lockedInChildren = (bool)mergeArgs[0];
                bool lockedByAncestor = (bool)mergeArgs[1];
                bool overriden = (bool)mergeArgs[2];

                Object[] targets = prop.targets;
                bool allowLocking = (bool)DataAllowLockingField.GetValue(data);

                GenericMenu menu = new GenericMenu();
                if (lockedByAncestor)
                {
                    if (targets.Length != 1)
                    {
                        return;
                    }

                    menu.AddItem(new GUIContent("See lock origin"), false,
                        () => GotoLockOriginMethod.Invoke(null, new object[] { targets }));
                }
                else if (GUI.enabled)
                {
                    CopyPasteCacheField.SetValue(null, prop);
                    if (!lockMenusOnly)
                    {
                        DoRegularMenuMethod.Invoke(null, new object[] { menu, overriden, targets });
                    }

                    DoLockPropertiesMenuMethod.Invoke(null,
                        new object[] { menu, !lockedInChildren, targets, allowLocking });
                }

                if (menu.GetItemCount() > 0)
                {
                    UIToolkitUtils.GenericMenuDynamicConverter.ConvertGenericMenuToDropdownMenu(menu, evt.menu);
                }
            }
            finally
            {
                if (stack.Count > 0)
                {
                    stack.RemoveAt(stack.Count - 1);
                }
            }
        }

        public static bool IsLockedProperty(MaterialEditor editor, MaterialProperty property)
        {
            int id = Shader.PropertyToID(property.name);

            foreach (Material mat in property.targets.Cast<Material>())
            {
                if (mat == null)
                {
                    continue;
                }
                bool locked = mat.IsPropertyLocked(id);
                return locked;
            }

            return false;
        }

        public static bool ToggleLockedProperty(MaterialEditor editor, MaterialProperty property)
        {
            int id = Shader.PropertyToID(property.name);

            bool toValue = !IsLockedProperty(editor, property);
            foreach (Material mat in property.targets.Cast<Material>())
            {
                if (mat == null)
                {
                    continue;
                }
                mat.SetPropertyLock(id, toValue);
            }

            return toValue;
        }

        public static MaterialPropertyDrawer CreateDrawer(Type klass, string attrArgs)
        {
            try
            {
                if (string.IsNullOrEmpty(attrArgs))
                {
                    return Activator.CreateInstance(klass) as MaterialPropertyDrawer;
                }

                string[] argStrings = attrArgs.Split(',');
                object[] args = new object[argStrings.Length];
                for (int i = 0; i < argStrings.Length; i++)
                {
                    string arg = argStrings[i].Trim();
                    args[i] = float.TryParse(arg, NumberStyles.Float,
                        CultureInfo.InvariantCulture.NumberFormat, out float f)
                        ? f
                        : arg;
                }

                return Activator.CreateInstance(klass, args) as MaterialPropertyDrawer;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
#endif
