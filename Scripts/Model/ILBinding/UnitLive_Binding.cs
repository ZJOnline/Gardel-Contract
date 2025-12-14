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
    unsafe class UnitLive_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(global::UnitLive);
            args = new Type[]{typeof(System.String), typeof(FightLogic_Hotfix.Scripts.LogicObject.AnimationLoopEnum), typeof(FightLogic_Hotfix.Scripts.LogicObject.AnimationAddIdleEnum), typeof(System.Single)};
            method = type.GetMethod("SetAnimation", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetAnimation_0);
            args = new Type[]{};
            method = type.GetMethod("get_HitPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_HitPos_1);
            args = new Type[]{typeof(global::LiveUnitHudCtrl.VisibleSwitch), typeof(System.Boolean)};
            method = type.GetMethod("SetHudVisible", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetHudVisible_2);
            args = new Type[]{};
            method = type.GetMethod("Disappear", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Disappear_3);


        }


        static StackObject* SetAnimation_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 5);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Single @timeScale = *(float*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.LogicObject.AnimationAddIdleEnum @addIdleEnum = (FightLogic_Hotfix.Scripts.LogicObject.AnimationAddIdleEnum)typeof(FightLogic_Hotfix.Scripts.LogicObject.AnimationAddIdleEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            FightLogic_Hotfix.Scripts.LogicObject.AnimationLoopEnum @loopEnum = (FightLogic_Hotfix.Scripts.LogicObject.AnimationLoopEnum)typeof(FightLogic_Hotfix.Scripts.LogicObject.AnimationLoopEnum).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            System.String @animationName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 5);
            global::UnitLive instance_of_this_method = (global::UnitLive)typeof(global::UnitLive).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetAnimation(@animationName, @loopEnum, @addIdleEnum, @timeScale);

            return __ret;
        }

        static StackObject* get_HitPos_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::UnitLive instance_of_this_method = (global::UnitLive)typeof(global::UnitLive).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.HitPos;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* SetHudVisible_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isVisible = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::LiveUnitHudCtrl.VisibleSwitch @type = (global::LiveUnitHudCtrl.VisibleSwitch)typeof(global::LiveUnitHudCtrl.VisibleSwitch).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            global::UnitLive instance_of_this_method = (global::UnitLive)typeof(global::UnitLive).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetHudVisible(@type, @isVisible);

            return __ret;
        }

        static StackObject* Disappear_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::UnitLive instance_of_this_method = (global::UnitLive)typeof(global::UnitLive).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Disappear();

            return __ret;
        }



    }
}
