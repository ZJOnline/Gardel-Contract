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
    unsafe class FightLogic_Hotfix_Scripts_LogicObject_LogicLiveObject_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject);
            args = new Type[]{};
            method = type.GetMethod("get_SpineId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SpineId_0);
            args = new Type[]{};
            method = type.GetMethod("get_CurHp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_CurHp_1);
            args = new Type[]{};
            method = type.GetMethod("get_MaxHp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MaxHp_2);
            args = new Type[]{};
            method = type.GetMethod("get_IsDead", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsDead_3);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("EnableAI", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, EnableAI_4);


        }


        static StackObject* get_SpineId_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SpineId;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_CurHp_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CurHp;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_MaxHp_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MaxHp;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_IsDead_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsDead;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* EnableAI_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isEnable = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.EnableAI(@isEnable);

            return __ret;
        }



    }
}
