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
    unsafe class GameClass_EventInvoker_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(GameClass.EventInvoker);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("ClearOpeningAreaBoxId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ClearOpeningAreaBoxId_0);
            args = new Type[]{typeof(System.Int64), typeof(System.Collections.Generic.List<System.Int32>)};
            method = type.GetMethod("ChooseAreaRewardIndex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ChooseAreaRewardIndex_1);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("StartBusinessManGame", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, StartBusinessManGame_2);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("ClaimBusinessManReward", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ClaimBusinessManReward_3);
            args = new Type[]{};
            method = type.GetMethod("SummonHiddenEvil", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SummonHiddenEvil_4);
            args = new Type[]{};
            method = type.GetMethod("EnterHiddenEvilBattle", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, EnterHiddenEvilBattle_5);
            args = new Type[]{typeof(System.Int64), typeof(System.Int32)};
            method = type.GetMethod("ChooseBusinessManResult", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ChooseBusinessManResult_6);
            args = new Type[]{typeof(GameClass.PlayerUnit)};
            method = type.GetMethod("RequestBackToSafeRegion", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RequestBackToSafeRegion_7);
            args = new Type[]{typeof(System.Int64), typeof(System.Int32)};
            method = type.GetMethod("SubmitJewellery", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SubmitJewellery_8);
            args = new Type[]{typeof(GameClass.PlayerUnit), typeof(ETModel.Proto.MistAttackModeEnum), typeof(System.Boolean)};
            method = type.GetMethod("RequestChangeAttackState", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RequestChangeAttackState_9);
            args = new Type[]{typeof(System.Int64), typeof(System.Boolean)};
            method = type.GetMethod("SendCallingResponse", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SendCallingResponse_10);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("ClickOasis", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ClickOasis_11);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("OpenFateDoor", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, OpenFateDoor_12);
            args = new Type[]{typeof(System.Int64), typeof(System.Int64)};
            method = type.GetMethod("SendTouchTarget", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SendTouchTarget_13);
            args = new Type[]{typeof(System.Int64), typeof(System.Int32)};
            method = type.GetMethod("OpenMazeDoor", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, OpenMazeDoor_14);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("RequestToClosedArea", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RequestToClosedArea_15);


        }


        static StackObject* ClearOpeningAreaBoxId_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @areaBoxUnitId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ClearOpeningAreaBoxId(@areaBoxUnitId);

            return __ret;
        }

        static StackObject* ChooseAreaRewardIndex_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Collections.Generic.List<System.Int32> @chooseIndex = (System.Collections.Generic.List<System.Int32>)typeof(System.Collections.Generic.List<System.Int32>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int64 @areaBoxUnitId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ChooseAreaRewardIndex(@areaBoxUnitId, @chooseIndex);

            return __ret;
        }

        static StackObject* StartBusinessManGame_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @targetId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.StartBusinessManGame(@targetId);

            return __ret;
        }

        static StackObject* ClaimBusinessManReward_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @targetId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ClaimBusinessManReward(@targetId);

            return __ret;
        }

        static StackObject* SummonHiddenEvil_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SummonHiddenEvil();

            return __ret;
        }

        static StackObject* EnterHiddenEvilBattle_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.EnterHiddenEvilBattle();

            return __ret;
        }

        static StackObject* ChooseBusinessManResult_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @result = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int64 @targetId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ChooseBusinessManResult(@targetId, @result);

            return __ret;
        }

        static StackObject* RequestBackToSafeRegion_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.PlayerUnit @playerUnit = (GameClass.PlayerUnit)typeof(GameClass.PlayerUnit).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RequestBackToSafeRegion(@playerUnit);

            return __ret;
        }

        static StackObject* SubmitJewellery_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @jewelleryRewardId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int64 @targetId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SubmitJewellery(@targetId, @jewelleryRewardId);

            return __ret;
        }

        static StackObject* RequestChangeAttackState_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 4);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @forceChange = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.Proto.MistAttackModeEnum @mode = (ETModel.Proto.MistAttackModeEnum)typeof(ETModel.Proto.MistAttackModeEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            GameClass.PlayerUnit @playerUnit = (GameClass.PlayerUnit)typeof(GameClass.PlayerUnit).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RequestChangeAttackState(@playerUnit, @mode, @forceChange);

            return __ret;
        }

        static StackObject* SendCallingResponse_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isAccept = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int64 @callingId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SendCallingResponse(@callingId, @isAccept);

            return __ret;
        }

        static StackObject* ClickOasis_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @targetId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ClickOasis(@targetId);

            return __ret;
        }

        static StackObject* OpenFateDoor_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @targetId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.OpenFateDoor(@targetId);

            return __ret;
        }

        static StackObject* SendTouchTarget_13(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @targetId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int64 @toucherId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SendTouchTarget(@toucherId, @targetId);

            return __ret;
        }

        static StackObject* OpenMazeDoor_14(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @needRewardId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int64 @targetId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.OpenMazeDoor(@targetId, @needRewardId);

            return __ret;
        }

        static StackObject* RequestToClosedArea_15(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @targetId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.EventInvoker instance_of_this_method = (GameClass.EventInvoker)typeof(GameClass.EventInvoker).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RequestToClosedArea(@targetId);

            return __ret;
        }



    }
}
