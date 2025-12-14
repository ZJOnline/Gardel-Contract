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
    unsafe class FightLogic_Hotfix_Scripts_LogicObject_LogicObjectManager_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectManager);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.CampEnum)};
            method = type.GetMethod("GetFrontPet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetFrontPet_0);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("GetPet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPet_1);


        }


        static StackObject* GetFrontPet_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.CampEnum @camp = (FightLogic_Hotfix.Scripts.Data.CampEnum)typeof(FightLogic_Hotfix.Scripts.Data.CampEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.LogicObject.LogicObjectManager instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicObjectManager)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetFrontPet(@camp);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetPet_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @petIndex = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.LogicObject.LogicObjectManager instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicObjectManager)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetPet(@petIndex);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }



    }
}
