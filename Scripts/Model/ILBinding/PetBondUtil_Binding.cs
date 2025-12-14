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
    unsafe class PetBondUtil_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(global::PetBondUtil);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32)};
            method = type.GetMethod("GetPetBondConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetBondConfig_0);
            args = new Type[]{typeof(System.Collections.Generic.Dictionary<System.Int32, System.Int32>), typeof(System.Boolean)};
            method = type.GetMethod("GetBuffIdsFactorByNumDic", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetBuffIdsFactorByNumDic_1);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetBondPowerFactorByFightMake", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetBondPowerFactorByFightMake_2);


        }


        static StackObject* GetPetBondConfig_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @bondLvl = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @race = ptr_of_this_method->Value;


            var result_of_this_method = global::PetBondUtil.GetPetBondConfig(@race, @bondLvl);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetBuffIdsFactorByNumDic_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isMonster = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Collections.Generic.Dictionary<System.Int32, System.Int32> @numDic = (System.Collections.Generic.Dictionary<System.Int32, System.Int32>)typeof(System.Collections.Generic.Dictionary<System.Int32, System.Int32>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = global::PetBondUtil.GetBuffIdsFactorByNumDic(@numDic, @isMonster);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetBondPowerFactorByFightMake_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @fightMakeId = ptr_of_this_method->Value;


            var result_of_this_method = global::PetBondUtil.GetBondPowerFactorByFightMake(@fightMakeId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }



    }
}
