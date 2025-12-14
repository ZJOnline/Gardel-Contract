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
    unsafe class AnimationEventUtil_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::AnimationEventUtil);
            args = new Type[]{typeof(System.Action<System.String, System.String>)};
            method = type.GetMethod("RegistFunc", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RegistFunc_0);

            field = type.GetField("PlayeEnd", flag);
            app.RegisterCLRFieldGetter(field, get_PlayeEnd_0);
            app.RegisterCLRFieldSetter(field, set_PlayeEnd_0);


        }


        static StackObject* RegistFunc_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.String, System.String> @funcAction = (System.Action<System.String, System.String>)typeof(System.Action<System.String, System.String>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::AnimationEventUtil instance_of_this_method = (global::AnimationEventUtil)typeof(global::AnimationEventUtil).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RegistFunc(@funcAction);

            return __ret;
        }


        static object get_PlayeEnd_0(ref object o)
        {
            return ((global::AnimationEventUtil)o).PlayeEnd;
        }
        static void set_PlayeEnd_0(ref object o, object v)
        {
            ((global::AnimationEventUtil)o).PlayeEnd = (System.Action<System.String>)v;
        }


    }
}
