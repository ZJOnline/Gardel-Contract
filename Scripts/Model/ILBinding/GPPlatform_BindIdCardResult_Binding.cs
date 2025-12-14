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
    unsafe class GPPlatform_BindIdCardResult_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.BindIdCardResult);

            field = type.GetField("CancelBind", flag);
            app.RegisterCLRFieldGetter(field, get_CancelBind_0);
            app.RegisterCLRFieldSetter(field, set_CancelBind_0);
            field = type.GetField("RealName", flag);
            app.RegisterCLRFieldGetter(field, get_RealName_1);
            app.RegisterCLRFieldSetter(field, set_RealName_1);
            field = type.GetField("IdCard", flag);
            app.RegisterCLRFieldGetter(field, get_IdCard_2);
            app.RegisterCLRFieldSetter(field, set_IdCard_2);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_CancelBind_0(ref object o)
        {
            return ((GPPlatform.BindIdCardResult)o).CancelBind;
        }
        static void set_CancelBind_0(ref object o, object v)
        {
            ((GPPlatform.BindIdCardResult)o).CancelBind = (System.Boolean)v;
        }
        static object get_RealName_1(ref object o)
        {
            return ((GPPlatform.BindIdCardResult)o).RealName;
        }
        static void set_RealName_1(ref object o, object v)
        {
            ((GPPlatform.BindIdCardResult)o).RealName = (System.String)v;
        }
        static object get_IdCard_2(ref object o)
        {
            return ((GPPlatform.BindIdCardResult)o).IdCard;
        }
        static void set_IdCard_2(ref object o, object v)
        {
            ((GPPlatform.BindIdCardResult)o).IdCard = (System.String)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new GPPlatform.BindIdCardResult();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
