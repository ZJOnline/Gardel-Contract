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
    unsafe class ETModel_TheWarPlayerInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarPlayerInfo);
            args = new Type[]{};
            method = type.GetMethod("get_SpawnPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SpawnPos_0);
            args = new Type[]{};
            method = type.GetMethod("get_PlayerName", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PlayerName_1);
            args = new Type[]{};
            method = type.GetMethod("get_PlayerGroupId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PlayerGroupId_2);
            args = new Type[]{};
            method = type.GetMethod("get_Avatar", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Avatar_3);
            args = new Type[]{};
            method = type.GetMethod("get_AvatarBorder", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_AvatarBorder_4);
            args = new Type[]{};
            method = type.GetMethod("get_AvatarBorderRank", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_AvatarBorderRank_5);
            args = new Type[]{};
            method = type.GetMethod("get_VIPLevel", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_VIPLevel_6);
            args = new Type[]{};
            method = type.GetMethod("get_PlayerLevel", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PlayerLevel_7);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("set_PlayerId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_PlayerId_8);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_PlayerGroupId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_PlayerGroupId_9);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_Avatar", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_Avatar_10);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_AvatarBorder", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_AvatarBorder_11);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_AvatarBorderRank", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_AvatarBorderRank_12);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_PlayerLevel", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_PlayerLevel_13);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("set_PlayerName", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_PlayerName_14);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_NewTitle", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_NewTitle_15);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_VIPLevel", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_VIPLevel_16);
            args = new Type[]{typeof(UnityEngine.Vector2Int)};
            method = type.GetMethod("set_SpawnPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_SpawnPos_17);
            args = new Type[]{};
            method = type.GetMethod("get_PlayerId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PlayerId_18);
            args = new Type[]{};
            method = type.GetMethod("get_OwnedCells", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_OwnedCells_19);
            args = new Type[]{};
            method = type.GetMethod("get_NewTitle", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_NewTitle_20);
            args = new Type[]{};
            method = type.GetMethod("get_OwnedCellCount", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_OwnedCellCount_21);

            field = type.GetField("ExtraInfo", flag);
            app.RegisterCLRFieldGetter(field, get_ExtraInfo_0);
            app.RegisterCLRFieldSetter(field, set_ExtraInfo_0);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* get_SpawnPos_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SpawnPos;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_PlayerName_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PlayerName;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_PlayerGroupId_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PlayerGroupId;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_Avatar_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.Avatar;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_AvatarBorder_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.AvatarBorder;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_AvatarBorderRank_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.AvatarBorderRank;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_VIPLevel_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.VIPLevel;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_PlayerLevel_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PlayerLevel;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* set_PlayerId_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @value = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.PlayerId = value;

            return __ret;
        }

        static StackObject* set_PlayerGroupId_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.PlayerGroupId = value;

            return __ret;
        }

        static StackObject* set_Avatar_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Avatar = value;

            return __ret;
        }

        static StackObject* set_AvatarBorder_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.AvatarBorder = value;

            return __ret;
        }

        static StackObject* set_AvatarBorderRank_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.AvatarBorderRank = value;

            return __ret;
        }

        static StackObject* set_PlayerLevel_13(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.PlayerLevel = value;

            return __ret;
        }

        static StackObject* set_PlayerName_14(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @value = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.PlayerName = value;

            return __ret;
        }

        static StackObject* set_NewTitle_15(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.NewTitle = value;

            return __ret;
        }

        static StackObject* set_VIPLevel_16(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.VIPLevel = value;

            return __ret;
        }

        static StackObject* set_SpawnPos_17(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector2Int @value = (UnityEngine.Vector2Int)typeof(UnityEngine.Vector2Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SpawnPos = value;

            return __ret;
        }

        static StackObject* get_PlayerId_18(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PlayerId;

            __ret->ObjectType = ObjectTypes.Long;
            *(long*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_OwnedCells_19(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.OwnedCells;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_NewTitle_20(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.NewTitle;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_OwnedCellCount_21(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo instance_of_this_method = (ETModel.TheWarPlayerInfo)typeof(ETModel.TheWarPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.OwnedCellCount;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }


        static object get_ExtraInfo_0(ref object o)
        {
            return ((ETModel.TheWarPlayerInfo)o).ExtraInfo;
        }
        static void set_ExtraInfo_0(ref object o, object v)
        {
            ((ETModel.TheWarPlayerInfo)o).ExtraInfo = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new ETModel.TheWarPlayerInfo();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
