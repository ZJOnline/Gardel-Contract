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
    unsafe class GPPlatform_BasePlatformOutput_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.BasePlatformOutput);
            args = new Type[]{};
            method = type.GetMethod("get_RetDesc", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_RetDesc_0);
            args = new Type[]{};
            method = type.GetMethod("get_RetCode", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_RetCode_1);

            field = type.GetField("retDes", flag);
            app.RegisterCLRFieldGetter(field, get_retDes_0);
            app.RegisterCLRFieldSetter(field, set_retDes_0);
            field = type.GetField("retCode", flag);
            app.RegisterCLRFieldGetter(field, get_retCode_1);
            app.RegisterCLRFieldSetter(field, set_retCode_1);


        }


        static StackObject* get_RetDesc_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.BasePlatformOutput instance_of_this_method = (GPPlatform.BasePlatformOutput)typeof(GPPlatform.BasePlatformOutput).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.RetDesc;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_RetCode_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GPPlatform.BasePlatformOutput instance_of_this_method = (GPPlatform.BasePlatformOutput)typeof(GPPlatform.BasePlatformOutput).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.RetCode;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }


        static object get_retDes_0(ref object o)
        {
            return ((GPPlatform.BasePlatformOutput)o).retDes;
        }
        static void set_retDes_0(ref object o, object v)
        {
            ((GPPlatform.BasePlatformOutput)o).retDes = (System.String)v;
        }
        static object get_retCode_1(ref object o)
        {
            return ((GPPlatform.BasePlatformOutput)o).retCode;
        }
        static void set_retCode_1(ref object o, object v)
        {
            ((GPPlatform.BasePlatformOutput)o).retCode = (System.Int32)v;
        }


    }
}
