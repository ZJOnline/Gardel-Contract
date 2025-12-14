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
    unsafe class GPPlatform_VivoChannel_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.VivoChannel);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("OnPayComplete", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, OnPayComplete_0);

            field = type.GetField("appId", flag);
            app.RegisterCLRFieldGetter(field, get_appId_0);
            app.RegisterCLRFieldSetter(field, set_appId_0);


        }


        static StackObject* OnPayComplete_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @orderNumber = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GPPlatform.VivoChannel instance_of_this_method = (GPPlatform.VivoChannel)typeof(GPPlatform.VivoChannel).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.OnPayComplete(@orderNumber);

            return __ret;
        }


        static object get_appId_0(ref object o)
        {
            return GPPlatform.VivoChannel.appId;
        }
        static void set_appId_0(ref object o, object v)
        {
            GPPlatform.VivoChannel.appId = (System.String)v;
        }


    }
}
