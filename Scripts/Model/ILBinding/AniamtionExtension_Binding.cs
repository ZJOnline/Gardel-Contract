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
    unsafe class AniamtionExtension_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(global::AniamtionExtension);
            args = new Type[]{typeof(UnityEngine.Animation)};
            method = type.GetMethod("AddAnimationEventUtil", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddAnimationEventUtil_0);
            args = new Type[]{typeof(UnityEngine.AnimationClip)};
            method = type.GetMethod("AddPlayEndEvent", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddPlayEndEvent_1);
            args = new Type[]{typeof(UnityEngine.Animation), typeof(UnityEngine.AnimationClip), typeof(System.Int32), typeof(System.String), typeof(System.Action<System.String, System.String>)};
            method = type.GetMethod("AddClipByFrameEvent", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddClipByFrameEvent_2);
            args = new Type[]{typeof(UnityEngine.Animation), typeof(System.Int32), typeof(System.String)};
            method = type.GetMethod("StopAnimationInFrament", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, StopAnimationInFrament_3);
            args = new Type[]{typeof(UnityEngine.Animation), typeof(System.Action<System.String>), typeof(System.Boolean)};
            method = type.GetMethod("AddClipPlayEnd", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddClipPlayEnd_4);
            args = new Type[]{typeof(UnityEngine.Animation), typeof(System.String)};
            method = type.GetMethod("PausePlay", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, PausePlay_5);
            args = new Type[]{typeof(UnityEngine.Animation), typeof(System.String)};
            method = type.GetMethod("ContinuePlay", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ContinuePlay_6);
            args = new Type[]{typeof(UnityEngine.Animation), typeof(System.String)};
            method = type.GetMethod("StopAnimationInFirst", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, StopAnimationInFirst_7);
            args = new Type[]{typeof(UnityEngine.Animation), typeof(System.String)};
            method = type.GetMethod("StopAnimationInLast", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, StopAnimationInLast_8);
            args = new Type[]{typeof(UnityEngine.AnimationClip), typeof(System.Int32), typeof(System.String)};
            method = type.GetMethod("AddEventByFrameEx", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddEventByFrameEx_9);
            args = new Type[]{typeof(UnityEngine.Animation), typeof(UnityEngine.AnimationClip), typeof(System.Action<System.String>)};
            method = type.GetMethod("AddClipPlayEnd", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddClipPlayEnd_10);
            args = new Type[]{typeof(UnityEngine.Animation), typeof(UnityEngine.AnimationClip), typeof(System.Single), typeof(System.String), typeof(System.Action<System.String, System.String>)};
            method = type.GetMethod("AddClipByTimeEvent", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddClipByTimeEvent_11);


        }


        static StackObject* AddAnimationEventUtil_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Animation @animation = (UnityEngine.Animation)typeof(UnityEngine.Animation).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = global::AniamtionExtension.AddAnimationEventUtil(@animation);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* AddPlayEndEvent_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.AnimationClip @animationClip = (UnityEngine.AnimationClip)typeof(UnityEngine.AnimationClip).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.AddPlayEndEvent(@animationClip);

            return __ret;
        }

        static StackObject* AddClipByFrameEvent_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 5);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.String, System.String> @onfinsh = (System.Action<System.String, System.String>)typeof(System.Action<System.String, System.String>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.String @stringParameter = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Int32 @frame = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            UnityEngine.AnimationClip @clip = (UnityEngine.AnimationClip)typeof(UnityEngine.AnimationClip).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 5);
            UnityEngine.Animation @animation = (UnityEngine.Animation)typeof(UnityEngine.Animation).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.AddClipByFrameEvent(@animation, @clip, @frame, @stringParameter, @onfinsh);

            return __ret;
        }

        static StackObject* StopAnimationInFrament_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @name = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @frame = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            UnityEngine.Animation @ani = (UnityEngine.Animation)typeof(UnityEngine.Animation).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.StopAnimationInFrament(@ani, @frame, @name);

            return __ret;
        }

        static StackObject* AddClipPlayEnd_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isNeedAll = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Action<System.String> @onfinsh = (System.Action<System.String>)typeof(System.Action<System.String>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            UnityEngine.Animation @animation = (UnityEngine.Animation)typeof(UnityEngine.Animation).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.AddClipPlayEnd(@animation, @onfinsh, @isNeedAll);

            return __ret;
        }

        static StackObject* PausePlay_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @name = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            UnityEngine.Animation @ani = (UnityEngine.Animation)typeof(UnityEngine.Animation).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.PausePlay(@ani, @name);

            return __ret;
        }

        static StackObject* ContinuePlay_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @name = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            UnityEngine.Animation @ani = (UnityEngine.Animation)typeof(UnityEngine.Animation).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.ContinuePlay(@ani, @name);

            return __ret;
        }

        static StackObject* StopAnimationInFirst_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @name = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            UnityEngine.Animation @ani = (UnityEngine.Animation)typeof(UnityEngine.Animation).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.StopAnimationInFirst(@ani, @name);

            return __ret;
        }

        static StackObject* StopAnimationInLast_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @name = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            UnityEngine.Animation @ani = (UnityEngine.Animation)typeof(UnityEngine.Animation).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.StopAnimationInLast(@ani, @name);

            return __ret;
        }

        static StackObject* AddEventByFrameEx_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @stringParameter = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @frame = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            UnityEngine.AnimationClip @animationClip = (UnityEngine.AnimationClip)typeof(UnityEngine.AnimationClip).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.AddEventByFrameEx(@animationClip, @frame, @stringParameter);

            return __ret;
        }

        static StackObject* AddClipPlayEnd_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.String> @onfinsh = (System.Action<System.String>)typeof(System.Action<System.String>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            UnityEngine.AnimationClip @clip = (UnityEngine.AnimationClip)typeof(UnityEngine.AnimationClip).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            UnityEngine.Animation @animation = (UnityEngine.Animation)typeof(UnityEngine.Animation).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.AddClipPlayEnd(@animation, @clip, @onfinsh);

            return __ret;
        }

        static StackObject* AddClipByTimeEvent_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 5);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action<System.String, System.String> @onfinsh = (System.Action<System.String, System.String>)typeof(System.Action<System.String, System.String>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.String @stringParameter = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Single @time = *(float*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            UnityEngine.AnimationClip @clip = (UnityEngine.AnimationClip)typeof(UnityEngine.AnimationClip).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 5);
            UnityEngine.Animation @animation = (UnityEngine.Animation)typeof(UnityEngine.Animation).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::AniamtionExtension.AddClipByTimeEvent(@animation, @clip, @time, @stringParameter, @onfinsh);

            return __ret;
        }



    }
}
