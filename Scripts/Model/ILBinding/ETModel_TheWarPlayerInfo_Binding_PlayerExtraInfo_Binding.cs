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
    unsafe class ETModel_TheWarPlayerInfo_Binding_PlayerExtraInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo);
            args = new Type[]{};
            method = type.GetMethod("get_LastClaimAFKRewardTime", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LastClaimAFKRewardTime_0);
            args = new Type[]{};
            method = type.GetMethod("get_BuyBackTimes", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BuyBackTimes_1);
            args = new Type[]{};
            method = type.GetMethod("get_BuyStamiaTimes", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BuyStamiaTimes_2);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_BuyBackTimes", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_BuyBackTimes_3);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_BuyStamiaTimes", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_BuyStamiaTimes_4);
            args = new Type[]{};
            method = type.GetMethod("UpdateIncoming", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UpdateIncoming_5);
            args = new Type[]{};
            method = type.GetMethod("get_ItemPool", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_ItemPool_6);
            args = new Type[]{typeof(System.DateTime)};
            method = type.GetMethod("set_LastClaimAFKRewardTime", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_LastClaimAFKRewardTime_7);
            args = new Type[]{};
            method = type.GetMethod("get_MarkedCellPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MarkedCellPos_8);
            args = new Type[]{typeof(UnityEngine.Vector2Int)};
            method = type.GetMethod("IsDefaultMarkPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, IsDefaultMarkPos_9);
            args = new Type[]{};
            method = type.GetMethod("get_StaminValue", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_StaminValue_10);
            args = new Type[]{};
            method = type.GetMethod("get_BuyStamiaMaxTimes", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BuyStamiaMaxTimes_11);
            args = new Type[]{};
            method = type.GetMethod("get_Stamia", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Stamia_12);
            args = new Type[]{};
            method = type.GetMethod("get_DefaultMarkPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_DefaultMarkPos_13);
            args = new Type[]{};
            method = type.GetMethod("get_JobTileManul", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_JobTileManul_14);
            args = new Type[]{typeof(ETModel.SupportIncomingTypeEnum)};
            method = type.GetMethod("GetIncommingPerhour", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetIncommingPerhour_15);
            args = new Type[]{typeof(ETModel.SupportIncomingTypeEnum)};
            method = type.GetMethod("GetBossEfficacyPlusFactor", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetBossEfficacyPlusFactor_16);

            field = type.GetField("m_env", flag);
            app.RegisterCLRFieldGetter(field, get_m_env_0);
            app.RegisterCLRFieldSetter(field, set_m_env_0);


        }


        static StackObject* get_LastClaimAFKRewardTime_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LastClaimAFKRewardTime;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BuyBackTimes_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BuyBackTimes;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_BuyStamiaTimes_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BuyStamiaTimes;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* set_BuyBackTimes_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.BuyBackTimes = value;

            return __ret;
        }

        static StackObject* set_BuyStamiaTimes_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.BuyStamiaTimes = value;

            return __ret;
        }

        static StackObject* UpdateIncoming_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UpdateIncoming();

            return __ret;
        }

        static StackObject* get_ItemPool_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.ItemPool;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* set_LastClaimAFKRewardTime_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.DateTime @value = (System.DateTime)typeof(System.DateTime).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.LastClaimAFKRewardTime = value;

            return __ret;
        }

        static StackObject* get_MarkedCellPos_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MarkedCellPos;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* IsDefaultMarkPos_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector2Int @pos = (UnityEngine.Vector2Int)typeof(UnityEngine.Vector2Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsDefaultMarkPos(@pos);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_StaminValue_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.StaminValue;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_BuyStamiaMaxTimes_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BuyStamiaMaxTimes;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_Stamia_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.Stamia;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_DefaultMarkPos_13(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.DefaultMarkPos;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_JobTileManul_14(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.JobTileManul;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetIncommingPerhour_15(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.SupportIncomingTypeEnum @type = (ETModel.SupportIncomingTypeEnum)typeof(ETModel.SupportIncomingTypeEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetIncommingPerhour(@type);

            __ret->ObjectType = ObjectTypes.Long;
            *(long*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* GetBossEfficacyPlusFactor_16(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.SupportIncomingTypeEnum @type = (ETModel.SupportIncomingTypeEnum)typeof(ETModel.SupportIncomingTypeEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPlayerInfo.PlayerExtraInfo instance_of_this_method = (ETModel.TheWarPlayerInfo.PlayerExtraInfo)typeof(ETModel.TheWarPlayerInfo.PlayerExtraInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetBossEfficacyPlusFactor(@type);

            __ret->ObjectType = ObjectTypes.Long;
            *(long*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }


        static object get_m_env_0(ref object o)
        {
            return ((ETModel.TheWarPlayerInfo.PlayerExtraInfo)o).m_env;
        }
        static void set_m_env_0(ref object o, object v)
        {
            ((ETModel.TheWarPlayerInfo.PlayerExtraInfo)o).m_env = (ETModel.TheWarEnvironment)v;
        }


    }
}
