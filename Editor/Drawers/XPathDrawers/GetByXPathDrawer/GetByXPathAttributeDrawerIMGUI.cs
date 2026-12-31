using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using SaintsField.Interfaces;
using SaintsField.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;


namespace SaintsField.Editor.Drawers.XPathDrawers.GetByXPathDrawer
{
    public partial class GetByXPathAttributeDrawer
    {
        private sealed class GetByXPathStatusIMGUI
        {
            public UnityAction ProjectChangedHandler;
        }

        private static readonly Dictionary<string, GetByXPathStatusIMGUI> InfoCacheIMGUI =
            new Dictionary<string, GetByXPathStatusIMGUI>();

        private static GUIStyle _imageButtonStyle;
        private static Texture2D _refreshIcon;
        private static Texture2D _removeIcon;
        private static Texture2D _pickerIcon;
        private static GUIContent _refreshContent;
        private static GUIContent _removeContent;
        private static GUIContent _pickerContent;

        private static GUIStyle ImageButtonStyle => _imageButtonStyle ??= new GUIStyle(GUI.skin.button)
        {
            padding = new RectOffset(2, 2, 2, 2),
            imagePosition = ImagePosition.ImageOnly,
            alignment = TextAnchor.MiddleCenter,
        };

        private static GUIContent RefreshContent
        {
            get
            {
                _refreshIcon ??= Util.LoadResource<Texture2D>("refresh.png");
                return _refreshContent ??= new GUIContent(_refreshIcon, "Sign XPath value");
            }
        }

        private static GUIContent RemoveContent
        {
            get
            {
                _removeIcon ??= Util.LoadResource<Texture2D>("close.png");
                return _removeContent ??= new GUIContent(_removeIcon, "Sign null");
            }
        }

        private static GUIContent PickerContent
        {
            get
            {
                _pickerIcon ??= EditorGUIUtility.IconContent("d_pick_uielements").image as Texture2D;
                return _pickerContent ??= new GUIContent(_pickerIcon, "Select");
            }
        }

        protected override float GetPostFieldWidth(Rect position, SerializedProperty property, GUIContent label,
            IReadOnlyList<PropertyAttribute> allAttributes, ISaintsAttribute saintsAttribute, int index,
            FieldInfo info, object parent)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !(saintsAttribute is GetByXPathAttribute getByXPathAttribute))
            {
                return 0;
            }

            const float pickerWidth = SingleLineHeight;
            if (!TryGetKey(property, out string key))
            {
                return 0;
            }

            if (!GetByXPathUtils.SharedCache.TryGetValue(key, out GetByXPathGenericCache genericCache))
            {
                return pickerWidth;
            }

            if (!IsFirstAttribute(genericCache, saintsAttribute))
            {
                return 0;
            }

            if (GetByXPathUtils.NothingSigner(getByXPathAttribute))
            {
                return pickerWidth;
            }

            if (genericCache.Error != "")
            {
                return pickerWidth;
            }

            if (!TryGetPropertyIndex(property, out int propertyIndex) ||
                !genericCache.IndexToPropertyCache.TryGetValue(propertyIndex, out GetByXPathUtils.PropertyCache propertyCache))
            {
                return pickerWidth;
            }

            if (propertyCache.Error != "" || !propertyCache.MisMatch || !getByXPathAttribute.UseResignButton)
            {
                return pickerWidth;
            }

