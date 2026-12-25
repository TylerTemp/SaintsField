using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

// ReSharper disable once CheckNamespace
namespace SaintsField.Events
{
    [Serializable]
    public class PersistentCall: ISerializationCallbackReceiver
    {
        [SerializeField] public UnityEventCallState callState = UnityEventCallState.RuntimeOnly;
        [SerializeField] public string methodName;

        [SerializeField] public bool isStatic;
        [SerializeField, FieldDisableIf(nameof(isStatic))] public Object target;
        [SerializeField, FieldEnableIf(nameof(isStatic)), TypeReference(EType.AllAssembly | EType.AllowInternal)]
        public TypeReference staticType;

        [SerializeField] public PersistentArgument[] persistentArguments = Array.Empty<PersistentArgument>();
        [SerializeField] public TypeReference returnType;

        private bool _invokerCached;
        private CachedInvoker _invokerCache;

        private bool TryEnsureInvoker(out CachedInvoker invoker)
        {
            if (callState == UnityEventCallState.Off || string.IsNullOrEmpty(methodName))
            {
                invoker = null;
                return false;
            }

#if UNITY_EDITOR
            if (callState == UnityEventCallState.RuntimeOnly && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                invoker = null;
                return false;
            }
#endif

            if (!_invokerCached)
            {
                Type targetType = isStatic ? staticType?.Type : target?.GetType();
                if (targetType == null)
                {
                    invoker = null;
                    return false;
                }

                _invokerCache = CreateInvoker(targetType);
                _invokerCached = true;
            }
            else if (!isStatic && ReferenceEquals(target, null))
            {
                invoker = null;
                return false;
            }

            invoker = _invokerCache;
            return invoker != null;
        }

        public void Invoke()
        {
            if (!TryEnsureInvoker(out CachedInvoker invoker))
            {
                return;
            }

            switch (invoker.FastMode)
            {
                case CachedInvoker.FastInvokeMode.ZeroDynamic:
                    ((Action)invoker.FastDelegate)();
                    return;
                case CachedInvoker.FastInvokeMode.None:
                    invoker.Invoke(Array.Empty<object>());
                    return;
            }
        }

        // All listeners in one event invocation share the same boxed arguments.
        // Only the first listener that needs the fallback creates the array.
        internal void Invoke<T0>(T0 arg0, ref object[] fallbackArgs)
        {
            if (!TryEnsureInvoker(out CachedInvoker invoker))
            {
                return;
            }

            switch (invoker.FastMode)
            {
                case CachedInvoker.FastInvokeMode.ZeroDynamic:
                    ((Action)invoker.FastDelegate)();
                    return;
                case CachedInvoker.FastInvokeMode.SingleDynamic:
                    if (invoker.SingleDynamicIndex != 0)
                    {
                        return;
                    }
                    if (invoker.FastDelegate is Action<T0> a0)
                    {
                        a0(arg0);
                        return;
                    }
                    break;
                case CachedInvoker.FastInvokeMode.Direct2:
                case CachedInvoker.FastInvokeMode.Direct3:
                case CachedInvoker.FastInvokeMode.Direct4:
                    return;
            }

            fallbackArgs ??= new object[] { arg0 };
            invoker.Invoke(fallbackArgs);
        }

        internal void Invoke<T0, T1>(T0 arg0, T1 arg1, ref object[] fallbackArgs)
        {
            if (!TryEnsureInvoker(out CachedInvoker invoker))
            {
                return;
            }

            switch (invoker.FastMode)
            {
                case CachedInvoker.FastInvokeMode.ZeroDynamic:
                    ((Action)invoker.FastDelegate)();
                    return;
                case CachedInvoker.FastInvokeMode.SingleDynamic:
                    switch (invoker.SingleDynamicIndex)
                    {
                        case 0:
                            if (invoker.FastDelegate is Action<T0> a0)
                            {
                                a0(arg0);
                                return;
                            }
                            break;
                        case 1:
                            if (invoker.FastDelegate is Action<T1> a1)
                            {
                                a1(arg1);
                                return;
                            }
                            break;
                        default:
                            return;
                    }
                    break;
                case CachedInvoker.FastInvokeMode.Direct2:
                    if (invoker.FastDelegate is Action<T0, T1> a01)
                    {
                        a01(arg0, arg1);
                        return;
                    }
                    break;
                case CachedInvoker.FastInvokeMode.Direct3:
                case CachedInvoker.FastInvokeMode.Direct4:
                    return;
            }

            fallbackArgs ??= new object[] { arg0, arg1 };
            invoker.Invoke(fallbackArgs);
        }

