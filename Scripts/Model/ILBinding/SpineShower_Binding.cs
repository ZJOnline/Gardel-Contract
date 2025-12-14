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
    unsafe class SpineShower_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::SpineShower);
            args = new Type[]{typeof(UnityEngine.GameObject), typeof(UnityEngine.Vector2)};
            method = type.GetMethod("SetSpine", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetSpine_0);
            args = new Type[]{typeof(UnityEngine.GameObject)};
            method = type.GetMethod("set_SpineStageTemplate", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_SpineStageTemplate_1);

            field = type.GetField("OnAwakeAction", flag);
            app.RegisterCLRFieldGetter(field, get_OnAwakeAction_0);
            app.RegisterCLRFieldSetter(field, set_OnAwakeAction_0);
            field = type.GetField("OnEnableAction", flag);
            app.RegisterCLRFieldGetter(field, get_OnEnableAction_1);
            app.RegisterCLRFieldSetter(field, set_OnEnableAction_1);
            field = type.GetField("OnDisableAction", flag);
            app.RegisterCLRFieldGetter(field, get_OnDisableAction_2);
            app.RegisterCLRFieldSetter(field, set_OnDisableAction_2);
            field = type.GetField("OnDestroyAction", flag);
            app.RegisterCLRFieldGetter(field, get_OnDestroyAction_3);
            app.RegisterCLRFieldSetter(field, set_OnDestroyAction_3);


        }


        static StackObject* SetSpine_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector2 @offset = (UnityEngine.Vector2)typeof(UnityEngine.Vector2).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            UnityEngine.GameObject @spineAsset = (UnityEngine.GameObject)typeof(UnityEngine.GameObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            global::SpineShower instance_of_this_method = (global::SpineShower)typeof(global::SpineShower).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetSpine(@spineAsset, @offset);

            return __ret;
        }

        static StackObject* set_SpineStageTemplate_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.GameObject @value = (UnityEngine.GameObject)typeof(UnityEngine.GameObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::SpineShower instance_of_this_method = (global::SpineShower)typeof(global::SpineShower).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SpineStageTemplate = value;

            return __ret;
        }


        static object get_OnAwakeAction_0(ref object o)
        {
            return global::SpineShower.OnAwakeAction;
        }
        static void set_OnAwakeAction_0(ref object o, object v)
        {
            global::SpineShower.OnAwakeAction = (System.Action<UnityEngine.UI.RawImage, global::SpineShower>)v;
        }
        static object get_OnEnableAction_1(ref object o)
        {
            return global::SpineShower.OnEnableAction;
        }
        static void set_OnEnableAction_1(ref object o, object v)
        {
            global::SpineShower.OnEnableAction = (System.Action<UnityEngine.UI.RawImage>)v;
        }
        static object get_OnDisableAction_2(ref object o)
        {
            return global::SpineShower.OnDisableAction;
        }
        static void set_OnDisableAction_2(ref object o, object v)
        {
            global::SpineShower.OnDisableAction = (System.Action<UnityEngine.UI.RawImage>)v;
        }
        static object get_OnDestroyAction_3(ref object o)
        {
            return global::SpineShower.OnDestroyAction;
        }
        static void set_OnDestroyAction_3(ref object o, object v)
        {
            global::SpineShower.OnDestroyAction = (System.Action<UnityEngine.UI.RawImage>)v;
        }


    }
}
