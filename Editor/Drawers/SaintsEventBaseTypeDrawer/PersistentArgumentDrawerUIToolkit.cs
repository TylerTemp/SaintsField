#if SAINTSFIELD_SERIALIZATION_MEMORY_PACK   // custom define
    #define USE_MEMORY_PACK_SERIALIZATION
#elif SAINTSFIELD_SERIALIZATION_UNITY
    #define USE_UNITY_SERIALIZATION
#elif SAINTSFIELD_SERIALIZATION_ODIN_SERIALIZER
    #define USE_ODIN_SERIALIZER_SERIALIZATION
#elif SAINTSFIELD_MEMORY_PACK  // package define
    #define USE_MEMORY_PACK_SERIALIZATION
#elif SAINTSFIELD_UNITY_SERIALIZATION
    #define USE_UNITY_SERIALIZATION
#endif

#if UNITY_2021_3_OR_NEWER
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Core;
using SaintsField.Editor.Drawers.AdvancedDropdownDrawer;
using SaintsField.Editor.Drawers.ReferencePicker;
using SaintsField.Editor.Drawers.SaintsEventBaseTypeDrawer.UIToolkitElements;
using SaintsField.Editor.Playa.Renderer.BaseRenderer;
using SaintsField.Editor.Utils;
using SaintsField.Events;
using SaintsField.Interfaces;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;


namespace SaintsField.Editor.Drawers.SaintsEventBaseTypeDrawer
{
    public partial class PersistentArgumentDrawer
    {
        protected override bool UseCreateFieldUIToolKit => true;

        private static VisualTreeAsset _containerTree;

        protected override VisualElement CreateFieldUIToolKit(SerializedProperty property, ISaintsAttribute saintsAttribute,
            IReadOnlyList<Attribute> allAttributes, VisualElement container, FieldInfo info, object parent)
        {
            if (_containerTree == null)
            {
                _containerTree = Util.LoadResource<VisualTreeAsset>("UIToolkit/SaintsEvent/PersistentArgumentContainer.uxml");
            }

            VisualElement element = _containerTree.CloneTree();

            ParamTypeButton paramTypeButton = element.Q<ParamTypeButton>();
            paramTypeButton.IsOptionalProp = property.FindPropertyRelative(nameof(PersistentArgument.isOptional));
            paramTypeButton.BindProperty(property.FindPropertyRelative(nameof(PersistentArgument.callType)));

            VisualElement serialized = element.Q<VisualElement>("persistent-argument-value-serialized-unity-object");
            ObjectField serializedObjectField = serialized.Q<ObjectField>();
            serializedObjectField.BindProperty(property.FindPropertyRelative(nameof(PersistentArgument.unityObject)));

            return element;
        }

        private class SerializedValuePayload
        {
            public Type Type;
            public object Value;
            public VisualElement RenderElement;
        }

