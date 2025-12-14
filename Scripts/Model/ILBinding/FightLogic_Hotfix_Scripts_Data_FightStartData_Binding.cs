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
    unsafe class FightLogic_Hotfix_Scripts_Data_FightStartData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Data.FightStartData);
            args = new Type[]{typeof(Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData>)};
            method = type.GetMethod("SetKeyFrames", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetKeyFrames_0);

            field = type.GetField("openExternalAuto", flag);
            app.RegisterCLRFieldGetter(field, get_openExternalAuto_0);
            app.RegisterCLRFieldSetter(field, set_openExternalAuto_0);
            field = type.GetField("playMode", flag);
            app.RegisterCLRFieldGetter(field, get_playMode_1);
            app.RegisterCLRFieldSetter(field, set_playMode_1);
            field = type.GetField("battleId", flag);
            app.RegisterCLRFieldGetter(field, get_battleId_2);
            app.RegisterCLRFieldSetter(field, set_battleId_2);
            field = type.GetField("camp", flag);
            app.RegisterCLRFieldGetter(field, get_camp_3);
            app.RegisterCLRFieldSetter(field, set_camp_3);
            field = type.GetField("battleType", flag);
            app.RegisterCLRFieldGetter(field, get_battleType_4);
            app.RegisterCLRFieldSetter(field, set_battleType_4);
            field = type.GetField("battleSubType", flag);
            app.RegisterCLRFieldGetter(field, get_battleSubType_5);
            app.RegisterCLRFieldSetter(field, set_battleSubType_5);
            field = type.GetField("ruleType", flag);
            app.RegisterCLRFieldGetter(field, get_ruleType_6);
            app.RegisterCLRFieldSetter(field, set_ruleType_6);
            field = type.GetField("fightMakeId", flag);
            app.RegisterCLRFieldGetter(field, get_fightMakeId_7);
            app.RegisterCLRFieldSetter(field, set_fightMakeId_7);
            field = type.GetField("fightParams", flag);
            app.RegisterCLRFieldGetter(field, get_fightParams_8);
            app.RegisterCLRFieldSetter(field, set_fightParams_8);
            field = type.GetField("randSeed", flag);
            app.RegisterCLRFieldGetter(field, get_randSeed_9);
            app.RegisterCLRFieldSetter(field, set_randSeed_9);
            field = type.GetField("monsterDynamicLvl", flag);
            app.RegisterCLRFieldGetter(field, get_monsterDynamicLvl_10);
            app.RegisterCLRFieldSetter(field, set_monsterDynamicLvl_10);
            field = type.GetField("playerInfoList", flag);
            app.RegisterCLRFieldGetter(field, get_playerInfoList_11);
            app.RegisterCLRFieldSetter(field, set_playerInfoList_11);
            field = type.GetField("campExtendInfo", flag);
            app.RegisterCLRFieldGetter(field, get_campExtendInfo_12);
            app.RegisterCLRFieldSetter(field, set_campExtendInfo_12);
            field = type.GetField("remainMonsters", flag);
            app.RegisterCLRFieldGetter(field, get_remainMonsters_13);
            app.RegisterCLRFieldSetter(field, set_remainMonsters_13);
            field = type.GetField("isClientBattle", flag);
            app.RegisterCLRFieldGetter(field, get_isClientBattle_14);
            app.RegisterCLRFieldSetter(field, set_isClientBattle_14);
            field = type.GetField("virtualFightId", flag);
            app.RegisterCLRFieldGetter(field, get_virtualFightId_15);
            app.RegisterCLRFieldSetter(field, set_virtualFightId_15);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* SetKeyFrames_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData> @keyFrames = (Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData>)typeof(Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Data.FightStartData instance_of_this_method = (FightLogic_Hotfix.Scripts.Data.FightStartData)typeof(FightLogic_Hotfix.Scripts.Data.FightStartData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SetKeyFrames(@keyFrames);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }


        static object get_openExternalAuto_0(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).openExternalAuto;
        }
        static void set_openExternalAuto_0(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).openExternalAuto = (System.Boolean)v;
        }
        static object get_playMode_1(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).playMode;
        }
        static void set_playMode_1(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).playMode = (FightLogic_Hotfix.Scripts.Data.BattlePlayMode)v;
        }
        static object get_battleId_2(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).battleId;
        }
        static void set_battleId_2(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).battleId = (System.Int64)v;
        }
        static object get_camp_3(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).camp;
        }
        static void set_camp_3(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).camp = (FightLogic_Hotfix.Scripts.Data.CampEnum)v;
        }
        static object get_battleType_4(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).battleType;
        }
        static void set_battleType_4(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).battleType = (FightLogic_Hotfix.Scripts.Data.C_BattleTypeEnum)v;
        }
        static object get_battleSubType_5(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).battleSubType;
        }
        static void set_battleSubType_5(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).battleSubType = (System.Int32)v;
        }
        static object get_ruleType_6(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).ruleType;
        }
        static void set_ruleType_6(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).ruleType = (global::BattleRuleEnum)v;
        }
        static object get_fightMakeId_7(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).fightMakeId;
        }
        static void set_fightMakeId_7(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).fightMakeId = (System.Int32)v;
        }
        static object get_fightParams_8(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).fightParams;
        }
        static void set_fightParams_8(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).fightParams = (Google.Protobuf.Collections.RepeatedField<ETModel.Proto.FightParamTypeEnum>)v;
        }
        static object get_randSeed_9(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).randSeed;
        }
        static void set_randSeed_9(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).randSeed = (System.Int64)v;
        }
        static object get_monsterDynamicLvl_10(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).monsterDynamicLvl;
        }
        static void set_monsterDynamicLvl_10(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).monsterDynamicLvl = (System.Int32)v;
        }
        static object get_playerInfoList_11(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).playerInfoList;
        }
        static void set_playerInfoList_11(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).playerInfoList = (System.Collections.Generic.List<FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo>)v;
        }
        static object get_campExtendInfo_12(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).campExtendInfo;
        }
        static void set_campExtendInfo_12(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).campExtendInfo = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.CampEnum, FightLogic_Hotfix.Scripts.Data.C_CampExtendInfo>)v;
        }
        static object get_remainMonsters_13(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).remainMonsters;
        }
        static void set_remainMonsters_13(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).remainMonsters = (System.Collections.Generic.Dictionary<System.String, FightLogic_Hotfix.Scripts.Data.C_BattleRemainPet>)v;
        }
        static object get_isClientBattle_14(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).isClientBattle;
        }
        static void set_isClientBattle_14(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).isClientBattle = (System.Boolean)v;
        }
        static object get_virtualFightId_15(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).virtualFightId;
        }
        static void set_virtualFightId_15(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.FightStartData)o).virtualFightId = (System.Int32)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new FightLogic_Hotfix.Scripts.Data.FightStartData();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
