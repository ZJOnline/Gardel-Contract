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
    unsafe class RoleSpineLoader_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::RoleSpineLoader);
            args = new Type[]{typeof(GameClass.RoleSex)};
            method = type.GetMethod("GetByRoleSex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetByRoleSex_0);

            field = type.GetField("LocalizieRoleSpine", flag);
            app.RegisterCLRFieldGetter(field, get_LocalizieRoleSpine_0);
            app.RegisterCLRFieldSetter(field, set_LocalizieRoleSpine_0);
            field = type.GetField("ReleaseSpine", flag);
            app.RegisterCLRFieldGetter(field, get_ReleaseSpine_1);
            app.RegisterCLRFieldSetter(field, set_ReleaseSpine_1);


        }


        static StackObject* GetByRoleSex_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.RoleSex @sex = (GameClass.RoleSex)typeof(GameClass.RoleSex).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::RoleSpineLoader instance_of_this_method = (global::RoleSpineLoader)typeof(global::RoleSpineLoader).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetByRoleSex(@sex);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_LocalizieRoleSpine_0(ref object o)
        {
            return global::RoleSpineLoader.LocalizieRoleSpine;
        }
        static void set_LocalizieRoleSpine_0(ref object o, object v)
        {
            global::RoleSpineLoader.LocalizieRoleSpine = (System.Func<global::RoleSpineLoader, UnityEngine.GameObject>)v;
        }
        static object get_ReleaseSpine_1(ref object o)
        {
            return global::RoleSpineLoader.ReleaseSpine;
        }
        static void set_ReleaseSpine_1(ref object o, object v)
        {
            global::RoleSpineLoader.ReleaseSpine = (System.Action<UnityEngine.GameObject>)v;
        }


    }
}
