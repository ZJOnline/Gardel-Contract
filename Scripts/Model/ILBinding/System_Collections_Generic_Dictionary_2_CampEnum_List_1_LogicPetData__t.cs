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
    unsafe class System_Collections_Generic_Dictionary_2_CampEnum_List_1_LogicPetData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.CampEnum, System.Collections.Generic.List<FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData>>);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.CampEnum)};
            method = type.GetMethod("get_Item", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Item_0);


        }


        static StackObject* get_Item_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.CampEnum @key = (FightLogic_Hotfix.Scripts.Data.CampEnum)typeof(FightLogic_Hotfix.Scripts.Data.CampEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.CampEnum, System.Collections.Generic.List<FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData>> instance_of_this_method = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.CampEnum, System.Collections.Generic.List<FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData>>)typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.CampEnum, System.Collections.Generic.List<FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData>>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method[key];

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }



    }
}
