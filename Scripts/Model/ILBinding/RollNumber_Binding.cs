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
    unsafe class RollNumber_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::RollNumber);
            args = new Type[]{typeof(System.Int64), typeof(System.String)};
            method = type.GetMethod("SetNumber", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetNumber_0);

            field = type.GetField("duration", flag);
            app.RegisterCLRFieldGetter(field, get_duration_0);
            app.RegisterCLRFieldSetter(field, set_duration_0);
            field = type.GetField("numberChange", flag);
            app.RegisterCLRFieldGetter(field, get_numberChange_1);
            app.RegisterCLRFieldSetter(field, set_numberChange_1);
            field = type.GetField("isPlayRoll", flag);
            app.RegisterCLRFieldGetter(field, get_isPlayRoll_2);
            app.RegisterCLRFieldSetter(field, set_isPlayRoll_2);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* SetNumber_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @insId = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int64 @newValue = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            global::RollNumber instance_of_this_method = (global::RollNumber)typeof(global::RollNumber).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetNumber(@newValue, @insId);

            return __ret;
        }


        static object get_duration_0(ref object o)
        {
            return ((global::RollNumber)o).duration;
        }
        static void set_duration_0(ref object o, object v)
        {
            ((global::RollNumber)o).duration = (System.Single)v;
        }
        static object get_numberChange_1(ref object o)
        {
            return ((global::RollNumber)o).numberChange;
        }
        static void set_numberChange_1(ref object o, object v)
        {
            ((global::RollNumber)o).numberChange = (System.Action<System.Int64>)v;
        }
        static object get_isPlayRoll_2(ref object o)
        {
            return ((global::RollNumber)o).isPlayRoll;
        }
        static void set_isPlayRoll_2(ref object o, object v)
        {
            ((global::RollNumber)o).isPlayRoll = (System.Boolean)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new global::RollNumber();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
