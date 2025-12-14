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
    unsafe class ETModel_Proto_MessageSendHelper_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(ETModel.Proto.MessageSendHelper);
            args = new Type[]{typeof(ETModel.Proto.CS_QueryWarPetData), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsQuerywarpetdata", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsQuerywarpetdata_0);
            args = new Type[]{typeof(ETModel.Proto.CS_OperateCollectionPos), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsOperatecollectionpos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsOperatecollectionpos_1);
            args = new Type[]{typeof(ETModel.Proto.CS_EquipOnItem), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsEquiponitem", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsEquiponitem_2);
            args = new Type[]{typeof(ETModel.Proto.CS_ApplyExchangeMistRoom), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsApplyexchangemistroom", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsApplyexchangemistroom_3);
            args = new Type[]{typeof(ETModel.IRequest), typeof(System.Int32)};
            method = type.GetMethod("Send", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Send_4);
            args = new Type[]{};
            method = type.GetMethod("ClearResend", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ClearResend_5);
            args = new Type[]{};
            method = type.GetMethod("ResendMsg", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ResendMsg_6);
            args = new Type[]{typeof(System.UInt16), typeof(System.Int32)};
            method = type.GetMethod("SendById", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SendById_7);
            args = new Type[]{typeof(ETModel.Proto.CS_BuyMistGoods), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsBuymistgoods", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsBuymistgoods_8);
            args = new Type[]{typeof(ETModel.Proto.CS_UpdateMistLootPackInfo), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsUpdatemistlootpackinfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsUpdatemistlootpackinfo_9);
            args = new Type[]{typeof(ETModel.Proto.CS_AcceptNpcTask), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsAcceptnpctask", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsAcceptnpctask_10);
            args = new Type[]{typeof(ETModel.Proto.CS_ClaimNpcTaskReward), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsClaimnpctaskreward", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsClaimnpctaskreward_11);
            args = new Type[]{typeof(ETModel.Proto.CS_StartAlchemy), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsStartalchemy", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsStartalchemy_12);
            args = new Type[]{typeof(ETModel.Proto.CS_ChooseAlchemyReward), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsChoosealchemyreward", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsChoosealchemyreward_13);
            args = new Type[]{typeof(ETModel.Proto.CS_BuyMistStamina), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsBuymiststamina", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsBuymiststamina_14);
            args = new Type[]{typeof(ETModel.Proto.CS_SweepMistReward), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsSweepmistreward", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsSweepmistreward_15);
            args = new Type[]{typeof(ETModel.Proto.CS_StopMatchGhostBuster), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsStopmatchghostbuster", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsStopmatchghostbuster_16);
            args = new Type[]{typeof(ETModel.Proto.CS_PlayerGhostBusterRecord), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsPlayerghostbusterrecord", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsPlayerghostbusterrecord_17);
            args = new Type[]{typeof(ETModel.Proto.CS_MazeNextRefreshTime), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsMazenextrefreshtime", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsMazenextrefreshtime_18);
            args = new Type[]{typeof(ETModel.Proto.CS_UpdateMistCarryInfo), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("CsUpdatemistcarryinfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CsUpdatemistcarryinfo_19);


        }


        static StackObject* CsQuerywarpetdata_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_QueryWarPetData @request = (ETModel.Proto.CS_QueryWarPetData)typeof(ETModel.Proto.CS_QueryWarPetData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsQuerywarpetdata(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsOperatecollectionpos_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_OperateCollectionPos @request = (ETModel.Proto.CS_OperateCollectionPos)typeof(ETModel.Proto.CS_OperateCollectionPos).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsOperatecollectionpos(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsEquiponitem_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_EquipOnItem @request = (ETModel.Proto.CS_EquipOnItem)typeof(ETModel.Proto.CS_EquipOnItem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsEquiponitem(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsApplyexchangemistroom_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_ApplyExchangeMistRoom @request = (ETModel.Proto.CS_ApplyExchangeMistRoom)typeof(ETModel.Proto.CS_ApplyExchangeMistRoom).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsApplyexchangemistroom(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* Send_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.IRequest @request = (ETModel.IRequest)typeof(ETModel.IRequest).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            ETModel.Proto.MessageSendHelper.Send(@request, @sessionType);

            return __ret;
        }

        static StackObject* ClearResend_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            ETModel.Proto.MessageSendHelper.ClearResend();

            return __ret;
        }

        static StackObject* ResendMsg_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            ETModel.Proto.MessageSendHelper.ResendMsg();

            return __ret;
        }

        static StackObject* SendById_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.UInt16 @messageId = (ushort)ptr_of_this_method->Value;


            ETModel.Proto.MessageSendHelper.SendById(@messageId, @sessionType);

            return __ret;
        }

        static StackObject* CsBuymistgoods_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_BuyMistGoods @request = (ETModel.Proto.CS_BuyMistGoods)typeof(ETModel.Proto.CS_BuyMistGoods).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsBuymistgoods(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsUpdatemistlootpackinfo_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_UpdateMistLootPackInfo @request = (ETModel.Proto.CS_UpdateMistLootPackInfo)typeof(ETModel.Proto.CS_UpdateMistLootPackInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsUpdatemistlootpackinfo(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsAcceptnpctask_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_AcceptNpcTask @request = (ETModel.Proto.CS_AcceptNpcTask)typeof(ETModel.Proto.CS_AcceptNpcTask).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsAcceptnpctask(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsClaimnpctaskreward_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_ClaimNpcTaskReward @request = (ETModel.Proto.CS_ClaimNpcTaskReward)typeof(ETModel.Proto.CS_ClaimNpcTaskReward).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsClaimnpctaskreward(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsStartalchemy_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_StartAlchemy @request = (ETModel.Proto.CS_StartAlchemy)typeof(ETModel.Proto.CS_StartAlchemy).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsStartalchemy(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsChoosealchemyreward_13(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_ChooseAlchemyReward @request = (ETModel.Proto.CS_ChooseAlchemyReward)typeof(ETModel.Proto.CS_ChooseAlchemyReward).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsChoosealchemyreward(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsBuymiststamina_14(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_BuyMistStamina @request = (ETModel.Proto.CS_BuyMistStamina)typeof(ETModel.Proto.CS_BuyMistStamina).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsBuymiststamina(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsSweepmistreward_15(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_SweepMistReward @request = (ETModel.Proto.CS_SweepMistReward)typeof(ETModel.Proto.CS_SweepMistReward).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsSweepmistreward(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsStopmatchghostbuster_16(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_StopMatchGhostBuster @request = (ETModel.Proto.CS_StopMatchGhostBuster)typeof(ETModel.Proto.CS_StopMatchGhostBuster).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsStopmatchghostbuster(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsPlayerghostbusterrecord_17(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_PlayerGhostBusterRecord @request = (ETModel.Proto.CS_PlayerGhostBusterRecord)typeof(ETModel.Proto.CS_PlayerGhostBusterRecord).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsPlayerghostbusterrecord(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsMazenextrefreshtime_18(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_MazeNextRefreshTime @request = (ETModel.Proto.CS_MazeNextRefreshTime)typeof(ETModel.Proto.CS_MazeNextRefreshTime).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsMazenextrefreshtime(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CsUpdatemistcarryinfo_19(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isResend = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @sessionType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.Proto.CS_UpdateMistCarryInfo @request = (ETModel.Proto.CS_UpdateMistCarryInfo)typeof(ETModel.Proto.CS_UpdateMistCarryInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.Proto.MessageSendHelper.CsUpdatemistcarryinfo(@request, @sessionType, @isResend);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }



    }
}
