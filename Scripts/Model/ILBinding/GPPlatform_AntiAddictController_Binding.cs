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
    unsafe class GPPlatform_AntiAddictController_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.AntiAddictController);
            args = new Type[]{typeof(System.Single)};
            method = type.GetMethod("CanPurchaseThisItem", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CanPurchaseThisItem_0);
            args = new Type[]{};
            method = type.GetMethod("Refresh", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Refresh_1);
            args = new Type[]{};
            method = type.GetMethod("StartAntiAddictFlow", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, StartAntiAddictFlow_2);

            field = type.GetField("Enabled", flag);
            app.RegisterCLRFieldGetter(field, get_Enabled_0);
            app.RegisterCLRFieldSetter(field, set_Enabled_0);
            field = type.GetField("AntiAddictHandler", flag);
            app.RegisterCLRFieldGetter(field, get_AntiAddictHandler_1);
            app.RegisterCLRFieldSetter(field, set_AntiAddictHandler_1);


        }


        static StackObject* CanPurchaseThisItem_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Single @rmb = *(float*)&ptr_of_this_method->Value;


            var result_of_this_method = GPPlatform.AntiAddictController.CanPurchaseThisItem(@rmb);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* Refresh_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = GPPlatform.AntiAddictController.Refresh();

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* StartAntiAddictFlow_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = GPPlatform.AntiAddictController.StartAntiAddictFlow();

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_Enabled_0(ref object o)
        {
            return GPPlatform.AntiAddictController.Enabled;
        }
        static void set_Enabled_0(ref object o, object v)
        {
            GPPlatform.AntiAddictController.Enabled = (System.Boolean)v;
        }
        static object get_AntiAddictHandler_1(ref object o)
        {
            return GPPlatform.AntiAddictController.AntiAddictHandler;
        }
        static void set_AntiAddictHandler_1(ref object o, object v)
        {
            GPPlatform.AntiAddictController.AntiAddictHandler = (GPPlatform.IAntiAddictHandler)v;
        }


    }
}
