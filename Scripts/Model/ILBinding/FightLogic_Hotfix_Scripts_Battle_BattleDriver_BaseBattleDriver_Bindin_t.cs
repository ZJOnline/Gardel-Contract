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
    unsafe class FightLogic_Hotfix_Scripts_Battle_BattleDriver_BaseBattleDriver_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic)};
            method = type.GetMethod("Init", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Init_0);
            args = new Type[]{typeof(System.Int32), typeof(Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData>)};
            method = type.GetMethod("RevertCMD", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RevertCMD_1);
            args = new Type[]{};
            method = type.GetMethod("Stop", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Stop_2);
            args = new Type[]{};
            method = type.GetMethod("Start", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Start_3);
            args = new Type[]{};
            method = type.GetMethod("Dispose", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Dispose_4);
            args = new Type[]{};
            method = type.GetMethod("get_IsRunning", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsRunning_5);
            args = new Type[]{typeof(System.Int32), typeof(Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData>)};
            method = type.GetMethod("RevertCMDDuringBattle", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RevertCMDDuringBattle_6);
            args = new Type[]{};
            method = type.GetMethod("get_TimeSpace", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TimeSpace_7);
            args = new Type[]{};
            method = type.GetMethod("Pause", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Pause_8);
            args = new Type[]{};
            method = type.GetMethod("Resume", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Resume_9);
            args = new Type[]{};
            method = type.GetMethod("PauseLogic", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, PauseLogic_10);
            args = new Type[]{};
            method = type.GetMethod("ResumeLogic", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ResumeLogic_11);


        }


        static StackObject* Init_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic @battleLogic = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Init(@battleLogic);

            return __ret;
        }

        static StackObject* RevertCMD_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData> @dataList = (Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData>)typeof(Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @lastFrameIndex = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RevertCMD(@lastFrameIndex, @dataList);

            return __ret;
        }

        static StackObject* Stop_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Stop();

            return __ret;
        }

        static StackObject* Start_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Start();

            return __ret;
        }

        static StackObject* Dispose_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Dispose();

            return __ret;
        }

        static StackObject* get_IsRunning_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsRunning;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* RevertCMDDuringBattle_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData> @dataList = (Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData>)typeof(Google.Protobuf.Collections.RepeatedField<ETModel.Proto.SC_FrameData>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @lastFrameIndex = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RevertCMDDuringBattle(@lastFrameIndex, @dataList);

            return __ret;
        }

        static StackObject* get_TimeSpace_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TimeSpace;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* Pause_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Pause();

            return __ret;
        }

        static StackObject* Resume_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Resume();

            return __ret;
        }

        static StackObject* PauseLogic_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.PauseLogic();

            return __ret;
        }

        static StackObject* ResumeLogic_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver instance_of_this_method = (FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver)typeof(FightLogic_Hotfix.Scripts.Battle.BattleDriver.BaseBattleDriver).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ResumeLogic();

            return __ret;
        }



    }
}
