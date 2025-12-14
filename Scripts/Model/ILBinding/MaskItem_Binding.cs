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
    unsafe class MaskItem_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::MaskItem);
            args = new Type[]{};
            method = type.GetMethod("get_LastOverLap", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LastOverLap_0);

            field = type.GetField("HostRectTrans", flag);
            app.RegisterCLRFieldGetter(field, get_HostRectTrans_0);
            app.RegisterCLRFieldSetter(field, set_HostRectTrans_0);
            field = type.GetField("ViewPort", flag);
            app.RegisterCLRFieldGetter(field, get_ViewPort_1);
            app.RegisterCLRFieldSetter(field, set_ViewPort_1);


        }


        static StackObject* get_LastOverLap_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::MaskItem instance_of_this_method = (global::MaskItem)typeof(global::MaskItem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LastOverLap;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }


        static object get_HostRectTrans_0(ref object o)
        {
            return ((global::MaskItem)o).HostRectTrans;
        }
        static void set_HostRectTrans_0(ref object o, object v)
        {
            ((global::MaskItem)o).HostRectTrans = (UnityEngine.RectTransform)v;
        }
        static object get_ViewPort_1(ref object o)
        {
            return ((global::MaskItem)o).ViewPort;
        }
        static void set_ViewPort_1(ref object o, object v)
        {
            ((global::MaskItem)o).ViewPort = (UnityEngine.RectTransform)v;
        }


    }
}
