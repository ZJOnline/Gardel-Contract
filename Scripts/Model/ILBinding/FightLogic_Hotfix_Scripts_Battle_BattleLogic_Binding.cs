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
    unsafe class FightLogic_Hotfix_Scripts_Battle_BattleLogic_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.FightStartData)};
            method = type.GetMethod("SetData", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetData_0);
            args = new Type[]{};
            method = type.GetMethod("Dispose", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Dispose_1);
            args = new Type[]{};
            method = type.GetMethod("get_BattleId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BattleId_2);
            args = new Type[]{};
            method = type.GetMethod("get_WinCamp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_WinCamp_3);
            args = new Type[]{};
            method = type.GetMethod("get_ResultParam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ResultParam_4);
            args = new Type[]{};
            method = type.GetMethod("get_RemainPet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_RemainPet_5);
            args = new Type[]{};
            method = type.GetMethod("get_FrameCount", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_FrameCount_6);
            args = new Type[]{};
            method = type.GetMethod("get_BattleSubType", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BattleSubType_7);
            args = new Type[]{};
            method = type.GetMethod("get_FightMakeConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_FightMakeConfig_8);
            args = new Type[]{};
            method = type.GetMethod("get_SelfCamp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfCamp_9);
            args = new Type[]{};
            method = type.GetMethod("get_SelfPlayerBaseInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfPlayerBaseInfo_10);
            args = new Type[]{};
            method = type.GetMethod("get_EnemyPlayerBaseInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_EnemyPlayerBaseInfo_11);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.CampEnum)};
            method = type.GetMethod("GetPetDataList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetDataList_12);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("GetStatisticData", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetStatisticData_13);
            args = new Type[]{};
            method = type.GetMethod("get_IsFinish", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsFinish_14);
            args = new Type[]{};
            method = type.GetMethod("get_FightStartData", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_FightStartData_15);
            args = new Type[]{};
            method = type.GetMethod("get_PlayMode", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PlayMode_16);
            args = new Type[]{};
            method = type.GetMethod("get_IsClientBattle", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsClientBattle_17);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("set_IsStart", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_IsStart_18);
            args = new Type[]{};
            method = type.GetMethod("get_EventComponent", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_EventComponent_19);
            args = new Type[]{};
            method = type.GetMethod("get_IsStart", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsStart_20);
            args = new Type[]{};
            method = type.GetMethod("get_IsReady", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsReady_21);
            args = new Type[]{};
            method = type.GetMethod("get_BattleType", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BattleType_22);
            args = new Type[]{};
            method = type.GetMethod("get_BattleRuleType", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BattleRuleType_23);
            args = new Type[]{};
            method = type.GetMethod("get_EnemyCamp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_EnemyCamp_24);
            args = new Type[]{};
            method = type.GetMethod("get_BattleTime", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BattleTime_25);
            args = new Type[]{};
            method = type.GetMethod("get_BattleReadyLeftTime", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BattleReadyLeftTime_26);
            args = new Type[]{};
            method = type.GetMethod("get_BattleLeftTime", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BattleLeftTime_27);
            args = new Type[]{};
            method = type.GetMethod("get_MapConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MapConfig_28);
            args = new Type[]{};
            method = type.GetMethod("get_SelfDropPetCDTick", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfDropPetCDTick_29);
            args = new Type[]{};
            method = type.GetMethod("get_LeftMonsterCount", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LeftMonsterCount_30);
            args = new Type[]{};
            method = type.GetMethod("get_AllLiveObjects", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_AllLiveObjects_31);
            args = new Type[]{};
            method = type.GetMethod("GetSelfPlayerInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetSelfPlayerInfo_32);
            args = new Type[]{};
            method = type.GetMethod("GetEnemyPlayerInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetEnemyPlayerInfo_33);
            args = new Type[]{};
            method = type.GetMethod("get_SelfBasement", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfBasement_34);
            args = new Type[]{};
            method = type.GetMethod("get_EnemyHasBasement", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_EnemyHasBasement_35);
            args = new Type[]{};
            method = type.GetMethod("get_EnemyBasement", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_EnemyBasement_36);
            args = new Type[]{};
            method = type.GetMethod("get_BossCurHp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BossCurHp_37);
            args = new Type[]{};
            method = type.GetMethod("get_BossMaxHp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BossMaxHp_38);
            args = new Type[]{};
            method = type.GetMethod("get_BondComponent", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BondComponent_39);
            args = new Type[]{};
            method = type.GetMethod("get_DisplayBuffDic", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_DisplayBuffDic_40);
            args = new Type[]{};
            method = type.GetMethod("get_BuffFightUIEffectSet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BuffFightUIEffectSet_41);
            args = new Type[]{};
            method = type.GetMethod("get_AllPetDataDic", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_AllPetDataDic_42);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.CampEnum)};
            method = type.GetMethod("GetOnBattlePetList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetOnBattlePetList_43);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.CampEnum)};
            method = type.GetMethod("GetOnBattlePetMaxNum", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetOnBattlePetMaxNum_44);
            args = new Type[]{};
            method = type.GetMethod("get_SelfHasFriendPets", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfHasFriendPets_45);
            args = new Type[]{};
            method = type.GetMethod("get_SelfIsUsedFriendPets", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfIsUsedFriendPets_46);
            args = new Type[]{};
            method = type.GetMethod("get_SelfPlayerSkillList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfPlayerSkillList_47);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("IsSelfPlayerSkillCanUse", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, IsSelfPlayerSkillCanUse_48);
            args = new Type[]{};
            method = type.GetMethod("get_SelfAllCardList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfAllCardList_49);
            args = new Type[]{};
            method = type.GetMethod("get_SelfRemainCardList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfRemainCardList_50);
            args = new Type[]{};
            method = type.GetMethod("get_SelfCanDropPetNum", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfCanDropPetNum_51);
            args = new Type[]{};
            method = type.GetMethod("get_SelfOnBattlePetNum", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfOnBattlePetNum_52);
            args = new Type[]{};
            method = type.GetMethod("get_SelfRemainCardCount", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfRemainCardCount_53);
            args = new Type[]{};
            method = type.GetMethod("get_KeyFrames", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_KeyFrames_54);
            args = new Type[]{};
            method = type.GetMethod("get_ActivityBossTotalDmg", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ActivityBossTotalDmg_55);
            args = new Type[]{typeof(global::WinCampEnum)};
            method = type.GetMethod("WinCampToResult", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, WinCampToResult_56);
            args = new Type[]{typeof(global::BattleResultEnum)};
            method = type.GetMethod("ResultToWinCamp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ResultToWinCamp_57);
            args = new Type[]{};
            method = type.GetMethod("GetStarDic", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetStarDic_58);
            args = new Type[]{};
            method = type.GetMethod("GetStarNum", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetStarNum_59);
            args = new Type[]{};
            method = type.GetMethod("get_HasBoss", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_HasBoss_60);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.CampEnum)};
            method = type.GetMethod("CanManual", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CanManual_61);
            args = new Type[]{};
            method = type.GetMethod("get_SelfBattleLineX2", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfBattleLineX2_62);
            args = new Type[]{};
            method = type.GetMethod("get_SelfBattleLineX1", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfBattleLineX1_63);
            args = new Type[]{};
            method = type.GetMethod("get_LogicObjectManager", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LogicObjectManager_64);
            args = new Type[]{};
            method = type.GetMethod("get_AllObjects", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_AllObjects_65);
            args = new Type[]{typeof(global::BattleResultEnum), typeof(System.Boolean), typeof(System.Boolean)};
            method = type.GetMethod("OnFinish", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, OnFinish_66);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.LogicData.LogicDataBase)};
            method = type.GetMethod("CreateLogicObject", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CreateLogicObject_67);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("ForceFinish", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ForceFinish_68);

            field = type.GetField("DragDropPetCD", flag);
            app.RegisterCLRFieldGetter(field, get_DragDropPetCD_0);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* SetData_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.FightStartData @fightStartData = (FightLogic_Hotfix.Scripts.Data.FightStartData)typeof(FightLogic_Hotfix.Scripts.Data.FightStartData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetData(@fightStartData);

            return __ret;
        }

        static StackObject* Dispose_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Dispose();

            return __ret;
        }

        static StackObject* get_BattleId_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BattleId;

            __ret->ObjectType = ObjectTypes.Long;
            *(long*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_WinCamp_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.WinCamp;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_ResultParam_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ResultParam;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_RemainPet_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.RemainPet;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_FrameCount_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.FrameCount;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_BattleSubType_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BattleSubType;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_FightMakeConfig_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.FightMakeConfig;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SelfCamp_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfCamp;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SelfPlayerBaseInfo_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfPlayerBaseInfo;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_EnemyPlayerBaseInfo_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.EnemyPlayerBaseInfo;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetPetDataList_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.CampEnum @camp = (FightLogic_Hotfix.Scripts.Data.CampEnum)typeof(FightLogic_Hotfix.Scripts.Data.CampEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetPetDataList(@camp);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetStatisticData_13(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @petIndex = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetStatisticData(@petIndex);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_IsFinish_14(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsFinish;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_FightStartData_15(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.FightStartData;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_PlayMode_16(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PlayMode;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_IsClientBattle_17(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsClientBattle;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* set_IsStart_18(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @value = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.IsStart = value;

            return __ret;
        }

        static StackObject* get_EventComponent_19(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.EventComponent;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_IsStart_20(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsStart;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_IsReady_21(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsReady;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_BattleType_22(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BattleType;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BattleRuleType_23(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BattleRuleType;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_EnemyCamp_24(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.EnemyCamp;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BattleTime_25(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BattleTime;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BattleReadyLeftTime_26(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BattleReadyLeftTime;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BattleLeftTime_27(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BattleLeftTime;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_MapConfig_28(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MapConfig;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SelfDropPetCDTick_29(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfDropPetCDTick;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_LeftMonsterCount_30(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LeftMonsterCount;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_AllLiveObjects_31(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.AllLiveObjects;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetSelfPlayerInfo_32(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetSelfPlayerInfo();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetEnemyPlayerInfo_33(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetEnemyPlayerInfo();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SelfBasement_34(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfBasement;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_EnemyHasBasement_35(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.EnemyHasBasement;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_EnemyBasement_36(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.EnemyBasement;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BossCurHp_37(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BossCurHp;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BossMaxHp_38(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BossMaxHp;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BondComponent_39(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BondComponent;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_DisplayBuffDic_40(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.DisplayBuffDic;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BuffFightUIEffectSet_41(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BuffFightUIEffectSet;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_AllPetDataDic_42(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.AllPetDataDic;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetOnBattlePetList_43(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.CampEnum @camp = (FightLogic_Hotfix.Scripts.Data.CampEnum)typeof(FightLogic_Hotfix.Scripts.Data.CampEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetOnBattlePetList(@camp);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetOnBattlePetMaxNum_44(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.CampEnum @camp = (FightLogic_Hotfix.Scripts.Data.CampEnum)typeof(FightLogic_Hotfix.Scripts.Data.CampEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetOnBattlePetMaxNum(@camp);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_SelfHasFriendPets_45(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfHasFriendPets;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_SelfIsUsedFriendPets_46(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfIsUsedFriendPets;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_SelfPlayerSkillList_47(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfPlayerSkillList;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* IsSelfPlayerSkillCanUse_48(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @skillId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsSelfPlayerSkillCanUse(@skillId);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_SelfAllCardList_49(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfAllCardList;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SelfRemainCardList_50(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfRemainCardList;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SelfCanDropPetNum_51(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfCanDropPetNum;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_SelfOnBattlePetNum_52(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfOnBattlePetNum;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_SelfRemainCardCount_53(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfRemainCardCount;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_KeyFrames_54(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.KeyFrames;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_ActivityBossTotalDmg_55(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ActivityBossTotalDmg;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* WinCampToResult_56(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::WinCampEnum @winCamp = (global::WinCampEnum)typeof(global::WinCampEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.WinCampToResult(@winCamp);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* ResultToWinCamp_57(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::BattleResultEnum @result = (global::BattleResultEnum)typeof(global::BattleResultEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ResultToWinCamp(@result);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetStarDic_58(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetStarDic();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetStarNum_59(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetStarNum();

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_HasBoss_60(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.HasBoss;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* CanManual_61(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.CampEnum @camp = (FightLogic_Hotfix.Scripts.Data.CampEnum)typeof(FightLogic_Hotfix.Scripts.Data.CampEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CanManual(@camp);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_SelfBattleLineX2_62(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfBattleLineX2;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SelfBattleLineX1_63(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfBattleLineX1;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_LogicObjectManager_64(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LogicObjectManager;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_AllObjects_65(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.AllObjects;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* OnFinish_66(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 4);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isGm = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Boolean @isTimeOut = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            global::BattleResultEnum @result = (global::BattleResultEnum)typeof(global::BattleResultEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.OnFinish(@result, @isTimeOut, @isGm);

            return __ret;
        }

        static StackObject* CreateLogicObject_67(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.LogicData.LogicDataBase @data = (FightLogic_Hotfix.Scripts.Data.LogicData.LogicDataBase)typeof(FightLogic_Hotfix.Scripts.Data.LogicData.LogicDataBase).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CreateLogicObject(@data);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* ForceFinish_68(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @winCamp = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ForceFinish(@winCamp);

            return __ret;
        }


        static object get_DragDropPetCD_0(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Battle.BattleLogic)o).DragDropPetCD;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new FightLogic_Hotfix.Scripts.Battle.BattleLogic();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
