using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

using ILRuntime.CLR.TypeSystem;
using ILRuntime.CLR.Method;
using ILRuntime.Runtime.Enviorment;
using ILRuntime.Runtime.Intepreter;
using ILRuntime.Runtime.Stack;
using ILRuntime.Reflection;
using ILRuntime.CLR.Utils;

namespace ILRuntime.Runtime.Generated
{
    unsafe class DG_Tweening_Core_ABSAnimationComponent_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(DG.Tweening.Core.ABSAnimationComponent);
            args = new Type[]{};
            method = type.GetMethod("DOPlay", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DOPlay_0);
            args = new Type[]{};
            method = type.GetMethod("DOPlayBackwards", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DOPlayBackwards_1);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("DORestart", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DORestart_2);
            args = new Type[]{};
            method = type.GetMethod("DORewind", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DORewind_3);
            args = new Type[]{};
            method = type.GetMethod("DOPause", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DOPause_4);
            args = new Type[]{};
            method = type.GetMethod("DOKill", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DOKill_5);


        }


        static StackObject* DOPlay_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            DG.Tweening.Core.ABSAnimationComponent instance_of_this_method = (DG.Tweening.Core.ABSAnimationComponent)typeof(DG.Tweening.Core.ABSAnimationComponent).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.DOPlay();

            return __ret;
        }

        static StackObject* DOPlayBackwards_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            DG.Tweening.Core.ABSAnimationComponent instance_of_this_method = (DG.Tweening.Core.ABSAnimationComponent)typeof(DG.Tweening.Core.ABSAnimationComponent).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.DOPlayBackwards();

            return __ret;
        }

        static StackObject* DORestart_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @fromHere = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            DG.Tweening.Core.ABSAnimationComponent instance_of_this_method = (DG.Tweening.Core.ABSAnimationComponent)typeof(DG.Tweening.Core.ABSAnimationComponent).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.DORestart(@fromHere);

            return __ret;
        }

        static StackObject* DORewind_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            DG.Tweening.Core.ABSAnimationComponent instance_of_this_method = (DG.Tweening.Core.ABSAnimationComponent)typeof(DG.Tweening.Core.ABSAnimationComponent).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.DORewind();

            return __ret;
        }

        static StackObject* DOPause_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            DG.Tweening.Core.ABSAnimationComponent instance_of_this_method = (DG.Tweening.Core.ABSAnimationComponent)typeof(DG.Tweening.Core.ABSAnimationComponent).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.DOPause();

            return __ret;
        }

        static StackObject* DOKill_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            DG.Tweening.Core.ABSAnimationComponent instance_of_this_method = (DG.Tweening.Core.ABSAnimationComponent)typeof(DG.Tweening.Core.ABSAnimationComponent).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.DOKill();

            return __ret;
        }



    }
}
