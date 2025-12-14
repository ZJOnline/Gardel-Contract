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
    unsafe class ETModel_TheWarTeamManager_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarTeamManager);
            args = new Type[]{};
            method = type.GetMethod("get_CurrentUse", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_CurrentUse_0);
            args = new Type[]{};
            method = type.GetMethod("GetTeamDataList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetTeamDataList_1);
            args = new Type[]{typeof(UnityEngine.Vector2Int)};
            method = type.GetMethod("GetStationTroopInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetStationTroopInfo_2);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("RemovePetFromAllTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RemovePetFromAllTeam_3);
            args = new Type[]{};
            method = type.GetMethod("BeginGetAttackTeamDataList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, BeginGetAttackTeamDataList_4);
            args = new Type[]{typeof(ETModel.TheWarTeamData)};
            method = type.GetMethod("set_CurrentUse", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_CurrentUse_5);
            args = new Type[]{typeof(ETModel.TheWarPetInfo)};
            method = type.GetMethod("GetPetInTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetInTeam_6);

            field = type.GetField("m_env", flag);
            app.RegisterCLRFieldGetter(field, get_m_env_0);
            app.RegisterCLRFieldSetter(field, set_m_env_0);
            field = type.GetField("m_teamDict", flag);
            app.RegisterCLRFieldGetter(field, get_m_teamDict_1);
            app.RegisterCLRFieldSetter(field, set_m_teamDict_1);
            field = type.GetField("m_isInitialized", flag);
            app.RegisterCLRFieldGetter(field, get_m_isInitialized_2);
            app.RegisterCLRFieldSetter(field, set_m_isInitialized_2);


        }


        static StackObject* get_CurrentUse_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamManager instance_of_this_method = (ETModel.TheWarTeamManager)typeof(ETModel.TheWarTeamManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CurrentUse;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetTeamDataList_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamManager instance_of_this_method = (ETModel.TheWarTeamManager)typeof(ETModel.TheWarTeamManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetTeamDataList();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetStationTroopInfo_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector2Int @cellPos = (UnityEngine.Vector2Int)typeof(UnityEngine.Vector2Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarTeamManager instance_of_this_method = (ETModel.TheWarTeamManager)typeof(ETModel.TheWarTeamManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetStationTroopInfo(@cellPos);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* RemovePetFromAllTeam_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @petIdx = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarTeamManager instance_of_this_method = (ETModel.TheWarTeamManager)typeof(ETModel.TheWarTeamManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RemovePetFromAllTeam(@petIdx);

            return __ret;
        }

        static StackObject* BeginGetAttackTeamDataList_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamManager instance_of_this_method = (ETModel.TheWarTeamManager)typeof(ETModel.TheWarTeamManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.BeginGetAttackTeamDataList();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* set_CurrentUse_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamData @value = (ETModel.TheWarTeamData)typeof(ETModel.TheWarTeamData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarTeamManager instance_of_this_method = (ETModel.TheWarTeamManager)typeof(ETModel.TheWarTeamManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.CurrentUse = value;

            return __ret;
        }

        static StackObject* GetPetInTeam_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPetInfo @petInfo = (ETModel.TheWarPetInfo)typeof(ETModel.TheWarPetInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarTeamManager instance_of_this_method = (ETModel.TheWarTeamManager)typeof(ETModel.TheWarTeamManager).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetPetInTeam(@petInfo);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_m_env_0(ref object o)
        {
            return ((ETModel.TheWarTeamManager)o).m_env;
        }
        static void set_m_env_0(ref object o, object v)
        {
            ((ETModel.TheWarTeamManager)o).m_env = (ETModel.TheWarEnvironment)v;
        }
        static object get_m_teamDict_1(ref object o)
        {
            return ((ETModel.TheWarTeamManager)o).m_teamDict;
        }
        static void set_m_teamDict_1(ref object o, object v)
        {
            ((ETModel.TheWarTeamManager)o).m_teamDict = (System.Collections.Generic.Dictionary<ETModel.Proto.WarTeamType, ETModel.TheWarTeamData>)v;
        }
        static object get_m_isInitialized_2(ref object o)
        {
            return ((ETModel.TheWarTeamManager)o).m_isInitialized;
        }
        static void set_m_isInitialized_2(ref object o, object v)
        {
            ((ETModel.TheWarTeamManager)o).m_isInitialized = (System.Boolean)v;
        }


    }
}
