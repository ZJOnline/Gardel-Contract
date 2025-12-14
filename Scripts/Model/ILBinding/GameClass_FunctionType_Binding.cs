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
    unsafe class GameClass_FunctionType_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.FunctionType);
            args = new Type[]{};
            method = type.GetMethod("get_onClick", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_onClick_0);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("SetLockStatus", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetLockStatus_1);

            field = type.GetField("enumType", flag);
            app.RegisterCLRFieldGetter(field, get_enumType_0);
            app.RegisterCLRFieldSetter(field, set_enumType_0);
            field = type.GetField("ForeignInvasionGo", flag);
            app.RegisterCLRFieldGetter(field, get_ForeignInvasionGo_1);
            app.RegisterCLRFieldSetter(field, set_ForeignInvasionGo_1);


        }


        static StackObject* get_onClick_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.FunctionType instance_of_this_method = (GameClass.FunctionType)typeof(GameClass.FunctionType).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.onClick;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* SetLockStatus_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isLock = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.FunctionType instance_of_this_method = (GameClass.FunctionType)typeof(GameClass.FunctionType).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetLockStatus(@isLock);

            return __ret;
        }


        static object get_enumType_0(ref object o)
        {
            return ((GameClass.FunctionType)o).enumType;
        }
        static void set_enumType_0(ref object o, object v)
        {
            ((GameClass.FunctionType)o).enumType = (System.Int32)v;
        }
        static object get_ForeignInvasionGo_1(ref object o)
        {
            return ((GameClass.FunctionType)o).ForeignInvasionGo;
        }
        static void set_ForeignInvasionGo_1(ref object o, object v)
        {
            ((GameClass.FunctionType)o).ForeignInvasionGo = (UnityEngine.GameObject)v;
        }


    }
}
