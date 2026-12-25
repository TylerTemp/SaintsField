using System;
using System.Reflection;

// ReSharper disable once CheckNamespace
namespace SaintsField.Events
{
    public abstract class CachedInvoker
    {
        public enum FastInvokeMode
        {
            None,
            ZeroDynamic,
            SingleDynamic,
            Direct2,
            Direct3,
            Direct4,
        }

        protected readonly PersistentArgument[] Arguments;
        protected readonly object[] OptionalDefaults;

        public FastInvokeMode FastMode { get; protected set; } = FastInvokeMode.None;
        public int SingleDynamicIndex { get; protected set; } = -1;
        public Delegate FastDelegate { get; protected set; }

        protected CachedInvoker(PersistentArgument[] arguments, object[] optionalDefaults)
        {
            Arguments = arguments;
            OptionalDefaults = optionalDefaults;
        }

        public abstract void Invoke(object[] eventArguments);

        protected static Delegate CreateDelegate(Type delegateType, MethodInfo methodInfo, object invokeTarget)
        {
            return methodInfo.IsStatic
                ? Delegate.CreateDelegate(delegateType, methodInfo)
                : Delegate.CreateDelegate(delegateType, invokeTarget, methodInfo);
        }

        protected static T UnboxOrDefault<T>(object rawValue)
        {
            return rawValue == null ? default : (T)rawValue;
        }

        // Cache the argument mapping, but read editable values on every invocation.
        protected T GetFixedArgument<T>(int index)
        {
            PersistentArgument argument = Arguments[index];
            object value = argument.callType == PersistentArgument.CallType.OptionalDefault
                ? OptionalDefaults[index]
                : argument.GetArgumentValue();
            return UnboxOrDefault<T>(value);
        }

        protected (bool found, T value) TryGetArgument<T>(int index, object[] eventArguments)
        {
            PersistentArgument argument = Arguments[index];
            if (argument.callType != PersistentArgument.CallType.Dynamic)
            {
                return (true, GetFixedArgument<T>(index));
            }

            int eventIndex = argument.invokedParameterIndex;
            if (eventIndex < 0 || eventIndex >= eventArguments.Length)
            {
                return (false, default);
            }

            return (true, UnboxOrDefault<T>(eventArguments[eventIndex]));
        }
    }
}
