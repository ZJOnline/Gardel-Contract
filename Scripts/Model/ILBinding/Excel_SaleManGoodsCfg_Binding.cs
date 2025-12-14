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
    unsafe class Excel_SaleManGoodsCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.SaleManGoodsCfg);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("shopshellid", flag);
            app.RegisterCLRFieldGetter(field, get_shopshellid_1);
            app.RegisterCLRFieldSetter(field, set_shopshellid_1);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.SaleManGoodsCfg)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.SaleManGoodsCfg)o).id = (System.Int32)v;
        }
        static object get_shopshellid_1(ref object o)
        {
            return ((Excel.SaleManGoodsCfg)o).shopshellid;
        }
        static void set_shopshellid_1(ref object o, object v)
        {
            ((Excel.SaleManGoodsCfg)o).shopshellid = (System.Int32)v;
        }


    }
}
