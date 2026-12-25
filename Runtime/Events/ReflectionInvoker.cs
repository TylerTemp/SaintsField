using System;
using System.Reflection;

// ReSharper disable once CheckNamespace
namespace SaintsField.Events
{
    public class ReflectionInvoker: CachedInvoker
    {
        private readonly MethodInfo _method;
        private readonly object _target;
        private readonly object[] _reusableValues;
        private bool _inUse;

        public ReflectionInvoker(MethodInfo method, object target, PersistentArgument[] args, object[] defaults)
            : base(args, defaults)
        {
            _method = method;
            _target = target;
            _reusableValues = args.Length == 0 ? Array.Empty<object>() : new object[args.Length];

            foreach (PersistentArgument argument in args)
            {
                if (argument.callType == PersistentArgument.CallType.Dynamic)
                {
                    return;
                }
            }

            FastMode = FastInvokeMode.ZeroDynamic;
            FastDelegate = (Action)(() => Invoke(Array.Empty<object>()));
        }

        public override void Invoke(object[] eventArguments)
        {
            // Nested invocations need their own buffer until MethodInfo.Invoke returns.
            bool pooled = !_inUse;
            object[] values = pooled ? _reusableValues : new object[Arguments.Length];
            _inUse = true;
            try
            {
                for (int index = 0; index < values.Length; index++)
                {
                    (bool found, object value) = TryGetArgument<object>(index, eventArguments);
                    if (!found)
                    {
                        return;
                    }
                    values[index] = value;
                }

                _method.Invoke(_target, values);
            }
            finally
            {
                if (pooled)
                {
                    Array.Clear(values, 0, values.Length);
                    _inUse = false;
                }
            }
        }
    }
}
