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
    unsafe class FightLogic_Hotfix_Scripts_Skill_PetConfigUtil_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Skill.PetConfigUtil);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32), typeof(System.Int32)};
            method = type.GetMethod("GetPetSkillList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetSkillList_0);
            args = new Type[]{typeof(Excel.VirtualFightPet)};
            method = type.GetMethod("GetVirtualFightPetSkillList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetVirtualFightPetSkillList_1);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetPetConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetConfig_2);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32)};
            method = type.GetMethod("GetSpineId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetSpineId_3);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetSkillConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetSkillConfig_4);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32)};
            method = type.GetMethod("GetSkillLevelConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetSkillLevelConfig_5);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetPetSkillInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetSkillInfo_6);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetSpineConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetSpineConfig_7);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32)};
            method = type.GetMethod("PetOtherGroupFactorByLvl", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, PetOtherGroupFactorByLvl_8);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32)};
            method = type.GetMethod("MonsterOtherGroupFactorByLvl", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, MonsterOtherGroupFactorByLvl_9);


        }


        static StackObject* GetPetSkillList_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @evolution = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @lvl = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Int32 @petCfgId = ptr_of_this_method->Value;


            var result_of_this_method = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.GetPetSkillList(@petCfgId, @lvl, @evolution);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetVirtualFightPetSkillList_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            Excel.VirtualFightPet @virtualFightPetConfig = (Excel.VirtualFightPet)typeof(Excel.VirtualFightPet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.GetVirtualFightPetSkillList(@virtualFightPetConfig);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetPetConfig_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @petCfgId = ptr_of_this_method->Value;


            var result_of_this_method = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.GetPetConfig(@petCfgId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetSpineId_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @evolutionLvl = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @petCfgId = ptr_of_this_method->Value;


            var result_of_this_method = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.GetSpineId(@petCfgId, @evolutionLvl);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* GetSkillConfig_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @skillId = ptr_of_this_method->Value;


            var result_of_this_method = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.GetSkillConfig(@skillId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetSkillLevelConfig_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @skillLevel = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @skillId = ptr_of_this_method->Value;


            var result_of_this_method = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.GetSkillLevelConfig(@skillId, @skillLevel);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetPetSkillInfo_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @skillId = ptr_of_this_method->Value;


            var result_of_this_method = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.GetPetSkillInfo(@skillId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetSpineConfig_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @assetId = ptr_of_this_method->Value;


            var result_of_this_method = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.GetSpineConfig(@assetId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* PetOtherGroupFactorByLvl_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @propertymodel = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @lvl = ptr_of_this_method->Value;


            var result_of_this_method = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.PetOtherGroupFactorByLvl(@lvl, @propertymodel);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* MonsterOtherGroupFactorByLvl_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @propertymodel = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @lvl = ptr_of_this_method->Value;


            var result_of_this_method = FightLogic_Hotfix.Scripts.Skill.PetConfigUtil.MonsterOtherGroupFactorByLvl(@lvl, @propertymodel);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }



    }
}