        protected override void OnAwakeUIToolkit(SerializedProperty property, ISaintsAttribute saintsAttribute, int index,
            IReadOnlyList<Attribute> allAttributes, VisualElement container, Action<object> onValueChangedCallback, FieldInfo info, object parent)
        {
            Label label = container.Q<Label>("persistent-argument-label");

            TrackLabelDisplay(property);
            label.TrackPropertyValue(property, TrackLabelDisplay);

            // dynamic
            string[] split = property.propertyPath.Split('.').SkipLast(6).ToArray();
            bool selfInsideArray = false;
            if (split[^1].EndsWith("]"))
            {
                split = split.SkipLast(2).ToArray();
                selfInsideArray = true;
            }
            (SerializedUtils.FieldOrProp rootFieldOrProp, object _) = SerializedUtils.GetFieldInfoAndDirectParentByPathSegments(property, split);
            Type rawType;
            MemberInfo rawMemberInfo;
            if (rootFieldOrProp.IsField)
            {
                rawType = rootFieldOrProp.FieldInfo.FieldType;
                rawMemberInfo = rootFieldOrProp.FieldInfo;
            }
            else
            {
                rawType = rootFieldOrProp.PropertyInfo.PropertyType;
                rawMemberInfo = rootFieldOrProp.PropertyInfo;
            }
            if (selfInsideArray)
            {
                rawType = ReflectUtils.GetElementType(rawType);
            }
            Type[] eventParamTypes = rawType.GetGenericArguments();
            SaintsEventArgsAttribute saintsEventArgsAttribute = ReflectCache
                .GetCustomAttributes<SaintsEventArgsAttribute>(rawMemberInfo)
                .FirstOrDefault();
            IReadOnlyList<string> eventArgNames = saintsEventArgsAttribute?.ArgNames ?? Array.Empty<string>();

            SerializedProperty valueTypeProp = property.FindPropertyRelative(nameof(PersistentArgument.callType));

            VisualElement valueDynamic = container.Q<VisualElement>("persistent-argument-value-dynamic");
            VisualElement dropdownButton = valueDynamic.Q<VisualElement>("DropdownButton");
            Label dropdownButtonLabel = dropdownButton.Q<Label>();
            SerializedProperty invokedParameterIndexProp = property.FindPropertyRelative(nameof(PersistentArgument.invokedParameterIndex));
            SetDynamicButtonLabel(invokedParameterIndexProp);
            dropdownButtonLabel.TrackPropertyValue(invokedParameterIndexProp, SetDynamicButtonLabel);
            dropdownButton.Q<Button>().clicked += () =>
            {
                GenericDropdownMenu genericDropdownMenu = new GenericDropdownMenu();
                for (int eventParamIndex = 0; eventParamIndex < eventParamTypes.Length; eventParamIndex++)
                {
                    string useName = eventArgNames.Count > eventParamIndex
                        ? eventArgNames[eventParamIndex]
                        : "Arg";

                    Type type = eventParamTypes[eventParamIndex];
                    string labelText = $"<color=#808080>[{eventParamIndex}]</color> {useName} <color=#808080>({SaintsEventUtils.StringifyType(type)})</color>";
                    int thisIndex = eventParamIndex;

                    Type callbackArgumentType = GetArgumentType(property);

                    bool canAssign = callbackArgumentType != null && callbackArgumentType.IsAssignableFrom(type);
                    if(canAssign)
                    {
                        genericDropdownMenu.AddItem(labelText, invokedParameterIndexProp.intValue == eventParamIndex,
                            () =>
                            {
                                invokedParameterIndexProp.intValue = thisIndex;
                                if (valueTypeProp.intValue != (int)PersistentArgument.CallType.Dynamic)
                                {
                                    valueTypeProp.intValue = (int)PersistentArgument.CallType.Dynamic;
                                }

                                property.serializedObject.ApplyModifiedProperties();
                            });
                    }
                    else
                    {
                        genericDropdownMenu.AddDisabledItem(labelText, invokedParameterIndexProp.intValue == eventParamIndex);
                    }
                }

                Rect bound = dropdownButton.worldBound;
                if (bound.width < 150)
                {
                    bound.width = 150;
                }

#if UNITY_6000_3_OR_NEWER
                genericDropdownMenu.DropDown(bound, dropdownButton, DropdownMenuSizeMode.Auto);
#else
                genericDropdownMenu.DropDown(bound, dropdownButton, true);
#endif

            };

            // serialized
            VisualElement serializedObject = container.Q<VisualElement>("persistent-argument-value-serialized-unity-object");
            ObjectField serializedObjectField = serializedObject.Q<ObjectField>();
            serializedObjectField.RegisterValueChangedCallback(evt =>
            {
                // ReSharper disable once InvertIf
                if (evt.newValue != null)
                {
                    property.FindPropertyRelative(nameof(PersistentArgument.isUnityObject)).boolValue = true;
                    property.serializedObject.ApplyModifiedProperties();
                }
            });

            // value
            VisualElement serializedValue = container.Q<VisualElement>("persistent-argument-value-serialized-value");
            VisualElement serializedValueDropdownButton = serializedValue.Q<VisualElement>("DropdownButton");

            Label serializedValueDropdownButtonLabel = serializedValueDropdownButton.Q<Label>();
            SerializedProperty serializeValueTypeProp = property.FindPropertyRelative(nameof(PersistentArgument.typeReference) + "._typeNameAndAssembly");
            // SerializedProperty serializedAsJsonProp = property.FindPropertyRelative(nameof(PersistentArgument.serializedAsJson));
            SerializedValueDropdownButtonLabelDisplay(serializeValueTypeProp);
            serializedValueDropdownButtonLabel.TrackPropertyValue(serializeValueTypeProp, SerializedValueDropdownButtonLabelDisplay);

            Button serializedValueDropdownButtonButton = serializedValueDropdownButton.Q<Button>();
            serializedValueDropdownButtonButton.clicked += () =>
            {
                string typeName = serializeValueTypeProp.stringValue;
                Type fieldType = string.IsNullOrEmpty(typeName) ? null : Type.GetType(typeName);
                if (fieldType == null)
                {
                    return;
                }

                Type[] optionTypes = ReferencePickerAttributeDrawer
                    .GetTypesDerivedFrom(fieldType)
                    .ToArray();

                Dropdown<Type> dropdownList = new Dropdown<Type>();
                bool canBeNull = !fieldType.IsValueType;
                if(canBeNull)
                {
                    dropdownList.Add("[Null]", null);
                    if (optionTypes.Length > 0)
                    {
                        dropdownList.AddSeparator();
                    }
                }

                foreach (Type type in optionTypes)
                {
                    string displayName = AbsRenderer.GetDropdownTypeLabel(type);
                    dropdownList.Add(new Dropdown<Type>(displayName, type));
                }

                AdvancedDropdownMetaInfo metaInfo = new AdvancedDropdownMetaInfo
                {
                    Error = "",
                    CurDisplay = "null",
                    CurValues = new[]{fieldType},
                    DropdownListValue = dropdownList,
                    SelectStacks = Array.Empty<AdvancedDropdownAttributeDrawer.SelectStack>(),
                };

                (Rect worldBound, float maxHeight) = SaintsAdvancedDropdownUIToolkit.GetProperPos(serializedValueDropdownButtonButton.worldBound);

                UnityEditor.PopupWindow.Show(worldBound, new SaintsAdvancedDropdownUIToolkit(
                    metaInfo,
                    serializedValueDropdownButtonButton.worldBound.width,
                    maxHeight,
                    false,
                    (_, curItem) =>
                    {
                        Type newType = (Type)curItem;
                        serializeValueTypeProp.stringValue = newType == null
                            ? ""
                            : TypeReference.GetTypeNameAndAssembly(newType);

                        serializeValueTypeProp.serializedObject.ApplyModifiedProperties();
                    }
                ));
            };

            VisualElement serializedValueEditor = serializedValue.Q<VisualElement>("persistent-argument-value-serialized-value-editor");

            SerializedValueEditorReInit();
            SerializedValueEditorRepaint();

            serializedValueEditor.TrackPropertyValue(serializeValueTypeProp, _ =>
            {
                if (SerializedValueEditorReInit())
                {
                    SerializedValueEditorRepaint();
                }
            });
            VisualElement callTypeTracker = new VisualElement();
            callTypeTracker.TrackPropertyValue(property.FindPropertyRelative(nameof(PersistentArgument.callType)), ct =>
            {
                PersistentArgument.CallType callType = (PersistentArgument.CallType)ct.intValue;
                if (callType == PersistentArgument.CallType.Serialized)
                {
                    if (SerializedValueEditorReInit())
                    {
                        SerializedValueEditorRepaint();
                    }
                }
            });
            container.Add(callTypeTracker);

            // persistent-argument-value-default
            VisualElement persistentArgumentValueDefault = container.Q<VisualElement>("persistent-argument-value-default");
            Label persistentArgumentValueDefaultLabel = persistentArgumentValueDefault.Q<Label>();
            HelpBox persistentArgumentValueDefaultHelpBox = persistentArgumentValueDefault.Q<HelpBox>();
            string callPropPath = string.Join(".",  property.propertyPath.Split('.').SkipLast(3));
            int persistentArgumentIndex = SerializedUtils.PropertyPathIndex(property.propertyPath);
            SerializedProperty persistentCallProp = property.serializedObject.FindProperty(callPropPath);
            SerializedProperty persistentArgumentsProp =
                persistentCallProp.FindPropertyRelative(nameof(PersistentCall.persistentArguments));
            void UpdateDefaultParamValueDisplay(SerializedProperty p)
            {
                if (!SerializedUtils.IsOk(valueTypeProp))  // Unity, just, please, fix your shit
                {
                    return;
                }
                if (valueTypeProp.intValue != (int)PersistentArgument.CallType.OptionalDefault)
                {
                    if(persistentArgumentValueDefaultHelpBox.style.display != DisplayStyle.None)
                    {
                        persistentArgumentValueDefaultHelpBox.style.display = DisplayStyle.None;
                    }
                    if(persistentArgumentValueDefaultLabel.style.display != DisplayStyle.None)
                    {
                        persistentArgumentValueDefaultLabel.style.display = DisplayStyle.None;
                    }
                    return;
                }

                List<Type> argumentTypes = new List<Type>();
                for (int argumentIndex = 0; argumentIndex < persistentArgumentsProp.arraySize; argumentIndex++)
                {
                    SerializedProperty argumentProp = persistentArgumentsProp.GetArrayElementAtIndex(argumentIndex);
                    string argumentTypeStr = argumentProp
                        .FindPropertyRelative(nameof(PersistentArgument.typeReference) + "._typeNameAndAssembly")
                        .stringValue;
                    Type argumentType = string.IsNullOrEmpty(argumentTypeStr) ? null : Type.GetType(argumentTypeStr);
                    if (argumentType == null)
                    {
#if SAINTSFIELD_DEBUG
                        Debug.LogWarning($"failed to load {argumentTypeStr}@{argumentIndex}: {property.propertyPath}");
#endif
                        return;
                    }
                    argumentTypes.Add(argumentType);
                }

                MethodInfo methodInfo = PersistentCall.GetMethod(
                    // persistentCallProp.FindPropertyRelative("_isStatic").boolValue,
                    persistentCallProp.FindPropertyRelative(nameof(PersistentCall.isStatic)).boolValue,
                    // Type.GetType(persistentCallProp.FindPropertyRelative("_staticType._typeNameAndAssembly").stringValue),
                    Type.GetType(persistentCallProp.FindPropertyRelative(nameof(PersistentCall.staticType) + "._typeNameAndAssembly").stringValue),
                    // persistentCallProp.FindPropertyRelative("_target").objectReferenceValue,
                    persistentCallProp.FindPropertyRelative(nameof(PersistentCall.target)).objectReferenceValue,
                    // persistentCallProp.FindPropertyRelative("_methodName").stringValue,
                    persistentCallProp.FindPropertyRelative(nameof(PersistentCall.methodName)).stringValue,
                    argumentTypes.ToArray()
                ).MethodInfo;

                if (methodInfo == null)
                {
                    // persistentArgumentValueDefault.Clear();
                    // persistentArgumentValueDefault.Add(new HelpBox("Failed to obtain method info", HelpBoxMessageType.Error));
                    if(persistentArgumentValueDefaultHelpBox.style.display != DisplayStyle.Flex)
                    {
                        persistentArgumentValueDefaultHelpBox.style.display = DisplayStyle.Flex;
                    }
                    if (persistentArgumentValueDefaultHelpBox.text != "Failed to obtain method info")
                    {
                        persistentArgumentValueDefaultHelpBox.text = "Failed to obtain method info";
                    }
                    if(persistentArgumentValueDefaultLabel.style.display != DisplayStyle.None)
                    {
                        persistentArgumentValueDefaultLabel.style.display = DisplayStyle.None;
                    }
                    return;
                }

                ParameterInfo[] methodParams = methodInfo.GetParameters();
                if(persistentArgumentIndex >= methodParams.Length)
                {
                    if(persistentArgumentValueDefaultHelpBox.style.display != DisplayStyle.Flex)
                    {
                        persistentArgumentValueDefaultHelpBox.style.display = DisplayStyle.Flex;
                    }
                    if (persistentArgumentValueDefaultHelpBox.text != $"Persistent argument index {persistentArgumentIndex} is out of range for method {methodInfo.Name} with {methodParams.Length} parameters")
                    {
                        persistentArgumentValueDefaultHelpBox.text = $"Persistent argument index {persistentArgumentIndex} is out of range for method {methodInfo.Name} with {methodParams.Length} parameters";
                    }
                    if(persistentArgumentValueDefaultLabel.style.display != DisplayStyle.None)
                    {
                        persistentArgumentValueDefaultLabel.style.display = DisplayStyle.None;
                    }
                    return;
                }

                ParameterInfo methodParam = methodParams[persistentArgumentIndex];
                if (!methodParam.IsOptional)
                {
                    // persistentArgumentValueDefault.Clear();
                    // persistentArgumentValueDefault.Add(new HelpBox($"method {methodInfo.Name} {methodParam.Name}@{persistentArgumentIndex} is not optional", HelpBoxMessageType.Error));
                    if(persistentArgumentValueDefaultHelpBox.style.display != DisplayStyle.Flex)
                    {
                        persistentArgumentValueDefaultHelpBox.style.display = DisplayStyle.Flex;
                    }
                    if (persistentArgumentValueDefaultHelpBox.text != $"method {methodInfo.Name} {methodParam.Name}@{persistentArgumentIndex} is not optional")
                    {
                        persistentArgumentValueDefaultHelpBox.text = $"method {methodInfo.Name} {methodParam.Name}@{persistentArgumentIndex} is not optional";
                    }
                    if(persistentArgumentValueDefaultLabel.style.display != DisplayStyle.None)
                    {
                        persistentArgumentValueDefaultLabel.style.display = DisplayStyle.None;
                    }
                    return;
                }

                object paramDefaultValue = methodParam.DefaultValue;
                // Debug.Log($"get paramDefaultValue={paramDefaultValue}");
                string paramDefaultDisplay = paramDefaultValue == null ? "[Null]" : paramDefaultValue.ToString();
                if(persistentArgumentValueDefaultLabel.text != paramDefaultDisplay)
                {
                    persistentArgumentValueDefaultLabel.text = paramDefaultDisplay;
                }
                if(persistentArgumentValueDefaultHelpBox.style.display != DisplayStyle.None)
                {
                    persistentArgumentValueDefaultHelpBox.style.display = DisplayStyle.None;
                }
                if(persistentArgumentValueDefaultLabel.style.display != DisplayStyle.Flex)
                {
                    persistentArgumentValueDefaultLabel.style.display = DisplayStyle.Flex;
                }
            }

            UpdateDefaultParamValueDisplay(persistentCallProp);
            persistentArgumentValueDefault.TrackPropertyValue(persistentCallProp, UpdateDefaultParamValueDisplay);
            // This does not fix Unity's shit:
            // persistentArgumentValueDefault.RegisterCallback<DetachFromPanelEvent>(_ => UIToolkitUtils.Unbind(persistentArgumentValueDefault));

            VisualElement persistentArgumentValueEditor = container.Q<VisualElement>("persistent-argument-value-editor");
            SerializedProperty persistentArgumentCallType = property.FindPropertyRelative(nameof(PersistentArgument.callType));

            UpdatePersistentArgumentValueEditorDisplay(persistentArgumentCallType);
            persistentArgumentValueEditor.TrackPropertyValue(persistentArgumentCallType, UpdatePersistentArgumentValueEditorDisplay);

            return;

            void UpdatePersistentArgumentValueEditorDisplay(SerializedProperty p)
            {
                switch ((PersistentArgument.CallType)p.intValue)
                {
                    case PersistentArgument.CallType.Dynamic:
                        // Debug.Log("display valueDynamic");
                        valueDynamic.style.display = DisplayStyle.Flex;
                        serializedObject.style.display = DisplayStyle.None;
                        serializedValue.style.display = DisplayStyle.None;
                        break;
                    case PersistentArgument.CallType.Serialized:
                    {
                        valueDynamic.style.display = DisplayStyle.None;
                        if (property.FindPropertyRelative(nameof(PersistentArgument.isUnityObject)).boolValue)
                        {
                            // Debug.Log("display serializedObject");
                            serializedObject.style.display = DisplayStyle.Flex;
                            serializedValue.style.display = DisplayStyle.None;
                        }
                        else
                        {
                            // Debug.Log("display serializedValue");
                            serializedObject.style.display = DisplayStyle.None;
                            serializedValue.style.display = DisplayStyle.Flex;
                        }

                        break;
                    }
                    case PersistentArgument.CallType.OptionalDefault:
                        // Debug.Log("display default value");
                        valueDynamic.style.display = DisplayStyle.None;
                        serializedObject.style.display = DisplayStyle.None;
                        serializedValue.style.display = DisplayStyle.None;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(p.intValue), p.intValue, null);
                }
            }