        internal void Invoke<T0, T1, T2>(T0 arg0, T1 arg1, T2 arg2, ref object[] fallbackArgs)
        {
            if (!TryEnsureInvoker(out CachedInvoker invoker))
            {
                return;
            }

            switch (invoker.FastMode)
            {
                case CachedInvoker.FastInvokeMode.ZeroDynamic:
                    ((Action)invoker.FastDelegate)();
                    return;
                case CachedInvoker.FastInvokeMode.SingleDynamic:
                    switch (invoker.SingleDynamicIndex)
                    {
                        case 0:
                            if (invoker.FastDelegate is Action<T0> a0)
                            {
                                a0(arg0);
                                return;
                            }
                            break;
                        case 1:
                            if (invoker.FastDelegate is Action<T1> a1)
                            {
                                a1(arg1);
                                return;
                            }
                            break;
                        case 2:
                            if (invoker.FastDelegate is Action<T2> a2)
                            {
                                a2(arg2);
                                return;
                            }
                            break;
                        default:
                            return;
                    }
                    break;
                case CachedInvoker.FastInvokeMode.Direct2:
                    if (invoker.FastDelegate is Action<T0, T1> a01)
                    {
                        a01(arg0, arg1);
                        return;
                    }
                    break;
                case CachedInvoker.FastInvokeMode.Direct3:
                    if (invoker.FastDelegate is Action<T0, T1, T2> a012)
                    {
                        a012(arg0, arg1, arg2);
                        return;
                    }
                    break;
                case CachedInvoker.FastInvokeMode.Direct4:
                    return;
            }

            fallbackArgs ??= new object[] { arg0, arg1, arg2 };
            invoker.Invoke(fallbackArgs);
        }

        internal void Invoke<T0, T1, T2, T3>(T0 arg0, T1 arg1, T2 arg2, T3 arg3, ref object[] fallbackArgs)
        {
            if (!TryEnsureInvoker(out CachedInvoker invoker))
            {
                return;
            }

            switch (invoker.FastMode)
            {
                case CachedInvoker.FastInvokeMode.ZeroDynamic:
                    ((Action)invoker.FastDelegate)();
                    return;
                case CachedInvoker.FastInvokeMode.SingleDynamic:
                    switch (invoker.SingleDynamicIndex)
                    {
                        case 0:
                            if (invoker.FastDelegate is Action<T0> a0)
                            {
                                a0(arg0);
                                return;
                            }
                            break;
                        case 1:
                            if (invoker.FastDelegate is Action<T1> a1)
                            {
                                a1(arg1);
                                return;
                            }
                            break;
                        case 2:
                            if (invoker.FastDelegate is Action<T2> a2)
                            {
                                a2(arg2);
                                return;
                            }
                            break;
                        case 3:
                            if (invoker.FastDelegate is Action<T3> a3)
                            {
                                a3(arg3);
                                return;
                            }
                            break;
                        default:
                            return;
                    }
                    break;
                case CachedInvoker.FastInvokeMode.Direct2:
                    if (invoker.FastDelegate is Action<T0, T1> a01)
                    {
                        a01(arg0, arg1);
                        return;
                    }
                    break;
                case CachedInvoker.FastInvokeMode.Direct3:
                    if (invoker.FastDelegate is Action<T0, T1, T2> a012)
                    {
                        a012(arg0, arg1, arg2);
                        return;
                    }
                    break;
                case CachedInvoker.FastInvokeMode.Direct4:
                    if (invoker.FastDelegate is Action<T0, T1, T2, T3> a0123)
                    {
                        a0123(arg0, arg1, arg2, arg3);
                        return;
                    }
                    break;
            }

            fallbackArgs ??= new object[] { arg0, arg1, arg2, arg3 };
            invoker.Invoke(fallbackArgs);
        }

        public void Invoke(object[] args)
        {
            if (!TryEnsureInvoker(out CachedInvoker invoker))
            {
                return;
            }

            if (invoker.FastMode == CachedInvoker.FastInvokeMode.ZeroDynamic)
            {
                ((Action)invoker.FastDelegate)();
                return;
            }

            invoker.Invoke(args ?? Array.Empty<object>());
        }

