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
    unsafe class ETModel_TheWarPetPool_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarPetPool);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("GetPetInfoByPetIdx", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetInfoByPetIdx_0);
            args = new Type[]{};
            method = type.GetMethod("GetPetPoolInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetPoolInfo_1);
            args = new Type[]{typeof(System.Collections.Generic.IList<ETModel.Proto.WarPetData>)};
            method = type.GetMethod("UpdatePetData", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UpdatePetData_2);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("SetPetAddCoolDown", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetPetAddCoolDown_3);
            args = new Type[]{};
            method = type.GetMethod("UpdatePetHasSlotRedPoint", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UpdatePetHasSlotRedPoint_4);
            args = new Type[]{};
            method = type.GetMethod("get_BanishTime", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_BanishTime_5);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("GetPetAddCoolDown", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetAddCoolDown_6);
            args = new Type[]{typeof(ETModel.TheWarPetInfo)};
            method = type.GetMethod("GetPetIndex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetIndex_7);

            field = type.GetField("m_petInfoList", flag);
            app.RegisterCLRFieldGetter(field, get_m_petInfoList_0);
            app.RegisterCLRFieldSetter(field, set_m_petInfoList_0);
            field = type.GetField("m_env", flag);
            app.RegisterCLRFieldGetter(field, get_m_env_1);
            app.RegisterCLRFieldSetter(field, set_m_env_1);
            field = type.GetField("m_banishedPetIdx", flag);
            app.RegisterCLRFieldGetter(field, get_m_banishedPetIdx_2);
            app.RegisterCLRFieldSetter(field, set_m_banishedPetIdx_2);


        }


        static StackObject* GetPetInfoByPetIdx_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @petIdx = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPetPool instance_of_this_method = (ETModel.TheWarPetPool)typeof(ETModel.TheWarPetPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetPetInfoByPetIdx(@petIdx);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetPetPoolInfo_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPetPool instance_of_this_method = (ETModel.TheWarPetPool)typeof(ETModel.TheWarPetPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetPetPoolInfo();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* UpdatePetData_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Collections.Generic.IList<ETModel.Proto.WarPetData> @petList = (System.Collections.Generic.IList<ETModel.Proto.WarPetData>)typeof(System.Collections.Generic.IList<ETModel.Proto.WarPetData>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPetPool instance_of_this_method = (ETModel.TheWarPetPool)typeof(ETModel.TheWarPetPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UpdatePetData(@petList);

            return __ret;
        }

        static StackObject* SetPetAddCoolDown_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @petIdx = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPetPool instance_of_this_method = (ETModel.TheWarPetPool)typeof(ETModel.TheWarPetPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetPetAddCoolDown(@petIdx);

            return __ret;
        }

        static StackObject* UpdatePetHasSlotRedPoint_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPetPool instance_of_this_method = (ETModel.TheWarPetPool)typeof(ETModel.TheWarPetPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UpdatePetHasSlotRedPoint();

            return __ret;
        }

        static StackObject* get_BanishTime_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPetPool instance_of_this_method = (ETModel.TheWarPetPool)typeof(ETModel.TheWarPetPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BanishTime;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* GetPetAddCoolDown_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @petIdx = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPetPool instance_of_this_method = (ETModel.TheWarPetPool)typeof(ETModel.TheWarPetPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetPetAddCoolDown(@petIdx);

            __ret->ObjectType = ObjectTypes.Float;
            *(float*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* GetPetIndex_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPetInfo @dataContext = (ETModel.TheWarPetInfo)typeof(ETModel.TheWarPetInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarPetPool instance_of_this_method = (ETModel.TheWarPetPool)typeof(ETModel.TheWarPetPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetPetIndex(@dataContext);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }


        static object get_m_petInfoList_0(ref object o)
        {
            return ((ETModel.TheWarPetPool)o).m_petInfoList;
        }
        static void set_m_petInfoList_0(ref object o, object v)
        {
            ((ETModel.TheWarPetPool)o).m_petInfoList = (System.Collections.Generic.List<ETModel.TheWarPetInfo>)v;
        }
        static object get_m_env_1(ref object o)
        {
            return ((ETModel.TheWarPetPool)o).m_env;
        }
        static void set_m_env_1(ref object o, object v)
        {
            ((ETModel.TheWarPetPool)o).m_env = (ETModel.TheWarEnvironment)v;
        }
        static object get_m_banishedPetIdx_2(ref object o)
        {
            return ((ETModel.TheWarPetPool)o).m_banishedPetIdx;
        }
        static void set_m_banishedPetIdx_2(ref object o, object v)
        {
            ((ETModel.TheWarPetPool)o).m_banishedPetIdx = (System.Collections.Generic.Dictionary<System.Int64, System.DateTime>)v;
        }


    }
}
