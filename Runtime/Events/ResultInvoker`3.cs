using System;
using System.Reflection;

// ReSharper disable once CheckNamespace
namespace SaintsField.Events
{
    public class ResultInvoker<T0, T1, TResult>: CachedInvoker
    {
        private readonly Func<T0, T1, TResult> _call;

        public ResultInvoker(MethodInfo method, object target, PersistentArgument[] args, object[] defaults)
            : base(args, defaults)
        {
            _call = (Func<T0, T1, TResult>)CreateDelegate(typeof(Func<T0, T1, TResult>), method, target);

            bool isFixed0 = args[0].callType != PersistentArgument.CallType.Dynamic;
            bool isFixed1 = args[1].callType != PersistentArgument.CallType.Dynamic;
            int dynamicIndex0 = isFixed0 ? -1 : args[0].invokedParameterIndex;
            int dynamicIndex1 = isFixed1 ? -1 : args[1].invokedParameterIndex;

            if (isFixed0 && isFixed1)
            {
                FastMode = FastInvokeMode.ZeroDynamic;
                FastDelegate = (Action)(() => _call(GetFixedArgument<T0>(0), GetFixedArgument<T1>(1)));
            }
            else if (!isFixed0 && isFixed1 && dynamicIndex0 >= 0)
            {
                FastMode = FastInvokeMode.SingleDynamic;
                SingleDynamicIndex = dynamicIndex0;
                FastDelegate = (Action<T0>)(a0 => _call(a0, GetFixedArgument<T1>(1)));
            }
            else if (isFixed0 && !isFixed1 && dynamicIndex1 >= 0)
            {
                FastMode = FastInvokeMode.SingleDynamic;
                SingleDynamicIndex = dynamicIndex1;
                FastDelegate = (Action<T1>)(a1 => _call(GetFixedArgument<T0>(0), a1));
            }
            else if (!isFixed0 && !isFixed1)
            {
                if (dynamicIndex0 == 0 && dynamicIndex1 == 1)
                {
                    FastMode = FastInvokeMode.Direct2;
                    FastDelegate = (Action<T0, T1>)((a0, a1) => _call(a0, a1));
                }
                else if (dynamicIndex0 == 1 && dynamicIndex1 == 0)
                {
                    FastMode = FastInvokeMode.Direct2;
                    FastDelegate = (Action<T1, T0>)((a0, a1) => _call(a1, a0));
                }
            }
        }

        public override void Invoke(object[] e)
        {
            (bool found0, T0 a0) = TryGetArgument<T0>(0, e);
            if (!found0)
            {
                return;
            }

            (bool found1, T1 a1) = TryGetArgument<T1>(1, e);
            if (found1)
            {
                _call(a0, a1);
            }
        }
    }
}
