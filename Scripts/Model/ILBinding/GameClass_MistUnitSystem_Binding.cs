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
    unsafe class GameClass_MistUnitSystem_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.MistUnitSystem);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("GetUnitById", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetUnitById_0);
            args = new Type[]{};
            method = type.GetMethod("get_GuideTaskUnitList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_GuideTaskUnitList_1);
            args = new Type[]{};
            method = type.GetMethod("GetAllUnit", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetAllUnit_2);
            args = new Type[]{};
            method = type.GetMethod("GetAllUnitsShowInMiniMap", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetAllUnitsShowInMiniMap_3);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("GetPlayerUnitByPlayerId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPlayerUnitByPlayerId_4);

            field = type.GetField("UnitViewDictRef", flag);
            app.RegisterCLRFieldGetter(field, get_UnitViewDictRef_0);
            app.RegisterCLRFieldSetter(field, set_UnitViewDictRef_0);


        }


        static StackObject* GetUnitById_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @unitId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistUnitSystem instance_of_this_method = (GameClass.MistUnitSystem)typeof(GameClass.MistUnitSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetUnitById(@unitId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_GuideTaskUnitList_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistUnitSystem instance_of_this_method = (GameClass.MistUnitSystem)typeof(GameClass.MistUnitSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GuideTaskUnitList;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetAllUnit_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistUnitSystem instance_of_this_method = (GameClass.MistUnitSystem)typeof(GameClass.MistUnitSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetAllUnit();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetAllUnitsShowInMiniMap_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistUnitSystem instance_of_this_method = (GameClass.MistUnitSystem)typeof(GameClass.MistUnitSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetAllUnitsShowInMiniMap();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetPlayerUnitByPlayerId_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @playerId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistUnitSystem instance_of_this_method = (GameClass.MistUnitSystem)typeof(GameClass.MistUnitSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetPlayerUnitByPlayerId(@playerId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_UnitViewDictRef_0(ref object o)
        {
            return ((GameClass.MistUnitSystem)o).UnitViewDictRef;
        }
        static void set_UnitViewDictRef_0(ref object o, object v)
        {
            ((GameClass.MistUnitSystem)o).UnitViewDictRef = (System.Collections.Generic.Dictionary<GameClass.MistUnit, GameClass.UnitViewer>)v;
        }


    }
}