            return pickerWidth + SingleLineHeight;
        }

        protected override bool DrawPostFieldImGui(Rect position, Rect fullRect, SerializedProperty property,
            GUIContent label,
            ISaintsAttribute saintsAttribute,
            int index,
            IReadOnlyList<PropertyAttribute> allAttributes,
            FieldInfo info, object parent)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return false;
            }

            (string keyError, bool cacheCreated, GetByXPathGenericCache genericCache) =
                EnsureKey(property, allAttributes);
            if (keyError != "" || genericCache == null)
            {
                return false;
            }

            if (!IsFirstAttribute(genericCache, saintsAttribute))
            {
                return false;
            }

            if (!TryGetPropertyIndex(property, out int propertyIndex))
            {
                return false;
            }

            bool needsRefresh = cacheCreated ||
                                !genericCache.IndexToPropertyCache.ContainsKey(propertyIndex) ||
                                genericCache.UpdateResourceAfterTime > EditorApplication.timeSinceStartup;
            if (needsRefresh)
            {
                RefreshSharedCache(genericCache, property, info, cacheCreated);
            }

            if (genericCache.Error != "" ||
                !genericCache.IndexToPropertyCache.TryGetValue(propertyIndex, out GetByXPathUtils.PropertyCache propertyCache) ||
                propertyCache.Error != "")
            {
                return false;
            }

            GetByXPathAttribute firstAttr = genericCache.GetByXPathAttributes[0];
            Rect pickerRect = position;

            if (!GetByXPathUtils.NothingSigner(firstAttr) && propertyCache.MisMatch && firstAttr.UseResignButton)
            {
                (Rect actionButtonRect, Rect remainingRect) = RectUtils.SplitWidthRect(position, SingleLineHeight);
                pickerRect = remainingRect;
                if (GUI.Button(actionButtonRect,
                        propertyCache.TargetIsNull ? RemoveContent : RefreshContent,
                        ImageButtonStyle))
                {
                    SignPropertyAndNotify(property, propertyCache);
                }
            }

            DrawPicker(genericCache, pickerRect, property, propertyCache, info);
            return true;
        }

        private static bool TryGetKey(SerializedProperty property, out string key)
        {
            try
            {
                key = SerializedUtils.GetUniqueIdArray(property);
                return true;
            }
            catch (ObjectDisposedException)
            {
            }
            catch (NullReferenceException)
            {
            }

            key = "";
            return false;
        }

        private static bool TryGetPropertyIndex(SerializedProperty property, out int propertyIndex)
        {
            try
            {
                propertyIndex = SerializedUtils.PropertyPathIndex(property.propertyPath);
                return true;
            }
            catch (ObjectDisposedException)
            {
            }
            catch (NullReferenceException)
            {
            }

            propertyIndex = -1;
            return false;
        }

        private static bool IsFirstAttribute(GetByXPathGenericCache cache, ISaintsAttribute saintsAttribute)
        {
            return cache.GetByXPathAttributes != null &&
                   cache.GetByXPathAttributes.Count > 0 &&
                   ReferenceEquals(cache.GetByXPathAttributes[0], saintsAttribute);
        }

        private static (string error, bool created, GetByXPathGenericCache cache) EnsureKey(
            SerializedProperty property, IReadOnlyList<PropertyAttribute> allAttributes)
        {
            if (!TryGetKey(property, out string key))
            {
                return ("Property is disposed", false, null);
            }

            bool created = false;
            if (!GetByXPathUtils.SharedCache.TryGetValue(key, out GetByXPathGenericCache genericCache))
            {
                GetByXPathUtils.SharedCache[key] = genericCache = new GetByXPathGenericCache
                {
                    Error = "",
                    GetByXPathAttributes = allAttributes.OfType<GetByXPathAttribute>().ToArray(),
                    UpdateResourceAfterTime = double.MinValue,
                };
                created = true;
            }
            else if (genericCache.GetByXPathAttributes == null || genericCache.GetByXPathAttributes.Count == 0)
            {
                genericCache.GetByXPathAttributes = allAttributes.OfType<GetByXPathAttribute>().ToArray();
            }

            EnsureWatcher(property, key);
            return ("", created, genericCache);
        }

        private static void EnsureWatcher(SerializedProperty property, string key)
        {
            if (InfoCacheIMGUI.ContainsKey(key))
            {
                return;
            }

            GetByXPathStatusIMGUI status = new GetByXPathStatusIMGUI();
            void ProjectChangedHandler()
            {
                if (!GetByXPathUtils.SharedCache.TryGetValue(key, out GetByXPathGenericCache cache))
                {
                    return;
                }

                double curTime = EditorApplication.timeSinceStartup;
                if (cache.UpdateResourceAfterTime <= curTime)
                {
                    cache.UpdateResourceAfterTime = EditorApplication.timeSinceStartup + 0.5;
                }
            }

            status.ProjectChangedHandler = ProjectChangedHandler;
            InfoCacheIMGUI[key] = status;
            SaintsEditorApplicationChanged.OnAnyEvent.AddListener(ProjectChangedHandler);

            NoLongerInspectingWatch(property.serializedObject.targetObject, $"{key}__GetByXPath_IMGUI", () =>
            {
                SaintsEditorApplicationChanged.OnAnyEvent.RemoveListener(status.ProjectChangedHandler);
                InfoCacheIMGUI.Remove(key);
                GetByXPathUtils.SharedCache.Remove(key);
            });
        }

        private void RefreshSharedCache(GetByXPathGenericCache genericCache, SerializedProperty property,
            FieldInfo info, bool isFirstTime)
        {
            UpdateSharedCacheBase(genericCache, property, info);
            genericCache.UpdateResourceAfterTime = double.MinValue;
            if (genericCache.Error != "")
            {
                return;
            }

            UpdateSharedCacheSource(genericCache, property, info);
            foreach (string msg in UpdateSharedCacheSetValue(genericCache, isFirstTime, property))
            {
                Toast.Success(msg);
            }
        }

        private void DrawPicker(GetByXPathGenericCache genericCache, Rect position,
            SerializedProperty property, GetByXPathUtils.PropertyCache propertyCache, FieldInfo info)
        {
            if (GUI.Button(position, PickerContent, ImageButtonStyle))
            {
                OpenPicker(property, info, genericCache.GetByXPathAttributes,
                    genericCache.ExpectedType, genericCache.ExpectedInterface,
                    newValue => SignPickedValue(genericCache, property, propertyCache, newValue),
                    propertyCache.Parent);
            }
        }

        private void SignPickedValue(GetByXPathGenericCache genericCache, SerializedProperty property,
            GetByXPathUtils.PropertyCache propertyCache, object newValue)
        {
            (string error, object oldValue) = GetCurValue(property, propertyCache.MemberInfo, propertyCache.Parent);
            if (error != "" || Util.GetIsEqual(oldValue, newValue))
            {
                return;
            }

            GetByXPathUtils.PropertyCache selection = new GetByXPathUtils.PropertyCache
            {
                SerializedProperty = property,
                MemberInfo = propertyCache.MemberInfo,
                Parent = propertyCache.Parent,
                OriginalValue = oldValue,
                TargetValue = newValue,
                TargetIsNull = RuntimeUtil.IsNull(newValue),
            };
            if (DoSignPropertyCache(selection) != string.Empty)
            {
                property.serializedObject.ApplyModifiedProperties();
                // Recompute matches for all slots on the next draw.
                genericCache.IndexToPropertyCache.Clear();
                TriggerChangedIMGUI(property, newValue);
            }
        }

        private void SignPropertyAndNotify(SerializedProperty property, GetByXPathUtils.PropertyCache propertyCache)
        {
            if (DoSignPropertyCache(propertyCache) == string.Empty)
            {
                return;
            }

            propertyCache.SerializedProperty.serializedObject.ApplyModifiedProperties();
            TriggerChangedIMGUI(property, propertyCache.TargetValue);
        }

        protected override bool WillDrawBelow(SerializedProperty property,
            IReadOnlyList<PropertyAttribute> allAttributes, ISaintsAttribute saintsAttribute,
            int index,
            FieldInfo info,
            object parent)
        {
            string content = GetBelowMessage(property, saintsAttribute);
            return !string.IsNullOrEmpty(content);
        }

        protected override float GetBelowExtraHeight(SerializedProperty property, GUIContent label, float width,
            IReadOnlyList<PropertyAttribute> allAttributes,
            ISaintsAttribute saintsAttribute,
            int index,
            FieldInfo info, object parent)
        {
            string content = GetBelowMessage(property, saintsAttribute);
            return string.IsNullOrEmpty(content)
                ? 0
                : ImGuiHelpBox.GetHeight(content, width, MessageType.Error);
        }

        protected override Rect DrawBelow(Rect position, SerializedProperty property, GUIContent label,
            ISaintsAttribute saintsAttribute,
            int index,
            IReadOnlyList<PropertyAttribute> allAttributes,
            FieldInfo info, object parent)
        {
            string content = GetBelowMessage(property, saintsAttribute);
            return string.IsNullOrEmpty(content)
                ? position
                : ImGuiHelpBox.Draw(position, content, MessageType.Error);
        }

        private static string GetBelowMessage(SerializedProperty property,
            ISaintsAttribute saintsAttribute)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return "";
            }

            if (!TryGetKey(property, out string key) ||
                !GetByXPathUtils.SharedCache.TryGetValue(key, out GetByXPathGenericCache genericCache))
            {
                return "";
            }

            if (genericCache.Error != "")
            {
                return genericCache.Error;
            }

            if (!IsFirstAttribute(genericCache, saintsAttribute) ||
                !TryGetPropertyIndex(property, out int propertyIndex) ||
                !genericCache.IndexToPropertyCache.TryGetValue(propertyIndex, out GetByXPathUtils.PropertyCache propertyCache))
            {
                return "";
            }

            return propertyCache.Error;
        }
    }
}
