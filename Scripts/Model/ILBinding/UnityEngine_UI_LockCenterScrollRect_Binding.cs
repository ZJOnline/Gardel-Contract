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
    unsafe class UnityEngine_UI_LockCenterScrollRect_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(UnityEngine.UI.LockCenterScrollRect);
            args = new Type[]{};
            method = type.GetMethod("get_CurrentIndex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_CurrentIndex_0);
            args = new Type[]{};
            method = type.GetMethod("SetChildDirty", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetChildDirty_1);
            args = new Type[]{};
            method = type.GetMethod("get_horizontalNormalizedPosition", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_horizontalNormalizedPosition_2);
            args = new Type[]{};
            method = type.GetMethod("get_content", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_content_3);

            field = type.GetField("IsLockCenter", flag);
            app.RegisterCLRFieldGetter(field, get_IsLockCenter_0);
            app.RegisterCLRFieldSetter(field, set_IsLockCenter_0);


        }


        static StackObject* get_CurrentIndex_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.UI.LockCenterScrollRect instance_of_this_method = (UnityEngine.UI.LockCenterScrollRect)typeof(UnityEngine.UI.LockCenterScrollRect).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CurrentIndex;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* SetChildDirty_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.UI.LockCenterScrollRect instance_of_this_method = (UnityEngine.UI.LockCenterScrollRect)typeof(UnityEngine.UI.LockCenterScrollRect).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetChildDirty();

            return __ret;
        }

        static StackObject* get_horizontalNormalizedPosition_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.UI.LockCenterScrollRect instance_of_this_method = (UnityEngine.UI.LockCenterScrollRect)typeof(UnityEngine.UI.LockCenterScrollRect).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.horizontalNormalizedPosition;

            __ret->ObjectType = ObjectTypes.Float;
            *(float*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_content_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.UI.LockCenterScrollRect instance_of_this_method = (UnityEngine.UI.LockCenterScrollRect)typeof(UnityEngine.UI.LockCenterScrollRect).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.content;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_IsLockCenter_0(ref object o)
        {
            return ((UnityEngine.UI.LockCenterScrollRect)o).IsLockCenter;
        }
        static void set_IsLockCenter_0(ref object o, object v)
        {
            ((UnityEngine.UI.LockCenterScrollRect)o).IsLockCenter = (System.Boolean)v;
        }


    }
}