            void SerializedValueEditorRepaint()
            {
                // SerializedValuePayload sp = (SerializedValuePayload)serializedValueEditor.userData;
                // Debug.Assert(sp != null);
                SerializedValuePayload payload = (SerializedValuePayload)serializedValueEditor.userData;

                if (payload.Type == null)
                {
                    // Debug.Log($"payload null: {payload.Type}/{payload.Value}");
                    serializedValueEditor.Clear();
                    payload.RenderElement = null;
                    return;
                }

                (VisualElement result, bool isNestedField) = UIToolkitEdit.UIToolkitValueEdit(
                    payload.RenderElement, payload.Type.Name, payload.Type, payload.Value, null, newValue =>
                    {
                        // Debug.Log($"Update Value {newValue}");

                        // Debug.Log(jsonC);
                        payload.Value = newValue;

#if USE_UNITY_SERIALIZATION
                        SerializedProperty serializeJsonDataProp = property.FindPropertyRelative(nameof(PersistentArgument.serializeJsonData));
                        string jsonData = SerializationUtil.ToJsonType(newValue);
                        serializeJsonDataProp.stringValue = jsonData;
#elif USE_MEMORY_PACK_SERIALIZATION
                        SerializedProperty serializeMemoryPackProp = property.FindPropertyRelative(nameof(PersistentArgument.serializeMemoryPack));
                        byte[] binData = SerializationUtil.MemoryPackToBytes(newValue);
                        serializeMemoryPackProp.arraySize = binData.Length;
                        for (int binIndex = 0; binIndex < binData.Length; binIndex++)
                        {
                            serializeMemoryPackProp.GetArrayElementAtIndex(binIndex).intValue = binData[binIndex];
                        }
#elif USE_ODIN_SERIALIZER_SERIALIZATION
                        SerializedProperty serializeOdinProp = property.FindPropertyRelative(nameof(PersistentArgument.serializeOdinSerializer));
                        byte[] binData = SerializationUtil.OdinSerializerToBytes(newValue);
                        serializeOdinProp.arraySize = binData.Length;
                        for (int binIndex = 0; binIndex < binData.Length; binIndex++)
                        {
                            serializeOdinProp.GetArrayElementAtIndex(binIndex).intValue = binData[binIndex];
                        }
#endif

                        property.FindPropertyRelative(nameof(PersistentArgument.isUnityObject)).boolValue = false;
                        property.serializedObject.ApplyModifiedProperties();
                        // Debug.Log($"re-render SerializedValueEditorRepaint");
                        SerializedValueEditorRepaint();

                    },
                    false,
                    true,
                    ReflectCache.GetCustomAttributes(info),
                    property.serializedObject.targetObjects,
                    new RichTextDrawer.EmptyRichTextTagProvider(),
                    SerializedUtils.GetUniqueId(property));

                if (result != null)
                {
                    if (isNestedField)
                    {
                        result.schedule.Execute(() => result.Q<Foldout>().value = true);
                    }
                    else
                    {
                        result.Q<Label>().style.display = DisplayStyle.None;
                    }

                    serializedValueEditor.Clear();
                    serializedValueEditor.Add(result);
                    payload.RenderElement = result;
                }
            }

