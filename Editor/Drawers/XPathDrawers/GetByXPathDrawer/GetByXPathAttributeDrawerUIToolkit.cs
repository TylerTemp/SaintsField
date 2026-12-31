#if UNITY_2021_3_OR_NEWER
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Core;
using SaintsField.Editor.Utils;
using SaintsField.Editor.Utils.SaintsObjectPickerWindow;
using SaintsField.Interfaces;
using SaintsField.Utils;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.Drawers.XPathDrawers.GetByXPathDrawer
{
    public partial class GetByXPathAttributeDrawer
    {
        // private static string ClassArrayContainer(SerializedProperty property, int index) => $"{property.propertyPath}_{index}__GetByXPath";
        private static string ClassContainer(SerializedProperty property) => $"{property.propertyPath}__GetByXPath";
        // private static string ClassAttributesContainer(SerializedProperty property) => $"{property.propertyPath}__GetByXPath_Attributes";
        private static string NameContainer(SerializedProperty property, int index) => $"{property.propertyPath}_{index}__GetByXPath";

        private static string NameHelpBox(SerializedProperty property, int index) => $"{property.propertyPath}_{index}__GetByXPath_HelpBox";
        private SaintsObjectPickerWindowUIToolkit _saintsObjectPickerWindowUIToolkit;
        private IEnumerator _enumeratorResources;

        protected override VisualElement CreatePostFieldUIToolkit(SerializedProperty property,
            ISaintsAttribute saintsAttribute, int index, VisualElement container, FieldInfo info, object parent)
        {
            GetByXPathButtons root = new GetByXPathButtons
            {
                name = NameContainer(property, index),
            };
            GetByXPathButtons.ShowButton(root.RefreshButton, false);
            GetByXPathButtons.ShowButton(root.RemoveButton, false);
            GetByXPathButtons.ShowButton(root.SelectorButton, false);
            root.AddToClassList(ClassContainer(property));
            root.AddToClassList(ClassAllowDisable);

            return root;
        }

        protected override VisualElement CreateBelowUIToolkit(SerializedProperty property,
            ISaintsAttribute saintsAttribute, int index, IReadOnlyList<Attribute> allAttributes,
            VisualElement container, FieldInfo info, object parent)
        {
            HelpBox helpBox = new HelpBox("", HelpBoxMessageType.Error)
            {
                style =
                {
                    display = DisplayStyle.None,
                },
                name = NameHelpBox(property, index),
            };
            // Debug.Log(helpBox.name);
            helpBox.AddToClassList(ClassAllowDisable);
            return helpBox;
        }

        protected static HelpBox GetHelpBox(VisualElement container, SerializedProperty property, int index) => container.Q<HelpBox>(name: NameHelpBox(property, index));

        private SaintsObjectPickerWindowUIToolkit _objectPickerWindowUIToolkit;
        private List<SaintsObjectPickerWindowUIToolkit.ObjectInfo> _assetsObjectInfos = new List<SaintsObjectPickerWindowUIToolkit.ObjectInfo>();
        private List<SaintsObjectPickerWindowUIToolkit.ObjectInfo> _sceneObjectInfos = new List<SaintsObjectPickerWindowUIToolkit.ObjectInfo>();

        protected override void OnAwakeUIToolkit(SerializedProperty property, ISaintsAttribute saintsAttribute,
            int index, IReadOnlyList<Attribute> allAttributes, VisualElement container,
            Action<object> onValueChangedCallback, FieldInfo info, object parent)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                GetByXPathUtils.SharedCache.Clear();
                return;
            }

            string arrayRemovedKey;
            try
            {
                arrayRemovedKey = SerializedUtils.GetUniqueIdArray(property);
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch(NullReferenceException)
            {
                return;
            }

            // watch selection
            Object curInspectingTarget = property.serializedObject.targetObject;
            container.RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                // ReSharper disable once InvertIf
                if (Array.IndexOf(Selection.objects, curInspectingTarget) == -1)
                {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_GET_BY_XPATH
                    Debug.Log($"#GetByXPath# CleanUp {arrayRemovedKey}");
#endif
                    GetByXPathUtils.SharedCache.Remove(arrayRemovedKey);
                }
            });

            bool configExists = GetByXPathUtils.SharedCache.TryGetValue(arrayRemovedKey, out GetByXPathGenericCache genericCache);

            if (!configExists)
            {
                GetByXPathUtils.SharedCache[arrayRemovedKey] = genericCache = new GetByXPathGenericCache
                {
                    Error = "",
                    GetByXPathAttributes = allAttributes.OfType<GetByXPathAttribute>().ToArray(),
                    UpdateResourceAfterTime = double.MinValue,
                };

                void ProjectChangedHandler()
                {
                    if(GetByXPathUtils.SharedCache.TryGetValue(arrayRemovedKey, out GetByXPathGenericCache cache))
                    {
                        double curTime = EditorApplication.timeSinceStartup;
                        if (cache.UpdateResourceAfterTime <= curTime)
                        {
                            // update resources after 0.5s
                            cache.UpdateResourceAfterTime = EditorApplication.timeSinceStartup + 0.5;
                        }

                    }
                }

                UpdateSharedCacheBase(genericCache, property, info);
                UpdateSharedCacheSource(genericCache, property, info);
                // container

                foreach (string msg in UpdateSharedCacheSetValue(genericCache, true, property))
                {
                    Toast.Success(msg, element: container);
                }

                SaintsEditorApplicationChanged.OnAnyEvent.AddListener(ProjectChangedHandler);

                NoLongerInspectingWatch(property.serializedObject.targetObject, arrayRemovedKey, () =>
                {
                    SaintsEditorApplicationChanged.OnAnyEvent.RemoveListener(ProjectChangedHandler);
                    GetByXPathUtils.SharedCache.Remove(arrayRemovedKey);
                });
            }

            if (genericCache.Error != "")
            {
                SetErrorMessage(genericCache.Error, GetHelpBox(container, property, index));
                return;
            }

            GetByXPathAttribute firstGetByXPath = allAttributes.OfType<GetByXPathAttribute>().First();

            if (!ReferenceEquals(firstGetByXPath, saintsAttribute))
            {
                // Debug.Log($"not match, skip {saintsAttribute} @ {index}");
                return;
            }
            // Debug.Log($"match, use {firstGetByXPath} @ {index}");

            // Debug.Log(property.propertyPath);

            // ActualUpdateUIToolkit(property, index, container, onValueChangedCallback, info);
            string propertyPath;
            try
            {
                propertyPath = property.propertyPath;
            }
            catch (ObjectDisposedException) // The property can be disposed on `UpdateSharedCache`, so check it again
            {
                return;
            }
            catch (NullReferenceException)
            {
                return;
            }

            int propertyIndex = SerializedUtils.PropertyPathIndex(propertyPath);

            if (!genericCache.IndexToPropertyCache.TryGetValue(propertyIndex, out GetByXPathUtils.PropertyCache propertyCache))
            {
                return;
            }

            if (propertyCache.Error != "")
            {
                // Debug.Log(propertyCache.Error);
                SetErrorMessage(propertyCache.Error, GetHelpBox(container, property, index));
                return;
            }

            GetByXPathButtons buttons = container.Q<GetByXPathButtons>(NameContainer(property, index));

            GetByXPathAttribute getByXPathAttribute = genericCache.GetByXPathAttributes[0];
            if (getByXPathAttribute.UseResignButton)
            {
                UpdateResignButtons(buttons, propertyCache);
                buttons.TrackPropertyValue(property, _ =>
                {
                    genericCache.UpdateResourceAfterTime = EditorApplication.timeSinceStartup;
                });

                void ApplyTarget()
                {
                    if (!genericCache.IndexToPropertyCache.TryGetValue(propertyIndex, out GetByXPathUtils.PropertyCache current)
                        || !current.MisMatch || DoSignPropertyCache(current) == string.Empty)
                    {
                        return;
                    }

                    current.SerializedProperty.serializedObject.ApplyModifiedProperties();
                    UpdateResignButtons(buttons, current);
                    onValueChangedCallback.Invoke(current.TargetValue);
                }

                buttons.RefreshButton.clicked += ApplyTarget;
                buttons.RemoveButton.clicked += ApplyTarget;
            }

            GetByXPathButtons.ShowButton(buttons.SelectorButton, true);
            buttons.SelectorButton.clicked += () =>
            {
                object updatedParent = SerializedUtils.GetFieldInfoAndDirectParent(property).parent;
                if (updatedParent == null)
                {
                    Debug.LogWarning($"{property.propertyPath} parent disposed unexpectedly");
                    return;
                }

                (string getValueError, object curValue) = GetCurValue(property, info, updatedParent);

                // ReSharper disable once UseNegatedPatternInIsExpression
                if (!(curValue is Object) && curValue != null)
                {
                    Debug.LogError($"targetValue is not Object: {curValue}");
                    return;
                }
                Object curValueObj = (Object)curValue;
                bool curValueObjIsNull = RuntimeUtil.IsNull(curValueObj);

                if (getValueError != "")
                {
                    Debug.LogError(getValueError);
                    return;
                }

                GetByXPathUtils.GetXPathValuesResult r = GetXPathValues(genericCache.GetByXPathAttributes
                        .Select(xPathAttribute => new XPathResourceInfo
                        {
                            OptimizationPayload = xPathAttribute.OptimizationPayload,
                            OrXPathInfoList = xPathAttribute.XPathInfoAndList.SelectMany(each => each).ToArray(),
                        })
                        .ToArray(),
                    genericCache.ExpectedType, genericCache.ExpectedInterface, property, info, updatedParent);
                if (r.XPathError != "")
                {
                    Debug.LogError(r.XPathError);
                    return;
                }

                SaintsObjectPickerWindowUIToolkit objectPickerWindowUIToolkit = EditorWindow.GetWindow<SaintsObjectPickerWindowUIToolkit>();
                // objectPickerWindowUIToolkit.ResetClose();
                objectPickerWindowUIToolkit.titleContent = new GUIContent($"Select {genericCache.ExpectedType}" + (genericCache.ExpectedInterface == null? "": $"({genericCache.ExpectedInterface})"));

                if(_useCache)
                {
                    objectPickerWindowUIToolkit.AssetsObjects =
                        new List<SaintsObjectPickerWindowUIToolkit.ObjectInfo>(_assetsObjectInfos);
                    objectPickerWindowUIToolkit.SceneObjects =
                        new List<SaintsObjectPickerWindowUIToolkit.ObjectInfo>(_sceneObjectInfos);
                }
                _assetsObjectInfos.Clear();
                _sceneObjectInfos.Clear();

                objectPickerWindowUIToolkit.OnSelectedEvent.AddListener(objInfo =>
                {
                    Object newValue = objInfo.BaseInfo.Target;
                    (string error, object currentValue) = GetCurValue(property, info, updatedParent);
                    if (error != "" || Util.GetIsEqual(newValue, currentValue))
                    {
                        return;
                    }

                    // A manual selection must not replace the expected XPath result.
                    GetByXPathUtils.PropertyCache selection = new GetByXPathUtils.PropertyCache
                    {
                        SerializedProperty = property,
                        MemberInfo = propertyCache.MemberInfo,
                        Parent = updatedParent,
                        OriginalValue = currentValue,
                        TargetValue = newValue,
                        TargetIsNull = RuntimeUtil.IsNull(newValue),
                    };
                    if (DoSignPropertyCache(selection) != string.Empty)
                    {
                        property.serializedObject.ApplyModifiedProperties();
                        onValueChangedCallback.Invoke(newValue);
                    }
                });
                objectPickerWindowUIToolkit.OnDestroyEvent.AddListener(() =>
                {
                    _objectPickerWindowUIToolkit = null;
                    _assetsObjectInfos = new List<SaintsObjectPickerWindowUIToolkit.ObjectInfo>(objectPickerWindowUIToolkit.AssetsObjects);
                    _sceneObjectInfos = new List<SaintsObjectPickerWindowUIToolkit.ObjectInfo>(objectPickerWindowUIToolkit.SceneObjects);
                });
                objectPickerWindowUIToolkit.PleaseCloseMeEvent.AddListener(() =>
                {
                    if (_objectPickerWindowUIToolkit)
                    {
                        _objectPickerWindowUIToolkit.Close();
                    }
                    else
                    {
                        objectPickerWindowUIToolkit.Close();
                    }
                });

                objectPickerWindowUIToolkit.ShowAuxWindow();
                if (curValueObjIsNull)
                {
                    objectPickerWindowUIToolkit.SetInitDetailPanel(SaintsObjectPickerWindowUIToolkit.NoneObjectInfo);
                }
                else
                {
                    objectPickerWindowUIToolkit.SetInitDetailPanel(new SaintsObjectPickerWindowUIToolkit.ObjectBaseInfo(
                        curValueObj,
                        // ReSharper disable once PossibleNullReferenceException
                        curValueObj.name,
                        curValueObj.GetType().Name,
                        AssetDatabase.GetAssetPath(curValueObj)
                    ));
                }

                objectPickerWindowUIToolkit.RefreshDisplay();
                if(_useCache)
                {
                    objectPickerWindowUIToolkit.EnqueueAssetsObjects(_assetsObjectBaseInfos);
                    objectPickerWindowUIToolkit.EnqueueSceneObjects(_sceneObjectBaseInfos);
                }
                _assetsObjectBaseInfos.Clear();
                _sceneObjectBaseInfos.Clear();
                // objectPickerWindowUIToolkit.Show();
                // objectPickerWindowUIToolkit.SetLoadingImage(true);

                if (_useCache)
                {
                    objectPickerWindowUIToolkit.SetItemActive(new SaintsObjectPickerWindowUIToolkit.ObjectBaseInfo(
                        curValueObj,
                        curValueObj?.name ?? "",
                        curValueObj?.GetType().Name ?? "",
                        ""
                    ));
                }
                else
                {
                    objectPickerWindowUIToolkit.SetItemActive(SaintsObjectPickerWindowUIToolkit.NoneObjectInfo);
                }

                _objectPickerWindowUIToolkit = objectPickerWindowUIToolkit;

                if(!_useCache)
                {
                    _useCache = true;
                    _enumeratorResources = LoadResourcesFromResult(r, curValueObj);
                }
            };

            VisualElement fieldTarget = container.Q<VisualElement>(className: ClassFieldUIToolkit(property));
            fieldTarget?.styleSheets.Add(Util.LoadResource<StyleSheet>("UIToolkit/PropertyFieldHideSelector.uss"));

            container.schedule.Execute(() =>
            {
                // ReSharper disable once InvertIf
                if (_enumeratorResources != null)
                {
                    if (!_enumeratorResources.MoveNext())
                    {
                        _enumeratorResources = null;
                    }
                }
            }).Every(1);

            container.RegisterCallback<AttachToPanelEvent>(_ => SaintsEditorApplicationChanged.OnAnyEvent.AddListener(RefreshResults));
            container.RegisterCallback<DetachFromPanelEvent>(_ => SaintsEditorApplicationChanged.OnAnyEvent.RemoveListener(RefreshResults));
            // int loop = SaintsFieldConfigUtil.GetByXPathLoopIntervalMs();
            // if (loop > 0)
            // {
            //     container.schedule.Execute(() =>
            //         ActualUpdateUIToolkit(property, index, container, onValueChangedCallback,
            //             info)).Every(loop);
            // }
        }

        private void RefreshResults()
        {
            _useCache = false;
            if (!_objectPickerWindowUIToolkit)
            {
                _enumeratorResources = null;
            }
        }

        private bool _useCache;

        // private bool _resourcesLoadStarted;
        private readonly List<SaintsObjectPickerWindowUIToolkit.ObjectBaseInfo> _assetsObjectBaseInfos = new List<SaintsObjectPickerWindowUIToolkit.ObjectBaseInfo>();
        private readonly List<SaintsObjectPickerWindowUIToolkit.ObjectBaseInfo> _sceneObjectBaseInfos = new List<SaintsObjectPickerWindowUIToolkit.ObjectBaseInfo>();

        protected virtual SaintsObjectPickerWindowUIToolkit.ObjectBaseInfo MakeObjectBaseInfo(Object objResult,
            string assetPath) => new SaintsObjectPickerWindowUIToolkit.ObjectBaseInfo(
            objResult,
            objResult.name,
            objResult.GetType().Name,
            assetPath
        );

        private IEnumerator LoadResourcesFromResult(GetByXPathUtils.GetXPathValuesResult getXPathValuesResult, Object curValue)
        {
            _objectPickerWindowUIToolkit.SetLoadingImage(true);
            _objectPickerWindowUIToolkit.EnqueueSceneObjects(new[]{SaintsObjectPickerWindowUIToolkit.NoneObjectInfo});
            _objectPickerWindowUIToolkit.EnqueueAssetsObjects(new[]{SaintsObjectPickerWindowUIToolkit.NoneObjectInfo});

            foreach (object o in getXPathValuesResult.Results)
            {
                if (o is not Object objResult)
                {
                    continue;
                }
                string assetPath = AssetDatabase.GetAssetPath(objResult);

                SaintsObjectPickerWindowUIToolkit.ObjectBaseInfo baseInfo = MakeObjectBaseInfo(objResult, assetPath);

                if (assetPath != "")
                {
                    if(_objectPickerWindowUIToolkit)
                    {
                        _objectPickerWindowUIToolkit.EnqueueAssetsObjects(new[] { baseInfo });
                    }
                    else
                    {
                        _assetsObjectBaseInfos.Add(baseInfo);
                    }
                }
                else
                {
                    if(_objectPickerWindowUIToolkit)
                    {
                        _objectPickerWindowUIToolkit.EnqueueSceneObjects(new[] { baseInfo });
                    }
                    else
                    {
                        _sceneObjectBaseInfos.Add(baseInfo);
                    }
                }

                if (_objectPickerWindowUIToolkit && Util.GetIsEqual(curValue, objResult))
                {
                    _objectPickerWindowUIToolkit.SetItemActive(baseInfo);
                }

                yield return null;
            }

            if(_objectPickerWindowUIToolkit)
            {
                _objectPickerWindowUIToolkit.SetLoadingImage(false);
            }
        }

        private static void UpdateResignButtons(GetByXPathButtons buttons, GetByXPathUtils.PropertyCache cache)
        {
            bool show = cache is { Error: "", MisMatch: true };
            bool showRefresh = show && !cache.TargetIsNull;
            GetByXPathButtons.ShowButton(buttons.RefreshButton, showRefresh);
            if (showRefresh)
            {
                string tooltip = $"Set to {cache.TargetValue}";
                if(buttons.RefreshButton.tooltip != tooltip)
                {
                    buttons.RefreshButton.tooltip = tooltip;
                }
            }
            GetByXPathButtons.ShowButton(buttons.RemoveButton, show && cache.TargetIsNull);
        }

        protected override void OnUpdateUIToolkit(SerializedProperty property, ISaintsAttribute saintsAttribute,
            int index,
            IReadOnlyList<Attribute> allAttributes,
            VisualElement container, Action<object> onValueChanged, FieldInfo info)
        {
            string arrayRemovedKey = SerializedUtils.GetUniqueIdArray(property);
            if (!GetByXPathUtils.SharedCache.TryGetValue(arrayRemovedKey, out GetByXPathGenericCache target))
            {
                return;
            }

            // A delayed editor tick must still consume a pending refresh.
            if (target.UpdateResourceAfterTime != double.MinValue)
            {
                UpdateSharedCacheBase(target, property, info);
                UpdateSharedCacheSource(target, property, info);
                target.UpdateResourceAfterTime = double.MinValue;

                foreach (string msg in UpdateSharedCacheSetValue(target, false, property))
                {
                    Toast.Success(msg, element: container);
                }
            }

            if (saintsAttribute is GetByXPathAttribute { UseResignButton: true } &&
                ReferenceEquals(saintsAttribute, allAttributes.OfType<GetByXPathAttribute>().First()))
            {
                GetByXPathButtons buttons = container.Q<GetByXPathButtons>(NameContainer(property, index));
                int propertyIndex = SerializedUtils.PropertyPathIndex(property.propertyPath);
                target.IndexToPropertyCache.TryGetValue(propertyIndex, out GetByXPathUtils.PropertyCache current);
                UpdateResignButtons(buttons, target.Error == "" ? current : null);
            }
        }

        private static void SetErrorMessage(string error, HelpBox helpBox)
        {
            if (helpBox.text == error)
            {
                return;
            }

            helpBox.style.display = error == "" ? DisplayStyle.None : DisplayStyle.Flex;
            helpBox.text = error;
        }


    }
}
#endif
