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

using System;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace SaintsField.Events
{
    [Serializable]
    public class PersistentArgument: ISerializationCallbackReceiver
    {
        public string name;

        [Serializable]
        public enum CallType
        {
            Dynamic,
            Serialized,
            OptionalDefault,
        }

        public CallType callType;

        public bool isOptional;
        public int invokedParameterIndex = -1;  // -1=serialized; otherwise use dynamic invoked parameter index
        public bool isUnityObject;

        public TypeReference typeReference = new TypeReference();

        public UnityEngine.Object unityObject;
        // public bool serializedAsJson;
        // public byte[] serializeBinaryData = Array.Empty<byte>();

        #region Serialized Data
        // we dont drop in UnityEditor, so user can migrate between packages
        // but we drop in build

#if UNITY_EDITOR || USE_UNITY_SERIALIZATION
        public string serializeJsonData = "";
#endif
#if UNITY_EDITOR || USE_MEMORY_PACK_SERIALIZATION
        public byte[] serializeMemoryPack = Array.Empty<byte>();
#endif
#if UNITY_EDITOR || USE_ODIN_SERIALIZER_SERIALIZATION
        public byte[] serializeOdinSerializer = Array.Empty<byte>();
#endif
        #endregion

        private object _serializedObject;

        public object SerializeObject
        {
            get
            {
                TryLoad();
                return _serializedObject;
            }
            set
            {
                _serializedObject = value;
#if USE_UNITY_SERIALIZATION
                serializeJsonData = SerializationUtil.ToJsonType(value);
#elif USE_MEMORY_PACK_SERIALIZATION
                serializeMemoryPack = SerializationUtil.MemoryPackToBytes(value);
#elif USE_ODIN_SERIALIZER_SERIALIZATION
                serializeOdinSerializer = SerializationUtil.OdinSerializerToBytes(value);
#endif
            }

        }

        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
#if !UNITY_EDITOR
            TryLoad();
#endif
        }

        private bool _tryLoaded;

        private void TryLoad()
        {
            if (_tryLoaded)
            {
                return;
            }

            _tryLoaded = true;
#if USE_UNITY_SERIALIZATION
            // ReSharper disable once InvertIf
            if (!string.IsNullOrEmpty(serializeJsonData))
            {
                try
                {
                    _serializedObject = SerializationUtil.FromJsonType(typeReference.Type, serializeJsonData);
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
            }
#elif USE_MEMORY_PACK_SERIALIZATION
            // ReSharper disable once InvertIf
            if (serializeMemoryPack.Length > 0)
            {
                try
                {
                    _serializedObject = SerializationUtil.MemoryPackFromBytes(typeReference.Type, serializeMemoryPack);
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
            }
#elif USE_ODIN_SERIALIZER_SERIALIZATION
            // ReSharper disable once InvertIf
            if (serializeOdinSerializer.Length > 0)
            {
                try
                {
                    _serializedObject = SerializationUtil.OdinSerializerFromBytes(serializeOdinSerializer);
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
            }
#endif
        }


        public Type GetArgumentType() => isUnityObject ? unityObject?.GetType() : typeReference.Type;
        public object GetArgumentValue() => isUnityObject ? unityObject : SerializeObject;
    }
}