            bool SerializedValueEditorReInit()
            {
                SerializedProperty callTypeProp = property.FindPropertyRelative(nameof(PersistentArgument.callType));
                if (callTypeProp.intValue != (int)PersistentArgument.CallType.Serialized)
                {
                    serializedValueEditor.userData = new SerializedValuePayload();
                    return false;
                }

                object serializedObj = null;
                string typeName = serializeValueTypeProp.stringValue;
                Type serializedFieldType = string.IsNullOrEmpty(typeName) ? null : Type.GetType(typeName);
                if (serializedValueEditor.userData != null)
                {
                    SerializedValuePayload oldPayload = (SerializedValuePayload)serializedValueEditor.userData;
                    if (oldPayload.Type == serializedFieldType)
                    {
                        return false;
                    }
                }

#if USE_UNITY_SERIALIZATION
                SerializedProperty serializeJsonDataProp = property.FindPropertyRelative(nameof(PersistentArgument.serializeJsonData));
                string jsonV = serializeJsonDataProp.stringValue;
                if (!string.IsNullOrEmpty(jsonV))
                {
                    try
                    {
                        serializedObj = SerializationUtil.FromJsonType(serializedFieldType, jsonV);
                    }
                    catch (ArgumentException e)
                    {
                        Debug.LogError(e);
                        Debug.LogError(jsonV);
                        serializedObj = ActivatorCreateInstance(serializedFieldType);
                    }
                }
                else if (serializedFieldType != null)
                {
                    serializedObj = ActivatorCreateInstance(serializedFieldType);
                }
#elif USE_MEMORY_PACK_SERIALIZATION
                SerializedProperty serializeMemoryPackProp = property.FindPropertyRelative(nameof(PersistentArgument.serializeMemoryPack));
                if (serializeMemoryPackProp.arraySize > 0 && serializedFieldType != null)
                {
                    byte[] serializeMemoryPack = new byte[serializeMemoryPackProp.arraySize];
                    for (int i = 0; i < serializeMemoryPack.Length; i++)
                    {
                        serializeMemoryPack[i] = (byte)serializeMemoryPackProp.GetArrayElementAtIndex(i).intValue;
                    }
                    try
                    {
                        serializedObj = SerializationUtil.MemoryPackFromBytes(serializedFieldType, serializeMemoryPack);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e);
                        serializedObj = ActivatorCreateInstance(serializedFieldType);
                    }
                }
                else if (serializedFieldType != null)
                {
                    serializedObj = ActivatorCreateInstance(serializedFieldType);
                }
#elif USE_ODIN_SERIALIZER_SERIALIZATION
                SerializedProperty serializeOdinProp = property.FindPropertyRelative(nameof(PersistentArgument.serializeOdinSerializer));
                if (serializeOdinProp.arraySize > 0)
                {
                    byte[] serializeOdin = new byte[serializeOdinProp.arraySize];
                    for (int i = 0; i < serializeOdin.Length; i++)
                    {
                        serializeOdin[i] = (byte)serializeOdinProp.GetArrayElementAtIndex(i).intValue;
                    }
                    try
                    {
                        serializedObj = SerializationUtil.OdinSerializerFromBytes(serializeOdin);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e);
                        serializedObj = ActivatorCreateInstance(serializedFieldType);
                    }
                }
                else if (serializedFieldType != null)
                {
                    serializedObj = ActivatorCreateInstance(serializedFieldType);
                }
#endif

