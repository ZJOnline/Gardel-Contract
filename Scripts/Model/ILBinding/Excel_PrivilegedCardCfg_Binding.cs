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
    unsafe class Excel_PrivilegedCardCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PrivilegedCardCfg);

            field = type.GetField("instantreward", flag);
            app.RegisterCLRFieldGetter(field, get_instantreward_0);
            app.RegisterCLRFieldSetter(field, set_instantreward_0);
            field = type.GetField("addcount", flag);
            app.RegisterCLRFieldGetter(field, get_addcount_1);
            app.RegisterCLRFieldSetter(field, set_addcount_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);
            field = type.GetField("rechargeproductid", flag);
            app.RegisterCLRFieldGetter(field, get_rechargeproductid_3);
            app.RegisterCLRFieldSetter(field, set_rechargeproductid_3);


        }



        static object get_instantreward_0(ref object o)
        {
            return ((Excel.PrivilegedCardCfg)o).instantreward;
        }
        static void set_instantreward_0(ref object o, object v)
        {
            ((Excel.PrivilegedCardCfg)o).instantreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_addcount_1(ref object o)
        {
            return ((Excel.PrivilegedCardCfg)o).addcount;
        }
        static void set_addcount_1(ref object o, object v)
        {
            ((Excel.PrivilegedCardCfg)o).addcount = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.PrivilegedCardCfg)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.PrivilegedCardCfg)o).id = (System.Int32)v;
        }
        static object get_rechargeproductid_3(ref object o)
        {
            return ((Excel.PrivilegedCardCfg)o).rechargeproductid;
        }
        static void set_rechargeproductid_3(ref object o, object v)
        {
            ((Excel.PrivilegedCardCfg)o).rechargeproductid = (System.Int32)v;
        }


    }
}
