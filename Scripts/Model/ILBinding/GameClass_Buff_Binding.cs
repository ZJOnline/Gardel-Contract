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
    unsafe class GameClass_Buff_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.Buff);
            args = new Type[]{};
            method = type.GetMethod("get_ShowInBuffBar", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ShowInBuffBar_0);
            args = new Type[]{};
            method = type.GetMethod("get_BuffId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BuffId_1);
            args = new Type[]{};
            method = type.GetMethod("get_BuffIcon", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BuffIcon_2);
            args = new Type[]{};
            method = type.GetMethod("get_BuffNameId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BuffNameId_3);
            args = new Type[]{};
            method = type.GetMethod("get_BuffDes", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BuffDes_4);
            args = new Type[]{};
            method = type.GetMethod("get_IsDebuff", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsDebuff_5);

            field = type.GetField("CurrentLife", flag);
            app.RegisterCLRFieldGetter(field, get_CurrentLife_0);
            app.RegisterCLRFieldSetter(field, set_CurrentLife_0);
            field = type.GetField("Stack", flag);
            app.RegisterCLRFieldGetter(field, get_Stack_1);
            app.RegisterCLRFieldSetter(field, set_Stack_1);


        }


        static StackObject* get_ShowInBuffBar_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.Buff instance_of_this_method = (GameClass.Buff)typeof(GameClass.Buff).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ShowInBuffBar;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_BuffId_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.Buff instance_of_this_method = (GameClass.Buff)typeof(GameClass.Buff).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BuffId;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_BuffIcon_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.Buff instance_of_this_method = (GameClass.Buff)typeof(GameClass.Buff).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BuffIcon;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BuffNameId_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.Buff instance_of_this_method = (GameClass.Buff)typeof(GameClass.Buff).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BuffNameId;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_BuffDes_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.Buff instance_of_this_method = (GameClass.Buff)typeof(GameClass.Buff).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BuffDes;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_IsDebuff_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.Buff instance_of_this_method = (GameClass.Buff)typeof(GameClass.Buff).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsDebuff;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }


        static object get_CurrentLife_0(ref object o)
        {
            return ((GameClass.Buff)o).CurrentLife;
        }
        static void set_CurrentLife_0(ref object o, object v)
        {
            ((GameClass.Buff)o).CurrentLife = (System.Single)v;
        }
        static object get_Stack_1(ref object o)
        {
            return ((GameClass.Buff)o).Stack;
        }
        static void set_Stack_1(ref object o, object v)
        {
            ((GameClass.Buff)o).Stack = (System.Int32)v;
        }


    }
}
