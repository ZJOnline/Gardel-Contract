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
    unsafe class WarTile_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::WarTile);
            args = new Type[]{typeof(UnityEngine.Tilemaps.Tilemap)};
            method = type.GetMethod("set_HostTile", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_HostTile_0);
            args = new Type[]{typeof(UnityEngine.Vector3Int)};
            method = type.GetMethod("set_CurrentPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_CurrentPos_1);

            field = type.GetField("StaticTile", flag);
            app.RegisterCLRFieldGetter(field, get_StaticTile_0);
            app.RegisterCLRFieldSetter(field, set_StaticTile_0);


        }


        static StackObject* set_HostTile_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Tilemaps.Tilemap @value = (UnityEngine.Tilemaps.Tilemap)typeof(UnityEngine.Tilemaps.Tilemap).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::WarTile instance_of_this_method = (global::WarTile)typeof(global::WarTile).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.HostTile = value;

            return __ret;
        }

        static StackObject* set_CurrentPos_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector3Int @value = (UnityEngine.Vector3Int)typeof(UnityEngine.Vector3Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::WarTile instance_of_this_method = (global::WarTile)typeof(global::WarTile).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.CurrentPos = value;

            return __ret;
        }


        static object get_StaticTile_0(ref object o)
        {
            return ((global::WarTile)o).StaticTile;
        }
        static void set_StaticTile_0(ref object o, object v)
        {
            ((global::WarTile)o).StaticTile = (System.Boolean)v;
        }


    }
}
