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
    unsafe class GameClass_UI_LocalizationText_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.UI.LocalizationText);
            args = new Type[]{};
            method = type.GetMethod("RefreshRandomTip", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RefreshRandomTip_0);

            field = type.GetField("GetLocalizedString", flag);
            app.RegisterCLRFieldGetter(field, get_GetLocalizedString_0);
            app.RegisterCLRFieldSetter(field, set_GetLocalizedString_0);
            field = type.GetField("GetLocalizedStringRandom", flag);
            app.RegisterCLRFieldGetter(field, get_GetLocalizedStringRandom_1);
            app.RegisterCLRFieldSetter(field, set_GetLocalizedStringRandom_1);
            field = type.GetField("RandomGroupId", flag);
            app.RegisterCLRFieldGetter(field, get_RandomGroupId_2);
            app.RegisterCLRFieldSetter(field, set_RandomGroupId_2);


        }


        static StackObject* RefreshRandomTip_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.UI.LocalizationText instance_of_this_method = (GameClass.UI.LocalizationText)typeof(GameClass.UI.LocalizationText).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RefreshRandomTip();

            return __ret;
        }


        static object get_GetLocalizedString_0(ref object o)
        {
            return GameClass.UI.LocalizationText.GetLocalizedString;
        }
        static void set_GetLocalizedString_0(ref object o, object v)
        {
            GameClass.UI.LocalizationText.GetLocalizedString = (System.Func<System.Int32, System.String>)v;
        }
        static object get_GetLocalizedStringRandom_1(ref object o)
        {
            return GameClass.UI.LocalizationText.GetLocalizedStringRandom;
        }
        static void set_GetLocalizedStringRandom_1(ref object o, object v)
        {
            GameClass.UI.LocalizationText.GetLocalizedStringRandom = (System.Func<System.Int32, System.String>)v;
        }
        static object get_RandomGroupId_2(ref object o)
        {
            return ((GameClass.UI.LocalizationText)o).RandomGroupId;
        }
        static void set_RandomGroupId_2(ref object o, object v)
        {
            ((GameClass.UI.LocalizationText)o).RandomGroupId = (System.Int32)v;
        }


    }
}
