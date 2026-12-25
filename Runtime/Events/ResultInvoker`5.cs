using System;
using System.Reflection;

// ReSharper disable once CheckNamespace
namespace SaintsField.Events
{
    public class ResultInvoker<T0, T1, T2, T3, TResult>: CachedInvoker
    {
        private readonly Func<T0, T1, T2, T3, TResult> _call;

        public ResultInvoker(MethodInfo method, object target, PersistentArgument[] args, object[] defaults)
            : base(args, defaults)
        {
            _call = (Func<T0, T1, T2, T3, TResult>)CreateDelegate(typeof(Func<T0, T1, T2, T3, TResult>), method, target);

            bool isFixed0 = args[0].callType != PersistentArgument.CallType.Dynamic;
            bool isFixed1 = args[1].callType != PersistentArgument.CallType.Dynamic;
            bool isFixed2 = args[2].callType != PersistentArgument.CallType.Dynamic;
            bool isFixed3 = args[3].callType != PersistentArgument.CallType.Dynamic;
            int dynamicIndex0 = isFixed0 ? -1 : args[0].invokedParameterIndex;
            int dynamicIndex1 = isFixed1 ? -1 : args[1].invokedParameterIndex;
            int dynamicIndex2 = isFixed2 ? -1 : args[2].invokedParameterIndex;
            int dynamicIndex3 = isFixed3 ? -1 : args[3].invokedParameterIndex;

            if (isFixed0 && isFixed1 && isFixed2 && isFixed3)
            {
                FastMode = FastInvokeMode.ZeroDynamic;
                FastDelegate = (Action)(() =>
                    _call(GetFixedArgument<T0>(0), GetFixedArgument<T1>(1), GetFixedArgument<T2>(2), GetFixedArgument<T3>(3)));
            }
            else if (!isFixed0 && isFixed1 && isFixed2 && isFixed3 && dynamicIndex0 >= 0)
            {
                FastMode = FastInvokeMode.SingleDynamic;
                SingleDynamicIndex = dynamicIndex0;
                FastDelegate = (Action<T0>)(a0 =>
                    _call(a0, GetFixedArgument<T1>(1), GetFixedArgument<T2>(2), GetFixedArgument<T3>(3)));
            }
            else if (isFixed0 && !isFixed1 && isFixed2 && isFixed3 && dynamicIndex1 >= 0)
            {
                FastMode = FastInvokeMode.SingleDynamic;
                SingleDynamicIndex = dynamicIndex1;
                FastDelegate = (Action<T1>)(a1 =>
                    _call(GetFixedArgument<T0>(0), a1, GetFixedArgument<T2>(2), GetFixedArgument<T3>(3)));
            }
            else if (isFixed0 && isFixed1 && !isFixed2 && isFixed3 && dynamicIndex2 >= 0)
            {
                FastMode = FastInvokeMode.SingleDynamic;
                SingleDynamicIndex = dynamicIndex2;
                FastDelegate = (Action<T2>)(a2 =>
                    _call(GetFixedArgument<T0>(0), GetFixedArgument<T1>(1), a2, GetFixedArgument<T3>(3)));
            }
            else if (isFixed0 && isFixed1 && isFixed2 && !isFixed3 && dynamicIndex3 >= 0)
            {
                FastMode = FastInvokeMode.SingleDynamic;
                SingleDynamicIndex = dynamicIndex3;
                FastDelegate = (Action<T3>)(a3 =>
                    _call(GetFixedArgument<T0>(0), GetFixedArgument<T1>(1), GetFixedArgument<T2>(2), a3));
            }
            else if (isFixed2 && isFixed3 && dynamicIndex0 == 0 && dynamicIndex1 == 1)
            {
                FastMode = FastInvokeMode.Direct2;
                FastDelegate = (Action<T0, T1>)((a0, a1) =>
                    _call(a0, a1, GetFixedArgument<T2>(2), GetFixedArgument<T3>(3)));
            }
            else if (isFixed3 && dynamicIndex0 == 0 && dynamicIndex1 == 1 && dynamicIndex2 == 2)
            {
                FastMode = FastInvokeMode.Direct3;
                FastDelegate = (Action<T0, T1, T2>)((a0, a1, a2) => _call(a0, a1, a2, GetFixedArgument<T3>(3)));
            }
            else if (dynamicIndex0 == 0 && dynamicIndex1 == 1 && dynamicIndex2 == 2 && dynamicIndex3 == 3)
            {
                FastMode = FastInvokeMode.Direct4;
                FastDelegate = (Action<T0, T1, T2, T3>)((a0, a1, a2, a3) => _call(a0, a1, a2, a3));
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
            if (!found1)
            {
                return;
            }

            (bool found2, T2 a2) = TryGetArgument<T2>(2, e);
            if (!found2)
            {
                return;
            }

            (bool found3, T3 a3) = TryGetArgument<T3>(3, e);
            if (found3)
            {
                _call(a0, a1, a2, a3);
            }
        }
    }
}
