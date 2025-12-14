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
    unsafe class RoleSpineLoader_Binding_PrefabSetting_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::RoleSpineLoader.PrefabSetting);

            field = type.GetField("PrefabName", flag);
            app.RegisterCLRFieldGetter(field, get_PrefabName_0);
            app.RegisterCLRFieldSetter(field, set_PrefabName_0);
            field = type.GetField("LocalPosition", flag);
            app.RegisterCLRFieldGetter(field, get_LocalPosition_1);
            app.RegisterCLRFieldSetter(field, set_LocalPosition_1);
            field = type.GetField("LocalScale", flag);
            app.RegisterCLRFieldGetter(field, get_LocalScale_2);
            app.RegisterCLRFieldSetter(field, set_LocalScale_2);


        }



        static object get_PrefabName_0(ref object o)
        {
            return ((global::RoleSpineLoader.PrefabSetting)o).PrefabName;
        }
        static void set_PrefabName_0(ref object o, object v)
        {
            ((global::RoleSpineLoader.PrefabSetting)o).PrefabName = (System.String)v;
        }
        static object get_LocalPosition_1(ref object o)
        {
            return ((global::RoleSpineLoader.PrefabSetting)o).LocalPosition;
        }
        static void set_LocalPosition_1(ref object o, object v)
        {
            ((global::RoleSpineLoader.PrefabSetting)o).LocalPosition = (UnityEngine.Vector3)v;
        }
        static object get_LocalScale_2(ref object o)
        {
            return ((global::RoleSpineLoader.PrefabSetting)o).LocalScale;
        }
        static void set_LocalScale_2(ref object o, object v)
        {
            ((global::RoleSpineLoader.PrefabSetting)o).LocalScale = (UnityEngine.Vector3)v;
        }


    }
}
