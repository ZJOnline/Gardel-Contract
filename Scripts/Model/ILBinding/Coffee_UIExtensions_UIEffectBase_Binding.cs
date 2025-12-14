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
    unsafe class Coffee_UIExtensions_UIEffectBase_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(Coffee.UIExtensions.UIEffectBase);
            args = new Type[]{typeof(System.Func<System.String, UnityEngine.Shader>)};
            method = type.GetMethod("set_ShaderGetter", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_ShaderGetter_0);


        }


        static StackObject* set_ShaderGetter_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Func<System.String, UnityEngine.Shader> @value = (System.Func<System.String, UnityEngine.Shader>)typeof(System.Func<System.String, UnityEngine.Shader>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            Coffee.UIExtensions.UIEffectBase.ShaderGetter = value;

            return __ret;
        }



    }
}
