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
    unsafe class HoldTouchButton_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::HoldTouchButton);
            args = new Type[]{};
            method = type.GetMethod("CleanListener", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CleanListener_0);

            field = type.GetField("parameter", flag);
            app.RegisterCLRFieldGetter(field, get_parameter_0);
            app.RegisterCLRFieldSetter(field, set_parameter_0);
            field = type.GetField("parameter1", flag);
            app.RegisterCLRFieldGetter(field, get_parameter1_1);
            app.RegisterCLRFieldSetter(field, set_parameter1_1);


        }


        static StackObject* CleanListener_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::HoldTouchButton instance_of_this_method = (global::HoldTouchButton)typeof(global::HoldTouchButton).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.CleanListener();

            return __ret;
        }


        static object get_parameter_0(ref object o)
        {
            return ((global::HoldTouchButton)o).parameter;
        }
        static void set_parameter_0(ref object o, object v)
        {
            ((global::HoldTouchButton)o).parameter = (System.Object)v;
        }
        static object get_parameter1_1(ref object o)
        {
            return ((global::HoldTouchButton)o).parameter1;
        }
        static void set_parameter1_1(ref object o, object v)
        {
            ((global::HoldTouchButton)o).parameter1 = (System.Object)v;
        }


    }
}
