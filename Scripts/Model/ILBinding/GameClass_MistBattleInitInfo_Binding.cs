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
    unsafe class GameClass_MistBattleInitInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.MistBattleInitInfo);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("set_VirtualServer", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_VirtualServer_0);
            args = new Type[]{};
            method = type.GetMethod("get_TilemapPrefabName", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TilemapPrefabName_1);
            args = new Type[]{};
            method = type.GetMethod("get_SafeRegion", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SafeRegion_2);
            args = new Type[]{};
            method = type.GetMethod("get_VirtualServer", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_VirtualServer_3);
            args = new Type[]{};
            method = type.GetMethod("get_BoxCountData", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BoxCountData_4);

            field = type.GetField("MistUnitList", flag);
            app.RegisterCLRFieldGetter(field, get_MistUnitList_0);
            app.RegisterCLRFieldSetter(field, set_MistUnitList_0);
            field = type.GetField("LocalPlayerId", flag);
            app.RegisterCLRFieldGetter(field, get_LocalPlayerId_1);
            app.RegisterCLRFieldSetter(field, set_LocalPlayerId_1);
            field = type.GetField("ShowBossTime", flag);
            app.RegisterCLRFieldGetter(field, get_ShowBossTime_2);
            app.RegisterCLRFieldSetter(field, set_ShowBossTime_2);
            field = type.GetField("BossKeyState", flag);
            app.RegisterCLRFieldGetter(field, get_BossKeyState_3);
            app.RegisterCLRFieldSetter(field, set_BossKeyState_3);
            field = type.GetField("BossTimePaused", flag);
            app.RegisterCLRFieldGetter(field, get_BossTimePaused_4);
            app.RegisterCLRFieldSetter(field, set_BossTimePaused_4);
            field = type.GetField("MistItemSlotInfo", flag);
            app.RegisterCLRFieldGetter(field, get_MistItemSlotInfo_5);
            app.RegisterCLRFieldSetter(field, set_MistItemSlotInfo_5);
            field = type.GetField("TeamListInfo", flag);
            app.RegisterCLRFieldGetter(field, get_TeamListInfo_6);
            app.RegisterCLRFieldSetter(field, set_TeamListInfo_6);
            field = type.GetField("MapId", flag);
            app.RegisterCLRFieldGetter(field, get_MapId_7);
            app.RegisterCLRFieldSetter(field, set_MapId_7);
            field = type.GetField("MyTeamInfo", flag);
            app.RegisterCLRFieldGetter(field, get_MyTeamInfo_8);
            app.RegisterCLRFieldSetter(field, set_MyTeamInfo_8);
            field = type.GetField("CellInfo", flag);
            app.RegisterCLRFieldGetter(field, get_CellInfo_9);
            app.RegisterCLRFieldSetter(field, set_CellInfo_9);
            field = type.GetField("MapSize", flag);
            app.RegisterCLRFieldGetter(field, get_MapSize_10);
            app.RegisterCLRFieldSetter(field, set_MapSize_10);

            args = new Type[]{typeof(ETModel.Proto.MistForestRoomInfo), typeof(System.String)};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* set_VirtualServer_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @value = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistBattleInitInfo instance_of_this_method = (GameClass.MistBattleInitInfo)typeof(GameClass.MistBattleInitInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.VirtualServer = value;

            return __ret;
        }

        static StackObject* get_TilemapPrefabName_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleInitInfo instance_of_this_method = (GameClass.MistBattleInitInfo)typeof(GameClass.MistBattleInitInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TilemapPrefabName;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_SafeRegion_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleInitInfo instance_of_this_method = (GameClass.MistBattleInitInfo)typeof(GameClass.MistBattleInitInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SafeRegion;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_VirtualServer_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleInitInfo instance_of_this_method = (GameClass.MistBattleInitInfo)typeof(GameClass.MistBattleInitInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.VirtualServer;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_BoxCountData_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistBattleInitInfo instance_of_this_method = (GameClass.MistBattleInitInfo)typeof(GameClass.MistBattleInitInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BoxCountData;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_MistUnitList_0(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).MistUnitList;
        }
        static void set_MistUnitList_0(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).MistUnitList = (System.Collections.Generic.List<ETModel.Proto.UnitMetadata>)v;
        }
        static object get_LocalPlayerId_1(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).LocalPlayerId;
        }
        static void set_LocalPlayerId_1(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).LocalPlayerId = (System.Int64)v;
        }
        static object get_ShowBossTime_2(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).ShowBossTime;
        }
        static void set_ShowBossTime_2(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).ShowBossTime = (System.Int32)v;
        }
        static object get_BossKeyState_3(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).BossKeyState;
        }
        static void set_BossKeyState_3(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).BossKeyState = (System.Int32)v;
        }
        static object get_BossTimePaused_4(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).BossTimePaused;
        }
        static void set_BossTimePaused_4(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).BossTimePaused = (System.Boolean)v;
        }
        static object get_MistItemSlotInfo_5(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).MistItemSlotInfo;
        }
        static void set_MistItemSlotInfo_5(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).MistItemSlotInfo = (System.Int32[])v;
        }
        static object get_TeamListInfo_6(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).TeamListInfo;
        }
        static void set_TeamListInfo_6(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).TeamListInfo = (System.Collections.Generic.List<ETModel.Proto.MistBriefTeamInfo>)v;
        }
        static object get_MapId_7(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).MapId;
        }
        static void set_MapId_7(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).MapId = (System.Int32)v;
        }
        static object get_MyTeamInfo_8(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).MyTeamInfo;
        }
        static void set_MyTeamInfo_8(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).MyTeamInfo = (ETModel.Proto.MistTeamInfo)v;
        }
        static object get_CellInfo_9(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).CellInfo;
        }
        static void set_CellInfo_9(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).CellInfo = (System.Collections.Generic.List<GameClass.CellObject>)v;
        }
        static object get_MapSize_10(ref object o)
        {
            return ((GameClass.MistBattleInitInfo)o).MapSize;
        }
        static void set_MapSize_10(ref object o, object v)
        {
            ((GameClass.MistBattleInitInfo)o).MapSize = (UnityEngine.Vector2Int)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);
            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @localPlayerId = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.Proto.MistForestRoomInfo @roomInfo = (ETModel.Proto.MistForestRoomInfo)typeof(ETModel.Proto.MistForestRoomInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = new GameClass.MistBattleInitInfo(@roomInfo, @localPlayerId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
