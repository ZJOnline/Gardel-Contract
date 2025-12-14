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
    unsafe class GPPlatform_FirebaseChannel_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.FirebaseChannel);
            args = new Type[]{};
            method = type.GetMethod("DoGoogleLogin", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DoGoogleLogin_0);
            args = new Type[]{};
            method = type.GetMethod("DoSignInWithApple", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DoSignInWithApple_1);
            args = new Type[]{};
            method = type.GetMethod("DoFacebookLogin", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DoFacebookLogin_2);
            args = new Type[]{};
            method = type.GetMethod("ClearHyzGuestInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ClearHyzGuestInfo_3);

            field = type.GetField("NeedGameCenterAction", flag);
            app.RegisterCLRFieldGetter(field, get_NeedGameCenterAction_0);
            app.RegisterCLRFieldSetter(field, set_NeedGameCenterAction_0);
            field = type.GetField("HyzBindGues", flag);
            app.RegisterCLRFieldGetter(field, get_HyzBindGues_1);
            app.RegisterCLRFieldSetter(field, set_HyzBindGues_1);
            field = type.GetField("OutAction", flag);
            app.RegisterCLRFieldGetter(field, get_OutAction_2);
            app.RegisterCLRFieldSetter(field, set_OutAction_2);


        }


        static StackObject* DoGoogleLogin_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.FirebaseChannel instance_of_this_method = (GPPlatform.FirebaseChannel)typeof(GPPlatform.FirebaseChannel).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.DoGoogleLogin();

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* DoSignInWithApple_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.FirebaseChannel instance_of_this_method = (GPPlatform.FirebaseChannel)typeof(GPPlatform.FirebaseChannel).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.DoSignInWithApple();

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* DoFacebookLogin_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.FirebaseChannel instance_of_this_method = (GPPlatform.FirebaseChannel)typeof(GPPlatform.FirebaseChannel).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.DoFacebookLogin();

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* ClearHyzGuestInfo_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.FirebaseChannel instance_of_this_method = (GPPlatform.FirebaseChannel)typeof(GPPlatform.FirebaseChannel).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ClearHyzGuestInfo();

            return __ret;
        }


        static object get_NeedGameCenterAction_0(ref object o)
        {
            return ((GPPlatform.FirebaseChannel)o).NeedGameCenterAction;
        }
        static void set_NeedGameCenterAction_0(ref object o, object v)
        {
            ((GPPlatform.FirebaseChannel)o).NeedGameCenterAction = (System.Action)v;
        }
        static object get_HyzBindGues_1(ref object o)
        {
            return ((GPPlatform.FirebaseChannel)o).HyzBindGues;
        }
        static void set_HyzBindGues_1(ref object o, object v)
        {
            ((GPPlatform.FirebaseChannel)o).HyzBindGues = (System.Func<System.Threading.Tasks.Task<System.Int32>>)v;
        }
        static object get_OutAction_2(ref object o)
        {
            return ((GPPlatform.FirebaseChannel)o).OutAction;
        }
        static void set_OutAction_2(ref object o, object v)
        {
            ((GPPlatform.FirebaseChannel)o).OutAction = (System.Action<GPPlatform.Login.Output>)v;
        }


    }
}
