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
    unsafe class ETModel_TheWarStationTroopsData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(ETModel.TheWarStationTroopsData);
            args = new Type[]{};
            method = type.GetMethod("get_CellPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_CellPos_0);
            args = new Type[]{};
            method = type.GetMethod("get_IsAnyPetStation", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsAnyPetStation_1);
            args = new Type[]{typeof(ETModel.TheWarPetInfo)};
            method = type.GetMethod("ChangeStationPet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ChangeStationPet_2);
            args = new Type[]{};
            method = type.GetMethod("GetStationPet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetStationPet_3);


        }


        static StackObject* get_CellPos_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarStationTroopsData instance_of_this_method = (ETModel.TheWarStationTroopsData)typeof(ETModel.TheWarStationTroopsData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CellPos;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_IsAnyPetStation_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarStationTroopsData instance_of_this_method = (ETModel.TheWarStationTroopsData)typeof(ETModel.TheWarStationTroopsData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsAnyPetStation;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* ChangeStationPet_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPetInfo @petInfo = (ETModel.TheWarPetInfo)typeof(ETModel.TheWarPetInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarStationTroopsData instance_of_this_method = (ETModel.TheWarStationTroopsData)typeof(ETModel.TheWarStationTroopsData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ChangeStationPet(@petInfo);

            return __ret;
        }

        static StackObject* GetStationPet_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarStationTroopsData instance_of_this_method = (ETModel.TheWarStationTroopsData)typeof(ETModel.TheWarStationTroopsData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetStationPet();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }



    }
}
