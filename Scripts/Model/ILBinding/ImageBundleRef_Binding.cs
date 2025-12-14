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
    unsafe class ImageBundleRef_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::ImageBundleRef);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("set_BundleName", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_BundleName_0);

            field = type.GetField("HostComponent", flag);
            app.RegisterCLRFieldGetter(field, get_HostComponent_0);
            app.RegisterCLRFieldSetter(field, set_HostComponent_0);
            field = type.GetField("OnDestroyCallback", flag);
            app.RegisterCLRFieldGetter(field, get_OnDestroyCallback_1);
            app.RegisterCLRFieldSetter(field, set_OnDestroyCallback_1);


        }


        static StackObject* set_BundleName_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @value = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::ImageBundleRef instance_of_this_method = (global::ImageBundleRef)typeof(global::ImageBundleRef).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.BundleName = value;

            return __ret;
        }


        static object get_HostComponent_0(ref object o)
        {
            return ((global::ImageBundleRef)o).HostComponent;
        }
        static void set_HostComponent_0(ref object o, object v)
        {
            ((global::ImageBundleRef)o).HostComponent = (UnityEngine.Component)v;
        }
        static object get_OnDestroyCallback_1(ref object o)
        {
            return ((global::ImageBundleRef)o).OnDestroyCallback;
        }
        static void set_OnDestroyCallback_1(ref object o, object v)
        {
            ((global::ImageBundleRef)o).OnDestroyCallback = (System.Action<System.String, System.Int32, UnityEngine.Component>)v;
        }


    }
}
