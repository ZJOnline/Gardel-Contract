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
    unsafe class GameClass_UnitViewer_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.UnitViewer);
            args = new Type[]{};
            method = type.GetMethod("get_DataContext", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_DataContext_0);
            args = new Type[]{typeof(UnityEngine.Camera)};
            method = type.GetMethod("set_WatchCamera", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_WatchCamera_1);
            args = new Type[]{typeof(Cinemachine.CinemachineVirtualCamera)};
            method = type.GetMethod("set_VirtualCamera", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_VirtualCamera_2);

            field = type.GetField("BattlingFlagTemplate", flag);
            app.RegisterCLRFieldGetter(field, get_BattlingFlagTemplate_0);
            app.RegisterCLRFieldSetter(field, set_BattlingFlagTemplate_0);
            field = type.GetField("DebugMovePositionTemplate", flag);
            app.RegisterCLRFieldGetter(field, get_DebugMovePositionTemplate_1);
            app.RegisterCLRFieldSetter(field, set_DebugMovePositionTemplate_1);


        }


        static StackObject* get_DataContext_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.UnitViewer instance_of_this_method = (GameClass.UnitViewer)typeof(GameClass.UnitViewer).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.DataContext;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* set_WatchCamera_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Camera @value = (UnityEngine.Camera)typeof(UnityEngine.Camera).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            GameClass.UnitViewer.WatchCamera = value;

            return __ret;
        }

        static StackObject* set_VirtualCamera_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            Cinemachine.CinemachineVirtualCamera @value = (Cinemachine.CinemachineVirtualCamera)typeof(Cinemachine.CinemachineVirtualCamera).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            GameClass.UnitViewer.VirtualCamera = value;

            return __ret;
        }


        static object get_BattlingFlagTemplate_0(ref object o)
        {
            return GameClass.UnitViewer.BattlingFlagTemplate;
        }
        static void set_BattlingFlagTemplate_0(ref object o, object v)
        {
            GameClass.UnitViewer.BattlingFlagTemplate = (UnityEngine.GameObject)v;
        }
        static object get_DebugMovePositionTemplate_1(ref object o)
        {
            return GameClass.UnitViewer.DebugMovePositionTemplate;
        }
        static void set_DebugMovePositionTemplate_1(ref object o, object v)
        {
            GameClass.UnitViewer.DebugMovePositionTemplate = (UnityEngine.GameObject)v;
        }


    }
}