        private CachedInvoker CreateInvoker(Type targetType)
        {
            PersistentArgument[] arguments = persistentArguments;
            Type[] argumentTypes = arguments.Length == 0 ? Type.EmptyTypes : new Type[arguments.Length];
            for (int index = 0; index < arguments.Length; index++)
            {
                argumentTypes[index] = arguments[index].typeReference.Type;
            }

            MethodCache methodCache = GetMethod(isStatic, staticType?.Type, target, methodName, argumentTypes);
            MethodInfo methodInfo = methodCache.MethodInfo;
            if (methodInfo == null)
            {
#if SAINTSFIELD_DEBUG
                Debug.Log($"PersistentCall: method {methodName} on {targetType} is null.");
#endif
                return null;
            }

            ParameterInfo[] methodParameters = null;
            object[] optionalDefaults = null;
            for (int index = 0; index < arguments.Length; index++)
            {
                if (arguments[index].callType != PersistentArgument.CallType.OptionalDefault)
                {
                    continue;
                }

                methodParameters ??= methodInfo.GetParameters();
                if (index >= methodParameters.Length || !methodParameters[index].IsOptional)
                {
                    return null;
                }

                optionalDefaults ??= new object[arguments.Length];
                optionalDefaults[index] = methodParameters[index].DefaultValue;
            }

            object[] resolvedDefaults = optionalDefaults ?? Array.Empty<object>();

            try
            {
                Type invokerType = GetTypedInvokerType(argumentTypes, methodInfo.ReturnType);
                if (invokerType != null)
                {
                    return (CachedInvoker)Activator.CreateInstance(invokerType, methodInfo, methodCache.InvokeTarget,
                        arguments, resolvedDefaults);
                }
            }
#pragma warning disable CS0168 // Variable is declared but never used
            catch (Exception exception)
#pragma warning restore CS0168 // Variable is declared but never used
            {
                // ignore
#if SAINTSFIELD_DEBUG
                Debug.LogWarning($"PersistentCall: could not create a typed delegate for {methodName}; using reflection. {exception}");
#endif
            }

            // Preserve unusual or >4-parameter signatures. Normal SaintsEvent calls never enter this hot path.
            return new ReflectionInvoker(methodInfo, methodCache.InvokeTarget, arguments, resolvedDefaults);
        }

        private static Type GetTypedInvokerType(Type[] argumentTypes, Type resultType)
        {
            bool returnsVoid = resultType == typeof(void);
            Type openType;
            switch (argumentTypes.Length)
            {
                case 0:
                    return returnsVoid ? typeof(VoidInvoker) : typeof(ResultInvoker<>).MakeGenericType(resultType);
                case 1:
                    openType = returnsVoid ? typeof(VoidInvoker<>) : typeof(ResultInvoker<,>);
                    break;
                case 2:
                    openType = returnsVoid ? typeof(VoidInvoker<,>) : typeof(ResultInvoker<,,>);
                    break;
                case 3:
                    openType = returnsVoid ? typeof(VoidInvoker<,,>) : typeof(ResultInvoker<,,,>);
                    break;
                case 4:
                    openType = returnsVoid ? typeof(VoidInvoker<,,,>) : typeof(ResultInvoker<,,,,>);
                    break;
                default:
                    return null;
            }

            if (returnsVoid)
            {
                return openType.MakeGenericType(argumentTypes);
            }

            Type[] genericTypes = new Type[argumentTypes.Length + 1];
            Array.Copy(argumentTypes, genericTypes, argumentTypes.Length);
            genericTypes[genericTypes.Length - 1] = resultType;
            return openType.MakeGenericType(genericTypes);
        }

        public readonly struct MethodCache
        {
            public readonly MethodInfo MethodInfo;
            public readonly object InvokeTarget;

            public MethodCache(MethodInfo methodInfo, object invokeTarget)
            {
                MethodInfo = methodInfo;
                InvokeTarget = invokeTarget;
            }
        }

        public static MethodCache GetMethod(bool isStatic, Type staticType, Object target, string methodName,
            Type[] argumentTypes)
        {
            Type targetType = isStatic ? staticType : target?.GetType();
            if (targetType == null)
            {
                return new MethodCache(null, null);
            }

            const BindingFlags flagsStatic = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
            const BindingFlags flagsInstance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                                               BindingFlags.Static;
            BindingFlags flags = isStatic ? flagsStatic : flagsInstance;
            MethodInfo method = targetType.GetMethod(methodName, flags, null, CallingConventions.Any, argumentTypes,
                null);
            return method == null
                ? new MethodCache(null, null)
                : new MethodCache(method, isStatic ? null : target);
        }

        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
            _invokerCached = false;
            _invokerCache = null;
        }
    }
}
