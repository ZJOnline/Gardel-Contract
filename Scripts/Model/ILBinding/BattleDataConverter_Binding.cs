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
    unsafe class BattleDataConverter_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(global::BattleDataConverter);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32)};
            method = type.GetMethod("GetFightMakeMonsters", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetFightMakeMonsters_0);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)};
            method = type.GetMethod("ModifyPetDataByConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ModifyPetDataByConfig_1);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetVirtualFightOperation", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetVirtualFightOperation_2);
            args = new Type[]{typeof(Excel.VirtualFightPet), typeof(FightLogic_Hotfix.Scripts.Data.CampEnum)};
            method = type.GetMethod("GetVirtualPet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetVirtualPet_3);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32)};
            method = type.GetMethod("GetRealMonsterLevel", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetRealMonsterLevel_4);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32), typeof(System.Int32), typeof(System.Int32), typeof(System.Boolean), typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)};
            method = type.GetMethod("GetLogicPetDataByConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetLogicPetDataByConfig_5);
            args = new Type[]{typeof(global::MonsterStruct), typeof(System.Int32)};
            method = type.GetMethod("GetLogicPetDataByMonsterStruct", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetLogicPetDataByMonsterStruct_6);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("IsVirtualFight", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, IsVirtualFight_7);


        }


        static StackObject* GetFightMakeMonsters_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @dynamicLvl = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @fightMakeId = ptr_of_this_method->Value;


            var result_of_this_method = global::BattleDataConverter.GetFightMakeMonsters(@fightMakeId, @dynamicLvl);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* ModifyPetDataByConfig_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData @logicPetData = (FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)typeof(FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::BattleDataConverter.ModifyPetDataByConfig(@logicPetData);

            return __ret;
        }

        static StackObject* GetVirtualFightOperation_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @virtualFightId = ptr_of_this_method->Value;


            var result_of_this_method = global::BattleDataConverter.GetVirtualFightOperation(@virtualFightId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetVirtualPet_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.CampEnum @camp = (FightLogic_Hotfix.Scripts.Data.CampEnum)typeof(FightLogic_Hotfix.Scripts.Data.CampEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            Excel.VirtualFightPet @virtualFightPetConfig = (Excel.VirtualFightPet)typeof(Excel.VirtualFightPet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = global::BattleDataConverter.GetVirtualPet(@virtualFightPetConfig, @camp);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetRealMonsterLevel_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @dynamicLvl = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @level = ptr_of_this_method->Value;


            var result_of_this_method = global::BattleDataConverter.GetRealMonsterLevel(@level, @dynamicLvl);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* GetLogicPetDataByConfig_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 6);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64> @valueDic = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Boolean @isBoss = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Int32 @evolution = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            System.Int32 @rarity = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 5);
            System.Int32 @lvl = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 6);
            System.Int32 @monsterId = ptr_of_this_method->Value;


            var result_of_this_method = global::BattleDataConverter.GetLogicPetDataByConfig(@monsterId, @lvl, @rarity, @evolution, @isBoss, @valueDic);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetLogicPetDataByMonsterStruct_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @index = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::MonsterStruct @monsterStruct = (global::MonsterStruct)typeof(global::MonsterStruct).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = global::BattleDataConverter.GetLogicPetDataByMonsterStruct(@monsterStruct, @index);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* IsVirtualFight_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @battleSubType = ptr_of_this_method->Value;


            var result_of_this_method = global::BattleDataConverter.IsVirtualFight(@battleSubType);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }



    }
}
