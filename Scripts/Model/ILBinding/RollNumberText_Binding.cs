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
    unsafe class RollNumberText_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::RollNumberText);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("SetText", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetText_0);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("set_IsPlayRoll", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_IsPlayRoll_1);
            args = new Type[]{typeof(System.Int64), typeof(System.Func<System.Int64, System.String>), typeof(System.String)};
            method = type.GetMethod("SetNumber", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetNumber_2);

            field = type.GetField("numberChange", flag);
            app.RegisterCLRFieldGetter(field, get_numberChange_0);
            app.RegisterCLRFieldSetter(field, set_numberChange_0);


        }


        static StackObject* SetText_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @value = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::RollNumberText instance_of_this_method = (global::RollNumberText)typeof(global::RollNumberText).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetText(@value);

            return __ret;
        }

        static StackObject* set_IsPlayRoll_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @value = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::RollNumberText instance_of_this_method = (global::RollNumberText)typeof(global::RollNumberText).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.IsPlayRoll = value;

            return __ret;
        }

        static StackObject* SetNumber_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 4);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @insId = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Func<System.Int64, System.String> @formatFunc = (System.Func<System.Int64, System.String>)typeof(System.Func<System.Int64, System.String>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Int64 @newValue = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            global::RollNumberText instance_of_this_method = (global::RollNumberText)typeof(global::RollNumberText).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SetNumber(@newValue, @formatFunc, @insId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_numberChange_0(ref object o)
        {
            return ((global::RollNumberText)o).numberChange;
        }
        static void set_numberChange_0(ref object o, object v)
        {
            ((global::RollNumberText)o).numberChange = (System.Action<System.Int64>)v;
        }


    }
}
