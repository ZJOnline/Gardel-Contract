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
    unsafe class FightViewer_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(global::FightViewer);
            args = new Type[]{};
            method = type.GetMethod("get_FightCameraRaw", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_FightCameraRaw_0);
            args = new Type[]{};
            method = type.GetMethod("get_FightCamera", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_FightCamera_1);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic), typeof(global::ITimeSpace), typeof(System.Boolean)};
            method = type.GetMethod("FightBegin", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, FightBegin_2);
            args = new Type[]{};
            method = type.GetMethod("FightEnd", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, FightEnd_3);
            args = new Type[]{};
            method = type.GetMethod("FightSkip", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, FightSkip_4);
            args = new Type[]{typeof(System.Func<System.Boolean>)};
            method = type.GetMethod("SetHasFightUIFuc", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetHasFightUIFuc_5);
            args = new Type[]{typeof(UnityEngine.Camera)};
            method = type.GetMethod("SetUICamera", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetUICamera_6);
            args = new Type[]{typeof(UnityEngine.GameObject)};
            method = type.GetMethod("SetUIRoot", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetUIRoot_7);
            args = new Type[]{typeof(System.Action<UnityEngine.UI.Image, System.String, System.Boolean>)};
            method = type.GetMethod("SetLoadSpriteAction", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetLoadSpriteAction_8);
            args = new Type[]{};
            method = type.GetMethod("get_BattleView", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BattleView_9);
            args = new Type[]{};
            method = type.GetMethod("get_IsInFightScene", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsInFightScene_10);


        }


        static StackObject* get_FightCameraRaw_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = global::FightViewer.FightCameraRaw;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_FightCamera_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = global::FightViewer.FightCamera;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* FightBegin_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isTest = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::ITimeSpace @timeSpace = (global::ITimeSpace)typeof(global::ITimeSpace).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            FightLogic_Hotfix.Scripts.Battle.BattleLogic @battleLogic = (FightLogic_Hotfix.Scripts.Battle.BattleLogic)typeof(FightLogic_Hotfix.Scripts.Battle.BattleLogic).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::FightViewer.FightBegin(@battleLogic, @timeSpace, @isTest);

            return __ret;
        }

        static StackObject* FightEnd_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            global::FightViewer.FightEnd();

            return __ret;
        }

        static StackObject* FightSkip_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            global::FightViewer.FightSkip();

            return __ret;
        }

        static StackObject* SetHasFightUIFuc_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Func<System.Boolean> @func = (System.Func<System.Boolean>)typeof(System.Func<System.Boolean>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::FightViewer.SetHasFightUIFuc(@func);

            return __ret;
        }

        static StackObject* SetUICamera_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Camera @uiCamera = (UnityEngine.Camera)typeof(UnityEngine.Camera).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::FightViewer.SetUICamera(@uiCamera);

            return __ret;
        }

        static StackObject* SetUIRoot_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.GameObject @uiRoot = (UnityEngine.GameObject)typeof(UnityEngine.GameObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::FightViewer.SetUIRoot(@uiRoot);

            return __ret;
        }

        static StackObject* SetLoadSpriteAction_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<UnityEngine.UI.Image, System.String, System.Boolean> @action = (System.Action<UnityEngine.UI.Image, System.String, System.Boolean>)typeof(System.Action<UnityEngine.UI.Image, System.String, System.Boolean>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::FightViewer.SetLoadSpriteAction(@action);

            return __ret;
        }

        static StackObject* get_BattleView_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = global::FightViewer.BattleView;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_IsInFightScene_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = global::FightViewer.IsInFightScene;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }



    }
}
