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
    unsafe class StoreListener_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::StoreListener);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("GetLocalStr", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetLocalStr_0);
            args = new Type[]{};
            method = type.GetMethod("Restore", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Restore_1);
            args = new Type[]{};
            method = type.GetMethod("get_Controller", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Controller_2);

            field = type.GetField("serverIndex", flag);
            app.RegisterCLRFieldGetter(field, get_serverIndex_0);
            app.RegisterCLRFieldSetter(field, set_serverIndex_0);
            field = type.GetField("OnPurchaseComplete", flag);
            app.RegisterCLRFieldGetter(field, get_OnPurchaseComplete_1);
            app.RegisterCLRFieldSetter(field, set_OnPurchaseComplete_1);
            field = type.GetField("CreatePayOrderFailed", flag);
            app.RegisterCLRFieldGetter(field, get_CreatePayOrderFailed_2);
            app.RegisterCLRFieldSetter(field, set_CreatePayOrderFailed_2);
            field = type.GetField("ReportFailed", flag);
            app.RegisterCLRFieldGetter(field, get_ReportFailed_3);
            app.RegisterCLRFieldSetter(field, set_ReportFailed_3);
            field = type.GetField("OnPurchaseFailedAction", flag);
            app.RegisterCLRFieldGetter(field, get_OnPurchaseFailedAction_4);
            app.RegisterCLRFieldSetter(field, set_OnPurchaseFailedAction_4);

            args = new Type[]{typeof(System.Collections.Generic.Dictionary<System.Int32, System.String>), typeof(System.Action<UnityEngine.Purchasing.InitializationFailureReason>), typeof(System.Action)};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* GetLocalStr_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @productId = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::StoreListener instance_of_this_method = (global::StoreListener)typeof(global::StoreListener).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetLocalStr(@productId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* Restore_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::StoreListener instance_of_this_method = (global::StoreListener)typeof(global::StoreListener).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Restore();

            return __ret;
        }

        static StackObject* get_Controller_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::StoreListener instance_of_this_method = (global::StoreListener)typeof(global::StoreListener).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.Controller;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_serverIndex_0(ref object o)
        {
            return global::StoreListener.serverIndex;
        }
        static void set_serverIndex_0(ref object o, object v)
        {
            global::StoreListener.serverIndex = (System.String)v;
        }
        static object get_OnPurchaseComplete_1(ref object o)
        {
            return ((global::StoreListener)o).OnPurchaseComplete;
        }
        static void set_OnPurchaseComplete_1(ref object o, object v)
        {
            ((global::StoreListener)o).OnPurchaseComplete = (System.Action<System.String>)v;
        }
        static object get_CreatePayOrderFailed_2(ref object o)
        {
            return ((global::StoreListener)o).CreatePayOrderFailed;
        }
        static void set_CreatePayOrderFailed_2(ref object o, object v)
        {
            ((global::StoreListener)o).CreatePayOrderFailed = (System.Action<GPPlatform.CreatePayOrder.Output>)v;
        }
        static object get_ReportFailed_3(ref object o)
        {
            return ((global::StoreListener)o).ReportFailed;
        }
        static void set_ReportFailed_3(ref object o, object v)
        {
            ((global::StoreListener)o).ReportFailed = (System.Action)v;
        }
        static object get_OnPurchaseFailedAction_4(ref object o)
        {
            return ((global::StoreListener)o).OnPurchaseFailedAction;
        }
        static void set_OnPurchaseFailedAction_4(ref object o, object v)
        {
            ((global::StoreListener)o).OnPurchaseFailedAction = (System.Action<UnityEngine.Purchasing.Product, UnityEngine.Purchasing.PurchaseFailureReason>)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);
            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action @successCall = (System.Action)typeof(System.Action).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Action<UnityEngine.Purchasing.InitializationFailureReason> @failCall = (System.Action<UnityEngine.Purchasing.InitializationFailureReason>)typeof(System.Action<UnityEngine.Purchasing.InitializationFailureReason>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Collections.Generic.Dictionary<System.Int32, System.String> @recharges = (System.Collections.Generic.Dictionary<System.Int32, System.String>)typeof(System.Collections.Generic.Dictionary<System.Int32, System.String>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = new global::StoreListener(@recharges, @failCall, @successCall);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
