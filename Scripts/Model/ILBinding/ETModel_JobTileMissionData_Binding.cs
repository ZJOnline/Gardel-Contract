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
    unsafe class ETModel_JobTileMissionData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.JobTileMissionData);
            args = new Type[]{};
            method = type.GetMethod("get_MissionDes", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MissionDes_0);
            args = new Type[]{};
            method = type.GetMethod("get_Addition", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Addition_1);
            args = new Type[]{};
            method = type.GetMethod("get_MaxStep", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MaxStep_2);

            field = type.GetField("CurrentStep", flag);
            app.RegisterCLRFieldGetter(field, get_CurrentStep_0);
            app.RegisterCLRFieldSetter(field, set_CurrentStep_0);

            args = new Type[]{typeof(System.Int32), typeof(Excel.TheWarTargetConfig)};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* get_MissionDes_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.JobTileMissionData instance_of_this_method = (ETModel.JobTileMissionData)typeof(ETModel.JobTileMissionData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MissionDes;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_Addition_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.JobTileMissionData instance_of_this_method = (ETModel.JobTileMissionData)typeof(ETModel.JobTileMissionData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.Addition;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_MaxStep_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.JobTileMissionData instance_of_this_method = (ETModel.JobTileMissionData)typeof(ETModel.JobTileMissionData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MaxStep;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }


        static object get_CurrentStep_0(ref object o)
        {
            return ((ETModel.JobTileMissionData)o).CurrentStep;
        }
        static void set_CurrentStep_0(ref object o, object v)
        {
            ((ETModel.JobTileMissionData)o).CurrentStep = (System.Int32)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);
            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            Excel.TheWarTargetConfig @conf = (Excel.TheWarTargetConfig)typeof(Excel.TheWarTargetConfig).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @missionId = ptr_of_this_method->Value;


            var result_of_this_method = new ETModel.JobTileMissionData(@missionId, @conf);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
