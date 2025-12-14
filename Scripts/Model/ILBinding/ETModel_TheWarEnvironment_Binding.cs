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
    unsafe class ETModel_TheWarEnvironment_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarEnvironment);
            args = new Type[]{};
            method = type.GetMethod("get_TeamManager", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TeamManager_0);
            args = new Type[]{};
            method = type.GetMethod("get_SelfExtraInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfExtraInfo_1);
            args = new Type[]{};
            method = type.GetMethod("get_PlayerInfoManager", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PlayerInfoManager_2);
            args = new Type[]{};
            method = type.GetMethod("get_PlayerItemPool", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PlayerItemPool_3);
            args = new Type[]{};
            method = type.GetMethod("get_SelfInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SelfInfo_4);
            args = new Type[]{typeof(UnityEngine.Vector2Int)};
            method = type.GetMethod("GetLogicCell", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetLogicCell_5);
            args = new Type[]{typeof(System.Collections.Generic.IList<ETModel.TheWarPlayerInfo>)};
            method = type.GetMethod("UpdateNewPlayerJoin", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UpdateNewPlayerJoin_6);
            args = new Type[]{typeof(System.String), typeof(GameClass.ExcelLoader), typeof(System.Collections.Generic.Dictionary<UnityEngine.Vector2Int, System.Collections.Generic.List<ETModel.Proto.TheWarCell>>), typeof(ETModel.TheWarEnvironment.InitData), typeof(System.Int64)};
            method = type.GetMethod("Init", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Init_7);
            args = new Type[]{};
            method = type.GetMethod("Dispose", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Dispose_8);
            args = new Type[]{};
            method = type.GetMethod("get_PlayerPetPool", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PlayerPetPool_9);
            args = new Type[]{};
            method = type.GetMethod("get_PlayerJobTileManul", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PlayerJobTileManul_10);
            args = new Type[]{};
            method = type.GetMethod("get_RoomIdx", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_RoomIdx_11);
            args = new Type[]{};
            method = type.GetMethod("UpdateLogic", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UpdateLogic_12);
            args = new Type[]{};
            method = type.GetMethod("get_StationSlotMaxCount", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_StationSlotMaxCount_13);
            args = new Type[]{};
            method = type.GetMethod("get_MapConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MapConfig_14);
            args = new Type[]{};
            method = type.GetMethod("get_LastOpPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LastOpPos_15);
            args = new Type[]{};
            method = type.GetMethod("get_IsFirstEnter", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsFirstEnter_16);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32)};
            method = type.GetMethod("GetStationConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetStationConfig_17);
            args = new Type[]{};
            method = type.GetMethod("get_RegionSet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_RegionSet_18);
            args = new Type[]{typeof(UnityEngine.Vector2Int)};
            method = type.GetMethod("CheckIsSlaveCell", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CheckIsSlaveCell_19);

            field = type.GetField("EnterChatChannel", flag);
            app.RegisterCLRFieldGetter(field, get_EnterChatChannel_0);
            app.RegisterCLRFieldSetter(field, set_EnterChatChannel_0);
            field = type.GetField("ExitChatChannel", flag);
            app.RegisterCLRFieldGetter(field, get_ExitChatChannel_1);
            app.RegisterCLRFieldSetter(field, set_ExitChatChannel_1);
            field = type.GetField("GetServerTime", flag);
            app.RegisterCLRFieldGetter(field, get_GetServerTime_2);
            app.RegisterCLRFieldSetter(field, set_GetServerTime_2);
            field = type.GetField("GetJobtileMaxLevel", flag);
            app.RegisterCLRFieldGetter(field, get_GetJobtileMaxLevel_3);
            app.RegisterCLRFieldSetter(field, set_GetJobtileMaxLevel_3);
            field = type.GetField("UpdateRedNotice_Equip_CanLevelUp", flag);
            app.RegisterCLRFieldGetter(field, get_UpdateRedNotice_Equip_CanLevelUp_4);
            app.RegisterCLRFieldSetter(field, set_UpdateRedNotice_Equip_CanLevelUp_4);
            field = type.GetField("UpdateRedNotice_Equip_CanMerge", flag);
            app.RegisterCLRFieldGetter(field, get_UpdateRedNotice_Equip_CanMerge_5);
            app.RegisterCLRFieldSetter(field, set_UpdateRedNotice_Equip_CanMerge_5);
            field = type.GetField("UpdateRedNotice_PetLib_HasEmptySLot", flag);
            app.RegisterCLRFieldGetter(field, get_UpdateRedNotice_PetLib_HasEmptySLot_6);
            app.RegisterCLRFieldSetter(field, set_UpdateRedNotice_PetLib_HasEmptySLot_6);
            field = type.GetField("UpdateRedNotice_JobTile_CanUpLevel", flag);
            app.RegisterCLRFieldGetter(field, get_UpdateRedNotice_JobTile_CanUpLevel_7);
            app.RegisterCLRFieldSetter(field, set_UpdateRedNotice_JobTile_CanUpLevel_7);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* get_TeamManager_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TeamManager;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SelfExtraInfo_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfExtraInfo;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_PlayerInfoManager_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PlayerInfoManager;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_PlayerItemPool_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PlayerItemPool;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SelfInfo_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SelfInfo;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetLogicCell_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector2Int @pos = (UnityEngine.Vector2Int)typeof(UnityEngine.Vector2Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetLogicCell(@pos);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* UpdateNewPlayerJoin_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Collections.Generic.IList<ETModel.TheWarPlayerInfo> @newPlayers = (System.Collections.Generic.IList<ETModel.TheWarPlayerInfo>)typeof(System.Collections.Generic.IList<ETModel.TheWarPlayerInfo>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UpdateNewPlayerJoin(@newPlayers);

            return __ret;
        }

        static StackObject* Init_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 6);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @selfPlayerID = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarEnvironment.InitData @initData = (ETModel.TheWarEnvironment.InitData)typeof(ETModel.TheWarEnvironment.InitData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Collections.Generic.Dictionary<UnityEngine.Vector2Int, System.Collections.Generic.List<ETModel.Proto.TheWarCell>> @allCells = (System.Collections.Generic.Dictionary<UnityEngine.Vector2Int, System.Collections.Generic.List<ETModel.Proto.TheWarCell>>)typeof(System.Collections.Generic.Dictionary<UnityEngine.Vector2Int, System.Collections.Generic.List<ETModel.Proto.TheWarCell>>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            GameClass.ExcelLoader @excelLoader = (GameClass.ExcelLoader)typeof(GameClass.ExcelLoader).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 5);
            System.String @mapName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 6);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Init(@mapName, @excelLoader, @allCells, @initData, @selfPlayerID);

            return __ret;
        }

        static StackObject* Dispose_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Dispose();

            return __ret;
        }

        static StackObject* get_PlayerPetPool_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PlayerPetPool;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_PlayerJobTileManul_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PlayerJobTileManul;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_RoomIdx_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.RoomIdx;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* UpdateLogic_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UpdateLogic();

            return __ret;
        }

        static StackObject* get_StationSlotMaxCount_13(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.StationSlotMaxCount;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_MapConfig_14(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MapConfig;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_LastOpPos_15(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LastOpPos;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_IsFirstEnter_16(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsFirstEnter;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* GetStationConfig_17(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @quality = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @groupId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetStationConfig(@groupId, @quality);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_RegionSet_18(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.RegionSet;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CheckIsSlaveCell_19(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector2Int @pos = (UnityEngine.Vector2Int)typeof(UnityEngine.Vector2Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarEnvironment instance_of_this_method = (ETModel.TheWarEnvironment)typeof(ETModel.TheWarEnvironment).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CheckIsSlaveCell(@pos);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }


        static object get_EnterChatChannel_0(ref object o)
        {
            return ETModel.TheWarEnvironment.EnterChatChannel;
        }
        static void set_EnterChatChannel_0(ref object o, object v)
        {
            ETModel.TheWarEnvironment.EnterChatChannel = (System.Action<System.String>)v;
        }
        static object get_ExitChatChannel_1(ref object o)
        {
            return ETModel.TheWarEnvironment.ExitChatChannel;
        }
        static void set_ExitChatChannel_1(ref object o, object v)
        {
            ETModel.TheWarEnvironment.ExitChatChannel = (System.Action<System.String>)v;
        }
        static object get_GetServerTime_2(ref object o)
        {
            return ETModel.TheWarEnvironment.GetServerTime;
        }
        static void set_GetServerTime_2(ref object o, object v)
        {
            ETModel.TheWarEnvironment.GetServerTime = (System.Func<System.DateTime>)v;
        }
        static object get_GetJobtileMaxLevel_3(ref object o)
        {
            return ETModel.TheWarEnvironment.GetJobtileMaxLevel;
        }
        static void set_GetJobtileMaxLevel_3(ref object o, object v)
        {
            ETModel.TheWarEnvironment.GetJobtileMaxLevel = (System.Func<System.Int32>)v;
        }
        static object get_UpdateRedNotice_Equip_CanLevelUp_4(ref object o)
        {
            return ETModel.TheWarEnvironment.UpdateRedNotice_Equip_CanLevelUp;
        }
        static void set_UpdateRedNotice_Equip_CanLevelUp_4(ref object o, object v)
        {
            ETModel.TheWarEnvironment.UpdateRedNotice_Equip_CanLevelUp = (System.Action)v;
        }
        static object get_UpdateRedNotice_Equip_CanMerge_5(ref object o)
        {
            return ETModel.TheWarEnvironment.UpdateRedNotice_Equip_CanMerge;
        }
        static void set_UpdateRedNotice_Equip_CanMerge_5(ref object o, object v)
        {
            ETModel.TheWarEnvironment.UpdateRedNotice_Equip_CanMerge = (System.Action)v;
        }
        static object get_UpdateRedNotice_PetLib_HasEmptySLot_6(ref object o)
        {
            return ETModel.TheWarEnvironment.UpdateRedNotice_PetLib_HasEmptySLot;
        }
        static void set_UpdateRedNotice_PetLib_HasEmptySLot_6(ref object o, object v)
        {
            ETModel.TheWarEnvironment.UpdateRedNotice_PetLib_HasEmptySLot = (System.Action)v;
        }
        static object get_UpdateRedNotice_JobTile_CanUpLevel_7(ref object o)
        {
            return ETModel.TheWarEnvironment.UpdateRedNotice_JobTile_CanUpLevel;
        }
        static void set_UpdateRedNotice_JobTile_CanUpLevel_7(ref object o, object v)
        {
            ETModel.TheWarEnvironment.UpdateRedNotice_JobTile_CanUpLevel = (System.Action)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new ETModel.TheWarEnvironment();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
