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
    unsafe class ClickListener_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::ClickListener);
            args = new Type[]{typeof(UnityEngine.Camera), typeof(UnityEngine.Camera), typeof(global::UnitUIModel)};
            method = type.GetMethod("Track", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Track_0);
            args = new Type[]{};
            method = type.GetMethod("StopTrack", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, StopTrack_1);

            field = type.GetField("OnClicked", flag);
            app.RegisterCLRFieldGetter(field, get_OnClicked_0);
            app.RegisterCLRFieldSetter(field, set_OnClicked_0);
            field = type.GetField("m_target", flag);
            app.RegisterCLRFieldGetter(field, get_m_target_1);
            app.RegisterCLRFieldSetter(field, set_m_target_1);


        }


        static StackObject* Track_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 4);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::UnitUIModel @go = (global::UnitUIModel)typeof(global::UnitUIModel).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            UnityEngine.Camera @uiCamera = (UnityEngine.Camera)typeof(UnityEngine.Camera).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            UnityEngine.Camera @goCam = (UnityEngine.Camera)typeof(UnityEngine.Camera).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            global::ClickListener instance_of_this_method = (global::ClickListener)typeof(global::ClickListener).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Track(@goCam, @uiCamera, @go);

            return __ret;
        }

        static StackObject* StopTrack_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::ClickListener instance_of_this_method = (global::ClickListener)typeof(global::ClickListener).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.StopTrack();

            return __ret;
        }


        static object get_OnClicked_0(ref object o)
        {
            return ((global::ClickListener)o).OnClicked;
        }
        static void set_OnClicked_0(ref object o, object v)
        {
            ((global::ClickListener)o).OnClicked = (System.Action<global::UnitUIModel>)v;
        }
        static object get_m_target_1(ref object o)
        {
            return ((global::ClickListener)o).m_target;
        }
        static void set_m_target_1(ref object o, object v)
        {
            ((global::ClickListener)o).m_target = (global::UnitUIModel)v;
        }


    }
}
