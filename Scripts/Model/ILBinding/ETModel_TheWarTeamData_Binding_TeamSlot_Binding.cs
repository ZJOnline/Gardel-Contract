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
    unsafe class ETModel_TheWarTeamData_Binding_TeamSlot_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarTeamData.TeamSlot);
            args = new Type[]{};
            method = type.GetMethod("get_IsLocked", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsLocked_0);
            args = new Type[]{};
            method = type.GetMethod("get_PetIdx", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_PetIdx_1);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("SetPet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetPet_2);
            args = new Type[]{};
            method = type.GetMethod("get_SlotIndex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_SlotIndex_3);

            field = type.GetField("m_env", flag);
            app.RegisterCLRFieldGetter(field, get_m_env_0);
            app.RegisterCLRFieldSetter(field, set_m_env_0);


        }


        static StackObject* get_IsLocked_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamData.TeamSlot instance_of_this_method = (ETModel.TheWarTeamData.TeamSlot)typeof(ETModel.TheWarTeamData.TeamSlot).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsLocked;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_PetIdx_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamData.TeamSlot instance_of_this_method = (ETModel.TheWarTeamData.TeamSlot)typeof(ETModel.TheWarTeamData.TeamSlot).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.PetIdx;

            __ret->ObjectType = ObjectTypes.Long;
            *(long*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* SetPet_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @petIdx = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarTeamData.TeamSlot instance_of_this_method = (ETModel.TheWarTeamData.TeamSlot)typeof(ETModel.TheWarTeamData.TeamSlot).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetPet(@petIdx);

            return __ret;
        }

        static StackObject* get_SlotIndex_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamData.TeamSlot instance_of_this_method = (ETModel.TheWarTeamData.TeamSlot)typeof(ETModel.TheWarTeamData.TeamSlot).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SlotIndex;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }


        static object get_m_env_0(ref object o)
        {
            return ((ETModel.TheWarTeamData.TeamSlot)o).m_env;
        }
        static void set_m_env_0(ref object o, object v)
        {
            ((ETModel.TheWarTeamData.TeamSlot)o).m_env = (ETModel.TheWarEnvironment)v;
        }


    }
}
