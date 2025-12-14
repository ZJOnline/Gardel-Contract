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
    unsafe class FightLogic_Hotfix_Scripts_Battle_FightLogic_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Battle.FightLogic);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.FightStartData), typeof(System.Action<System.Int32, System.Object[]>)};
            method = type.GetMethod("FightBegin", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, FightBegin_0);
            args = new Type[]{};
            method = type.GetMethod("FightEnd", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, FightEnd_1);
            args = new Type[]{};
            method = type.GetMethod("get_BattleLogic", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BattleLogic_2);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* FightBegin_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.Int32, System.Object[]> @eventDispatch = (System.Action<System.Int32, System.Object[]>)typeof(System.Action<System.Int32, System.Object[]>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Data.FightStartData @fightStartData = (FightLogic_Hotfix.Scripts.Data.FightStartData)typeof(FightLogic_Hotfix.Scripts.Data.FightStartData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            FightLogic_Hotfix.Scripts.Battle.FightLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.FightLogic)typeof(FightLogic_Hotfix.Scripts.Battle.FightLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.FightBegin(@fightStartData, @eventDispatch);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* FightEnd_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.FightLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.FightLogic)typeof(FightLogic_Hotfix.Scripts.Battle.FightLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.FightEnd();

            return __ret;
        }

        static StackObject* get_BattleLogic_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.FightLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.FightLogic)typeof(FightLogic_Hotfix.Scripts.Battle.FightLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BattleLogic;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new FightLogic_Hotfix.Scripts.Battle.FightLogic();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