                serializedValueEditor.userData = new SerializedValuePayload
                {
                    Type = serializedFieldType,
                    Value = serializedObj,
                    RenderElement = null,
                };

                return true;
            }

            void SerializedValueDropdownButtonLabelDisplay(SerializedProperty p)
            {
                string typeName = p.stringValue;
                Type type = string.IsNullOrEmpty(typeName) ? null : Type.GetType(typeName);
                string typeNameAndAssembly = type == null
                    ? "?"
                    : $"{SaintsEventUtils.StringifyType(type)} <color=#808080>({type.Namespace})</color>";
                serializedValueDropdownButtonLabel.text = typeNameAndAssembly;
            }

            void TrackLabelDisplay(SerializedProperty p)
            {
                Type argType = GetArgumentType(property);
                string argTypeName = argType == null
                    ? ""
                    : $" <color=#808080>({SaintsEventUtils.StringifyType(argType)})</color>";
                label.text = $"{property.FindPropertyRelative(nameof(PersistentArgument.name)).stringValue}{argTypeName}";
            }

            void SetDynamicButtonLabel(SerializedProperty prop)
            {
                Type callbackArgumentType = GetArgumentType(property);

                int eventParamIndex = invokedParameterIndexProp.intValue;
                Type type = eventParamTypes[eventParamIndex];
                bool canAssign = callbackArgumentType != null && callbackArgumentType.IsAssignableFrom(type);

                string prefixString = "";
                if (!canAssign)
                {
                    prefixString = "<color=red>x</color>";
                    dropdownButton.tooltip = $"Type {callbackArgumentType} can not be assigned to {type}";
                }
                else
                {
                    dropdownButton.tooltip = "";
                }

                int curIndex = prop.intValue;
                string curType;
                if (curIndex < 0 || curIndex >= eventParamTypes.Length)
                {
                    curType = "?";
                    dropdownButton.tooltip = $"{curIndex} is not in range";
                }
                else
                {
                    string useName = eventArgNames.Count > curIndex
                        ? eventArgNames[curIndex]
                        : "Arg";

                    curType =
                        $"{prefixString} <color=#808080>[{curIndex}]</color> {useName} <color=#808080>({SaintsEventUtils.StringifyType(eventParamTypes[curIndex])})</color>";
                }

                dropdownButtonLabel.text = curType;
            }
        }

        private static Type GetArgumentType(SerializedProperty p)
        {
            string argTypeStr = p
                .FindPropertyRelative(nameof(PersistentArgument.typeReference) + "._typeNameAndAssembly").stringValue;
            return string.IsNullOrEmpty(argTypeStr) ? null : Type.GetType(argTypeStr);
        }

        private static object ActivatorCreateInstance(Type serializedFieldType)
        {
            if (serializedFieldType == typeof(string))
            {
                return string.Empty;
            }

            return Activator.CreateInstance(serializedFieldType, true);
        }
    }
}
#endif
