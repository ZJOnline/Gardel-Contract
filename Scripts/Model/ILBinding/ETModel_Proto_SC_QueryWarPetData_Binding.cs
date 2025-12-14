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
    unsafe class ETModel_Proto_SC_QueryWarPetData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(ETModel.Proto.SC_QueryWarPetData);
            args = new Type[]{};
            method = type.GetMethod("get_RetCode", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_RetCode_0);
            args = new Type[]{};
            method = type.GetMethod("get_PetList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PetList_1);
            args = new Type[]{};
            method = type.GetMethod("get_BanedIdx", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BanedIdx_2);
            args = new Type[]{};
            method = type.GetMethod("get_BanExpireTime", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BanExpireTime_3);


        }


        static StackObject* get_RetCode_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.SC_QueryWarPetData instance_of_this_method = (ETModel.Proto.SC_QueryWarPetData)typeof(ETModel.Proto.SC_QueryWarPetData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.RetCode;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_PetList_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.SC_QueryWarPetData instance_of_this_method = (ETModel.Proto.SC_QueryWarPetData)typeof(ETModel.Proto.SC_QueryWarPetData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PetList;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BanedIdx_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.SC_QueryWarPetData instance_of_this_method = (ETModel.Proto.SC_QueryWarPetData)typeof(ETModel.Proto.SC_QueryWarPetData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BanedIdx;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_BanExpireTime_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.SC_QueryWarPetData instance_of_this_method = (ETModel.Proto.SC_QueryWarPetData)typeof(ETModel.Proto.SC_QueryWarPetData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BanExpireTime;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }



    }
}
