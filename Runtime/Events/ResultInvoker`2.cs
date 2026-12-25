using System;
using System.Reflection;

// ReSharper disable once CheckNamespace
namespace SaintsField.Events
{
    public class ResultInvoker<T0, TResult>: CachedInvoker
    {
        private readonly Func<T0, TResult> _call;

        public ResultInvoker(MethodInfo method, object target, PersistentArgument[] args, object[] defaults)
            : base(args, defaults)
        {
            _call = (Func<T0, TResult>)CreateDelegate(typeof(Func<T0, TResult>), method, target);

            bool isFixed0 = args[0].callType != PersistentArgument.CallType.Dynamic;
            int dynamicIndex0 = isFixed0 ? -1 : args[0].invokedParameterIndex;

            if (isFixed0)
            {
                FastMode = FastInvokeMode.ZeroDynamic;
                FastDelegate = (Action)(() => _call(GetFixedArgument<T0>(0)));
            }
            else if (dynamicIndex0 >= 0)
            {
                FastMode = FastInvokeMode.SingleDynamic;
                SingleDynamicIndex = dynamicIndex0;
                FastDelegate = (Action<T0>)(a0 => _call(a0));
            }
        }

        public override void Invoke(object[] e)
        {
            (bool found0, T0 a0) = TryGetArgument<T0>(0, e);
            if (found0)
            {
                _call(a0);
            }
        }
    }
}
