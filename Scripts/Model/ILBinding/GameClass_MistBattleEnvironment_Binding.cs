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
    unsafe class GameClass_MistBattleEnvironment_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.MistBattleEnvironment);
            args = new Type[]{};
            method = type.GetMethod("get_LocalPlayer", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LocalPlayer_0);
            args = new Type[]{};
            method = type.GetMethod("get_Instance", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Instance_1);
            args = new Type[]{};
            method = type.GetMethod("get_CurWolfWarnEffectState", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_CurWolfWarnEffectState_2);
            args = new Type[]{};
            method = type.GetMethod("get_UnitSystem", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_UnitSystem_3);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("GetUnitById", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetUnitById_4);
            args = new Type[]{};
            method = type.GetMethod("get_EventInvoker", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_EventInvoker_5);
            args = new Type[]{};
            method = type.GetMethod("get_ConnectVirtualServer", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ConnectVirtualServer_6);
            args = new Type[]{};
            method = type.GetMethod("get_LogicUpdateRemain", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LogicUpdateRemain_7);
            args = new Type[]{};
            method = type.GetMethod("get_MoveControlType", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MoveControlType_8);
            args = new Type[]{};
            method = type.GetMethod("get_IsInTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsInTeam_9);
            args = new Type[]{};
            method = type.GetMethod("get_TeamId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TeamId_10);
            args = new Type[]{};
            method = type.GetMethod("get_MapId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MapId_11);
            args = new Type[]{};
            method = type.GetMethod("get_TeamMember", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TeamMember_12);
            args = new Type[]{};
            method = type.GetMethod("get_SafeRegion", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SafeRegion_13);
            args = new Type[]{};
            method = type.GetMethod("get_MapSize", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MapSize_14);
            args = new Type[]{typeof(GameClass.MistMoveControlEnum)};
            method = type.GetMethod("set_MoveControlType", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_MoveControlType_15);
            args = new Type[]{};
            method = type.GetMethod("get_IsSelfLeader", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsSelfLeader_16);
            args = new Type[]{};
            method = type.GetMethod("get_TeamSystem", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TeamSystem_17);
            args = new Type[]{};
            method = type.GetMethod("get_EliteMonsterUnit", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_EliteMonsterUnit_18);
            args = new Type[]{};
            method = type.GetMethod("get_ActivityBossUnit", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ActivityBossUnit_19);
            args = new Type[]{typeof(ETModel.Proto.MistUnitTypeEnum), typeof(System.Int32)};
            method = type.GetMethod("GetUnitImageConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetUnitImageConfig_20);
            args = new Type[]{};
            method = type.GetMethod("get_BossKeyState", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BossKeyState_21);
            args = new Type[]{};
            method = type.GetMethod("get_BossKeyReleativeTime", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BossKeyReleativeTime_22);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetBoxNumberById", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetBoxNumberById_23);
            args = new Type[]{typeof(ETModel.Proto.MistUnitTypeEnum), typeof(System.Int32)};
            method = type.GetMethod("GetUnitName", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetUnitName_24);
            args = new Type[]{};
            method = type.GetMethod("get_DynamicBtnSystem", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_DynamicBtnSystem_25);
            args = new Type[]{};
            method = type.GetMethod("get_ReceivedJoinTeamRequest", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ReceivedJoinTeamRequest_26);
            args = new Type[]{};
            method = type.GetMethod("get_ReceivedJoinTeamInvition", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ReceivedJoinTeamInvition_27);
            args = new Type[]{};
            method = type.GetMethod("get_TeamListInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TeamListInfo_28);
            args = new Type[]{};
            method = type.GetMethod("get_MapLevel", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MapLevel_29);
            args = new Type[]{typeof(GameClass.MistUnit)};
            method = type.GetMethod("GetViewerByUnit", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetViewerByUnit_30);
            args = new Type[]{typeof(System.Action<UnityEngine.SpriteRenderer, System.String>)};
            method = type.GetMethod("set_SetSpriteRender", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_SetSpriteRender_31);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_LocalPlayerStamina", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_LocalPlayerStamina_32);
            args = new Type[]{typeof(System.Int64), typeof(System.Collections.Generic.List<ETModel.Proto.UnitMetadata>), typeof(System.Int32), typeof(System.Int32), typeof(System.Boolean), typeof(System.Int32[]), typeof(System.Collections.Generic.List<ETModel.Proto.MistBriefTeamInfo>), typeof(System.Int32), typeof(ETModel.Proto.MistTeamInfo), typeof(System.Collections.Generic.List<GameClass.CellObject>), typeof(UnityEngine.Vector2Int), typeof(System.String), typeof(System.Collections.Generic.List<UnityEngine.Vector2Int>), typeof(System.Boolean), typeof(System.Collections.Generic.Dictionary<System.Int32, System.Int32>)};
            method = type.GetMethod("SetInitData", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetInitData_33);
            args = new Type[]{};
            method = type.GetMethod("Dispse", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Dispse_34);
            args = new Type[]{};
            method = type.GetMethod("get_LocalPlayerId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LocalPlayerId_35);
            args = new Type[]{};
            method = type.GetMethod("UpdateLogic", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UpdateLogic_36);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("set_PauseUpdate", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_PauseUpdate_37);
            args = new Type[]{};
            method = type.GetMethod("get_TilemapPrefab", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TilemapPrefab_38);
            args = new Type[]{};
            method = type.GetMethod("GetAllCells", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetAllCells_39);

            field = type.GetField("UICamera", flag);
            app.RegisterCLRFieldGetter(field, get_UICamera_0);
            app.RegisterCLRFieldSetter(field, set_UICamera_0);
            field = type.GetField("GetLevelString", flag);
            app.RegisterCLRFieldGetter(field, get_GetLevelString_1);
            app.RegisterCLRFieldSetter(field, set_GetLevelString_1);
            field = type.GetField("GetQualityColor", flag);
            app.RegisterCLRFieldGetter(field, get_GetQualityColor_2);
            app.RegisterCLRFieldSetter(field, set_GetQualityColor_2);
            field = type.GetField("GetQualityColorStr", flag);
            app.RegisterCLRFieldGetter(field, get_GetQualityColorStr_3);
            app.RegisterCLRFieldSetter(field, set_GetQualityColorStr_3);
            field = type.GetField("LocalStringGetter", flag);
            app.RegisterCLRFieldGetter(field, get_LocalStringGetter_4);
            app.RegisterCLRFieldSetter(field, set_LocalStringGetter_4);
            field = type.GetField("MistCamera", flag);
            app.RegisterCLRFieldGetter(field, get_MistCamera_5);
            app.RegisterCLRFieldSetter(field, set_MistCamera_5);
            field = type.GetField("SetSprite", flag);
            app.RegisterCLRFieldGetter(field, get_SetSprite_6);
            app.RegisterCLRFieldSetter(field, set_SetSprite_6);
            field = type.GetField("LocalPlayerViewer", flag);
            app.RegisterCLRFieldGetter(field, get_LocalPlayerViewer_7);
            app.RegisterCLRFieldSetter(field, set_LocalPlayerViewer_7);
            field = type.GetField("ExcelGetter", flag);
            app.RegisterCLRFieldGetter(field, get_ExcelGetter_8);
            app.RegisterCLRFieldSetter(field, set_ExcelGetter_8);
            field = type.GetField("BuffEffectGetter", flag);
            app.RegisterCLRFieldGetter(field, get_BuffEffectGetter_9);
            app.RegisterCLRFieldSetter(field, set_BuffEffectGetter_9);
            field = type.GetField("BuffShowEffectGetter", flag);
            app.RegisterCLRFieldGetter(field, get_BuffShowEffectGetter_10);
            app.RegisterCLRFieldSetter(field, set_BuffShowEffectGetter_10);
            field = type.GetField("MistEffectGetter", flag);
            app.RegisterCLRFieldGetter(field, get_MistEffectGetter_11);
            app.RegisterCLRFieldSetter(field, set_MistEffectGetter_11);
            field = type.GetField("EffectReleaser", flag);
            app.RegisterCLRFieldGetter(field, get_EffectReleaser_12);
            app.RegisterCLRFieldSetter(field, set_EffectReleaser_12);
            field = type.GetField("MistLightRange", flag);
            app.RegisterCLRFieldGetter(field, get_MistLightRange_13);
            app.RegisterCLRFieldSetter(field, set_MistLightRange_13);
            field = type.GetField("PlayerInfoGetter", flag);
            app.RegisterCLRFieldGetter(field, get_PlayerInfoGetter_14);
            app.RegisterCLRFieldSetter(field, set_PlayerInfoGetter_14);
            field = type.GetField("ServerTimeGetter", flag);
            app.RegisterCLRFieldGetter(field, get_ServerTimeGetter_15);
            app.RegisterCLRFieldSetter(field, set_ServerTimeGetter_15);
            field = type.GetField("MistSpineGetter", flag);
            app.RegisterCLRFieldGetter(field, get_MistSpineGetter_16);
            app.RegisterCLRFieldSetter(field, set_MistSpineGetter_16);
            field = type.GetField("MistSpineReleaser", flag);
            app.RegisterCLRFieldGetter(field, get_MistSpineReleaser_17);
            app.RegisterCLRFieldSetter(field, set_MistSpineReleaser_17);
            field = type.GetField("UIEffectGetter", flag);
            app.RegisterCLRFieldGetter(field, get_UIEffectGetter_18);
            app.RegisterCLRFieldSetter(field, set_UIEffectGetter_18);
            field = type.GetField("UIEffectReleaser", flag);
            app.RegisterCLRFieldGetter(field, get_UIEffectReleaser_19);
            app.RegisterCLRFieldSetter(field, set_UIEffectReleaser_19);
            field = type.GetField("CheckItemLimited", flag);
            app.RegisterCLRFieldGetter(field, get_CheckItemLimited_20);
            app.RegisterCLRFieldSetter(field, set_CheckItemLimited_20);
            field = type.GetField("GetPlayerName", flag);
            app.RegisterCLRFieldGetter(field, get_GetPlayerName_21);
            app.RegisterCLRFieldSetter(field, set_GetPlayerName_21);
            field = type.GetField("ShowDisplayRewardUI", flag);
            app.RegisterCLRFieldGetter(field, get_ShowDisplayRewardUI_22);
            app.RegisterCLRFieldSetter(field, set_ShowDisplayRewardUI_22);
            field = type.GetField("CmdExecuter", flag);
            app.RegisterCLRFieldGetter(field, get_CmdExecuter_23);
            field = type.GetField("CanShowNbNpcDynamicBtn", flag);
            app.RegisterCLRFieldGetter(field, get_CanShowNbNpcDynamicBtn_24);
            app.RegisterCLRFieldSetter(field, set_CanShowNbNpcDynamicBtn_24);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* get_LocalPlayer_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LocalPlayer;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_Instance_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = GameClass.MistBattleEnvironment.Instance;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_CurWolfWarnEffectState_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CurWolfWarnEffectState;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_UnitSystem_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.UnitSystem;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetUnitById_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @unitId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetUnitById(@unitId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_EventInvoker_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.EventInvoker;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_ConnectVirtualServer_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ConnectVirtualServer;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_LogicUpdateRemain_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LogicUpdateRemain;

            __ret->ObjectType = ObjectTypes.Float;
            *(float*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_MoveControlType_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = GameClass.MistBattleEnvironment.MoveControlType;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_IsInTeam_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsInTeam;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_TeamId_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TeamId;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_MapId_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MapId;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_TeamMember_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TeamMember;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SafeRegion_13(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SafeRegion;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_MapSize_14(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MapSize;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* set_MoveControlType_15(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistMoveControlEnum @value = (GameClass.MistMoveControlEnum)typeof(GameClass.MistMoveControlEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            GameClass.MistBattleEnvironment.MoveControlType = value;

            return __ret;
        }

        static StackObject* get_IsSelfLeader_16(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsSelfLeader;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_TeamSystem_17(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TeamSystem;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_EliteMonsterUnit_18(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.EliteMonsterUnit;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_ActivityBossUnit_19(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ActivityBossUnit;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetUnitImageConfig_20(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @imageCfgId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.Proto.MistUnitTypeEnum @unitType = (ETModel.Proto.MistUnitTypeEnum)typeof(ETModel.Proto.MistUnitTypeEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = GameClass.MistBattleEnvironment.GetUnitImageConfig(@unitType, @imageCfgId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BossKeyState_21(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BossKeyState;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_BossKeyReleativeTime_22(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BossKeyReleativeTime;

            __ret->ObjectType = ObjectTypes.Float;
            *(float*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* GetBoxNumberById_23(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @boxId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetBoxNumberById(@boxId);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* GetUnitName_24(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @imageCfgId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.Proto.MistUnitTypeEnum @unitType = (ETModel.Proto.MistUnitTypeEnum)typeof(ETModel.Proto.MistUnitTypeEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = GameClass.MistBattleEnvironment.GetUnitName(@unitType, @imageCfgId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_DynamicBtnSystem_25(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.DynamicBtnSystem;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_ReceivedJoinTeamRequest_26(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ReceivedJoinTeamRequest;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_ReceivedJoinTeamInvition_27(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ReceivedJoinTeamInvition;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_TeamListInfo_28(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TeamListInfo;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_MapLevel_29(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MapLevel;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* GetViewerByUnit_30(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistUnit @unit = (GameClass.MistUnit)typeof(GameClass.MistUnit).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetViewerByUnit(@unit);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* set_SetSpriteRender_31(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<UnityEngine.SpriteRenderer, System.String> @value = (System.Action<UnityEngine.SpriteRenderer, System.String>)typeof(System.Action<UnityEngine.SpriteRenderer, System.String>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            GameClass.MistBattleEnvironment.SetSpriteRender = value;

            return __ret;
        }

        static StackObject* set_LocalPlayerStamina_32(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.LocalPlayerStamina = value;

            return __ret;
        }

        static StackObject* SetInitData_33(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 16);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Collections.Generic.Dictionary<System.Int32, System.Int32> @boxCountData = (System.Collections.Generic.Dictionary<System.Int32, System.Int32>)typeof(System.Collections.Generic.Dictionary<System.Int32, System.Int32>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Boolean @connectVirtualServer = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Collections.Generic.List<UnityEngine.Vector2Int> @safeRegion = (System.Collections.Generic.List<UnityEngine.Vector2Int>)typeof(System.Collections.Generic.List<UnityEngine.Vector2Int>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            System.String @tileMapPrefabName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 5);
            UnityEngine.Vector2Int @mapSize = (UnityEngine.Vector2Int)typeof(UnityEngine.Vector2Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 6);
            System.Collections.Generic.List<GameClass.CellObject> @cells = (System.Collections.Generic.List<GameClass.CellObject>)typeof(System.Collections.Generic.List<GameClass.CellObject>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 7);
            ETModel.Proto.MistTeamInfo @myTeamInfo = (ETModel.Proto.MistTeamInfo)typeof(ETModel.Proto.MistTeamInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 8);
            System.Int32 @mapId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 9);
            System.Collections.Generic.List<ETModel.Proto.MistBriefTeamInfo> @teamListInfo = (System.Collections.Generic.List<ETModel.Proto.MistBriefTeamInfo>)typeof(System.Collections.Generic.List<ETModel.Proto.MistBriefTeamInfo>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 10);
            System.Int32[] @mistItemSlotInfo = (System.Int32[])typeof(System.Int32[]).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 11);
            System.Boolean @bossTimePaused = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 12);
            System.Int32 @bossKeyState = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 13);
            System.Int32 @showBossTime = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 14);
            System.Collections.Generic.List<ETModel.Proto.UnitMetadata> @unitList = (System.Collections.Generic.List<ETModel.Proto.UnitMetadata>)typeof(System.Collections.Generic.List<ETModel.Proto.UnitMetadata>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 15);
            System.Int64 @localPlayerId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 16);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetInitData(@localPlayerId, @unitList, @showBossTime, @bossKeyState, @bossTimePaused, @mistItemSlotInfo, @teamListInfo, @mapId, @myTeamInfo, @cells, @mapSize, @tileMapPrefabName, @safeRegion, @connectVirtualServer, @boxCountData);

            return __ret;
        }

        static StackObject* Dispse_34(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Dispse();

            return __ret;
        }

        static StackObject* get_LocalPlayerId_35(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LocalPlayerId;

            __ret->ObjectType = ObjectTypes.Long;
            *(long*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* UpdateLogic_36(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UpdateLogic();

            return __ret;
        }

        static StackObject* set_PauseUpdate_37(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @value = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.PauseUpdate = value;

            return __ret;
        }

        static StackObject* get_TilemapPrefab_38(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TilemapPrefab;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetAllCells_39(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleEnvironment instance_of_this_method = (GameClass.MistBattleEnvironment)typeof(GameClass.MistBattleEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetAllCells();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_UICamera_0(ref object o)
        {
            return GameClass.MistBattleEnvironment.UICamera;
        }
        static void set_UICamera_0(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.UICamera = (UnityEngine.Camera)v;
        }
        static object get_GetLevelString_1(ref object o)
        {
            return GameClass.MistBattleEnvironment.GetLevelString;
        }
        static void set_GetLevelString_1(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.GetLevelString = (System.Func<System.Object, System.String>)v;
        }
        static object get_GetQualityColor_2(ref object o)
        {
            return GameClass.MistBattleEnvironment.GetQualityColor;
        }
        static void set_GetQualityColor_2(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.GetQualityColor = (System.Func<System.Int32, UnityEngine.Color>)v;
        }
        static object get_GetQualityColorStr_3(ref object o)
        {
            return GameClass.MistBattleEnvironment.GetQualityColorStr;
        }
        static void set_GetQualityColorStr_3(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.GetQualityColorStr = (System.Func<System.Int32, System.String>)v;
        }
        static object get_LocalStringGetter_4(ref object o)
        {
            return GameClass.MistBattleEnvironment.LocalStringGetter;
        }
        static void set_LocalStringGetter_4(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.LocalStringGetter = (System.Func<System.Int32, System.String>)v;
        }
        static object get_MistCamera_5(ref object o)
        {
            return GameClass.MistBattleEnvironment.MistCamera;
        }
        static void set_MistCamera_5(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.MistCamera = (UnityEngine.Camera)v;
        }
        static object get_SetSprite_6(ref object o)
        {
            return GameClass.MistBattleEnvironment.SetSprite;
        }
        static void set_SetSprite_6(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.SetSprite = (System.Action<UnityEngine.UI.Image, System.String, System.Boolean>)v;
        }
        static object get_LocalPlayerViewer_7(ref object o)
        {
            return ((GameClass.MistBattleEnvironment)o).LocalPlayerViewer;
        }
        static void set_LocalPlayerViewer_7(ref object o, object v)
        {
            ((GameClass.MistBattleEnvironment)o).LocalPlayerViewer = (GameClass.PlayerViewer)v;
        }
        static object get_ExcelGetter_8(ref object o)
        {
            return GameClass.MistBattleEnvironment.ExcelGetter;
        }
        static void set_ExcelGetter_8(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.ExcelGetter = (GameClass.ExcelLoader)v;
        }
        static object get_BuffEffectGetter_9(ref object o)
        {
            return GameClass.MistBattleEnvironment.BuffEffectGetter;
        }
        static void set_BuffEffectGetter_9(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.BuffEffectGetter = (System.Func<System.Int32, UnityEngine.GameObject>)v;
        }
        static object get_BuffShowEffectGetter_10(ref object o)
        {
            return GameClass.MistBattleEnvironment.BuffShowEffectGetter;
        }
        static void set_BuffShowEffectGetter_10(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.BuffShowEffectGetter = (System.Func<System.Int32, UnityEngine.GameObject>)v;
        }
        static object get_MistEffectGetter_11(ref object o)
        {
            return GameClass.MistBattleEnvironment.MistEffectGetter;
        }
        static void set_MistEffectGetter_11(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.MistEffectGetter = (System.Func<System.String, UnityEngine.GameObject>)v;
        }
        static object get_EffectReleaser_12(ref object o)
        {
            return GameClass.MistBattleEnvironment.EffectReleaser;
        }
        static void set_EffectReleaser_12(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.EffectReleaser = (System.Action<UnityEngine.GameObject>)v;
        }
        static object get_MistLightRange_13(ref object o)
        {
            return GameClass.MistBattleEnvironment.MistLightRange;
        }
        static void set_MistLightRange_13(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.MistLightRange = (System.Single)v;
        }
        static object get_PlayerInfoGetter_14(ref object o)
        {
            return GameClass.MistBattleEnvironment.PlayerInfoGetter;
        }
        static void set_PlayerInfoGetter_14(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.PlayerInfoGetter = (System.Func<System.Int64, GameClass.BattlePlayerInfo>)v;
        }
        static object get_ServerTimeGetter_15(ref object o)
        {
            return GameClass.MistBattleEnvironment.ServerTimeGetter;
        }
        static void set_ServerTimeGetter_15(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.ServerTimeGetter = (System.Func<System.DateTime>)v;
        }
        static object get_MistSpineGetter_16(ref object o)
        {
            return GameClass.MistBattleEnvironment.MistSpineGetter;
        }
        static void set_MistSpineGetter_16(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.MistSpineGetter = (System.Func<System.String, UnityEngine.GameObject>)v;
        }
        static object get_MistSpineReleaser_17(ref object o)
        {
            return GameClass.MistBattleEnvironment.MistSpineReleaser;
        }
        static void set_MistSpineReleaser_17(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.MistSpineReleaser = (System.Action<UnityEngine.GameObject>)v;
        }
        static object get_UIEffectGetter_18(ref object o)
        {
            return GameClass.MistBattleEnvironment.UIEffectGetter;
        }
        static void set_UIEffectGetter_18(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.UIEffectGetter = (System.Func<System.String, UnityEngine.Transform, UnityEngine.GameObject>)v;
        }
        static object get_UIEffectReleaser_19(ref object o)
        {
            return GameClass.MistBattleEnvironment.UIEffectReleaser;
        }
        static void set_UIEffectReleaser_19(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.UIEffectReleaser = (System.Action<UnityEngine.GameObject>)v;
        }
        static object get_CheckItemLimited_20(ref object o)
        {
            return GameClass.MistBattleEnvironment.CheckItemLimited;
        }
        static void set_CheckItemLimited_20(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.CheckItemLimited = (System.Func<System.Int32, System.Boolean>)v;
        }
        static object get_GetPlayerName_21(ref object o)
        {
            return GameClass.MistBattleEnvironment.GetPlayerName;
        }
        static void set_GetPlayerName_21(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.GetPlayerName = (System.Func<System.Int64, System.String>)v;
        }
        static object get_ShowDisplayRewardUI_22(ref object o)
        {
            return GameClass.MistBattleEnvironment.ShowDisplayRewardUI;
        }
        static void set_ShowDisplayRewardUI_22(ref object o, object v)
        {
            GameClass.MistBattleEnvironment.ShowDisplayRewardUI = (System.Action<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_CmdExecuter_23(ref object o)
        {
            return ((GameClass.MistBattleEnvironment)o).CmdExecuter;
        }
        static object get_CanShowNbNpcDynamicBtn_24(ref object o)
        {
            return ((GameClass.MistBattleEnvironment)o).CanShowNbNpcDynamicBtn;
        }
        static void set_CanShowNbNpcDynamicBtn_24(ref object o, object v)
        {
            ((GameClass.MistBattleEnvironment)o).CanShowNbNpcDynamicBtn = (System.Func<System.Boolean>)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new GameClass.MistBattleEnvironment();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
