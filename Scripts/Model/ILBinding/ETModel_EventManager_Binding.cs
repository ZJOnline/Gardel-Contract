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
    unsafe class ETModel_EventManager_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(ETModel.EventManager);
            args = new Type[]{typeof(System.Int32), typeof(System.Object[])};
            method = type.GetMethod("Dispatch", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Dispatch_0);
            args = new Type[]{typeof(System.Int32), typeof(System.Action<System.Object>)};
            method = type.GetMethod("Regist", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Regist_1);
            args = new Type[]{typeof(System.Int32), typeof(System.Action<System.Object>)};
            method = type.GetMethod("UnRegist", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UnRegist_2);
            args = new Type[]{typeof(System.Int32), typeof(System.Action)};
            method = type.GetMethod("Regist", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Regist_3);
            args = new Type[]{typeof(System.Int32), typeof(System.Action<System.Object, System.Object>)};
            method = type.GetMethod("Regist", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Regist_4);
            args = new Type[]{typeof(System.Int32), typeof(System.Action)};
            method = type.GetMethod("UnRegist", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UnRegist_5);
            args = new Type[]{typeof(System.Int32), typeof(System.Action<System.Object, System.Object>)};
            method = type.GetMethod("UnRegist", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UnRegist_6);
            args = new Type[]{typeof(System.Int32), typeof(System.Action<System.Object[]>)};
            method = type.GetMethod("Regist", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Regist_7);
            args = new Type[]{typeof(System.Int32), typeof(System.Action<System.Object[]>)};
            method = type.GetMethod("UnRegist", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UnRegist_8);
            args = new Type[]{typeof(System.Int32), typeof(System.Action<System.Object, System.Object, System.Object>)};
            method = type.GetMethod("Regist", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Regist_9);
            args = new Type[]{typeof(System.Int32), typeof(System.Action<System.Object, System.Object, System.Object>)};
            method = type.GetMethod("UnRegist", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UnRegist_10);


        }


        static StackObject* Dispatch_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Object[] @param = (System.Object[])typeof(System.Object[]).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.Dispatch(@eventIdx, @param);

            return __ret;
        }

        static StackObject* Regist_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.Object> @callback = (System.Action<System.Object>)typeof(System.Action<System.Object>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.Regist(@eventIdx, @callback);

            return __ret;
        }

        static StackObject* UnRegist_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.Object> @callback = (System.Action<System.Object>)typeof(System.Action<System.Object>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.UnRegist(@eventIdx, @callback);

            return __ret;
        }

        static StackObject* Regist_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action @callback = (System.Action)typeof(System.Action).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.Regist(@eventIdx, @callback);

            return __ret;
        }

        static StackObject* Regist_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.Object, System.Object> @callback = (System.Action<System.Object, System.Object>)typeof(System.Action<System.Object, System.Object>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.Regist(@eventIdx, @callback);

            return __ret;
        }

        static StackObject* UnRegist_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action @callback = (System.Action)typeof(System.Action).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.UnRegist(@eventIdx, @callback);

            return __ret;
        }

        static StackObject* UnRegist_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.Object, System.Object> @callback = (System.Action<System.Object, System.Object>)typeof(System.Action<System.Object, System.Object>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.UnRegist(@eventIdx, @callback);

            return __ret;
        }

        static StackObject* Regist_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.Object[]> @callback = (System.Action<System.Object[]>)typeof(System.Action<System.Object[]>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.Regist(@eventIdx, @callback);

            return __ret;
        }

        static StackObject* UnRegist_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.Object[]> @callback = (System.Action<System.Object[]>)typeof(System.Action<System.Object[]>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.UnRegist(@eventIdx, @callback);

            return __ret;
        }

        static StackObject* Regist_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.Object, System.Object, System.Object> @callback = (System.Action<System.Object, System.Object, System.Object>)typeof(System.Action<System.Object, System.Object, System.Object>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.Regist(@eventIdx, @callback);

            return __ret;
        }

        static StackObject* UnRegist_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.Object, System.Object, System.Object> @callback = (System.Action<System.Object, System.Object, System.Object>)typeof(System.Action<System.Object, System.Object, System.Object>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @eventIdx = ptr_of_this_method->Value;


            ETModel.EventManager.UnRegist(@eventIdx, @callback);

            return __ret;
        }



    }
}
