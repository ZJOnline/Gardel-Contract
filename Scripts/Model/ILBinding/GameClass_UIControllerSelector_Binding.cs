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
    unsafe class GameClass_UIControllerSelector_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.UIControllerSelector);
            args = new Type[]{typeof(System.Action)};
            method = type.GetMethod("set_OnGameObjectEnable", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_OnGameObjectEnable_0);
            args = new Type[]{typeof(System.Action)};
            method = type.GetMethod("set_OnGameObjectDisable", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_OnGameObjectDisable_1);
            args = new Type[]{};
            method = type.GetMethod("get_UIObject", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_UIObject_2);
            args = new Type[]{typeof(System.Object)};
            method = type.GetMethod("set_UIObject", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_UIObject_3);

            field = type.GetField("SelectBehandClass", flag);
            app.RegisterCLRFieldGetter(field, get_SelectBehandClass_0);
            app.RegisterCLRFieldSetter(field, set_SelectBehandClass_0);
            field = type.GetField("UIConfigParam", flag);
            app.RegisterCLRFieldGetter(field, get_UIConfigParam_1);
            app.RegisterCLRFieldSetter(field, set_UIConfigParam_1);
            field = type.GetField("INT_TYPE", flag);
            app.RegisterCLRFieldGetter(field, get_INT_TYPE_2);
            field = type.GetField("LONG_TYPE", flag);
            app.RegisterCLRFieldGetter(field, get_LONG_TYPE_3);
            field = type.GetField("FLOAT_TYPE", flag);
            app.RegisterCLRFieldGetter(field, get_FLOAT_TYPE_4);
            field = type.GetField("DOUBLE_TYPE", flag);
            app.RegisterCLRFieldGetter(field, get_DOUBLE_TYPE_5);
            field = type.GetField("STR_TYPE", flag);
            app.RegisterCLRFieldGetter(field, get_STR_TYPE_6);
            field = type.GetField("BOOL_TYPE", flag);
            app.RegisterCLRFieldGetter(field, get_BOOL_TYPE_7);
            field = type.GetField("ENUM_TYPE", flag);
            app.RegisterCLRFieldGetter(field, get_ENUM_TYPE_8);


        }


        static StackObject* set_OnGameObjectEnable_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action @value = (System.Action)typeof(System.Action).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.UIControllerSelector instance_of_this_method = (GameClass.UIControllerSelector)typeof(GameClass.UIControllerSelector).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.OnGameObjectEnable = value;

            return __ret;
        }

        static StackObject* set_OnGameObjectDisable_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Action @value = (System.Action)typeof(System.Action).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.UIControllerSelector instance_of_this_method = (GameClass.UIControllerSelector)typeof(GameClass.UIControllerSelector).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.OnGameObjectDisable = value;

            return __ret;
        }

        static StackObject* get_UIObject_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.UIControllerSelector instance_of_this_method = (GameClass.UIControllerSelector)typeof(GameClass.UIControllerSelector).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.UIObject;

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance, true);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method, true);
        }

        static StackObject* set_UIObject_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Object @value = (System.Object)typeof(System.Object).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.UIControllerSelector instance_of_this_method = (GameClass.UIControllerSelector)typeof(GameClass.UIControllerSelector).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UIObject = value;

            return __ret;
        }


        static object get_SelectBehandClass_0(ref object o)
        {
            return ((GameClass.UIControllerSelector)o).SelectBehandClass;
        }
        static void set_SelectBehandClass_0(ref object o, object v)
        {
            ((GameClass.UIControllerSelector)o).SelectBehandClass = (System.String)v;
        }
        static object get_UIConfigParam_1(ref object o)
        {
            return ((GameClass.UIControllerSelector)o).UIConfigParam;
        }
        static void set_UIConfigParam_1(ref object o, object v)
        {
            ((GameClass.UIControllerSelector)o).UIConfigParam = (System.Collections.Generic.List<GameClass.UIConfigParameter>)v;
        }
        static object get_INT_TYPE_2(ref object o)
        {
            return GameClass.UIControllerSelector.INT_TYPE;
        }
        static object get_LONG_TYPE_3(ref object o)
        {
            return GameClass.UIControllerSelector.LONG_TYPE;
        }
        static object get_FLOAT_TYPE_4(ref object o)
        {
            return GameClass.UIControllerSelector.FLOAT_TYPE;
        }
        static object get_DOUBLE_TYPE_5(ref object o)
        {
            return GameClass.UIControllerSelector.DOUBLE_TYPE;
        }
        static object get_STR_TYPE_6(ref object o)
        {
            return GameClass.UIControllerSelector.STR_TYPE;
        }
        static object get_BOOL_TYPE_7(ref object o)
        {
            return GameClass.UIControllerSelector.BOOL_TYPE;
        }
        static object get_ENUM_TYPE_8(ref object o)
        {
            return GameClass.UIControllerSelector.ENUM_TYPE;
        }


    }
}
