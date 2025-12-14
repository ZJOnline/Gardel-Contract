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
    unsafe class Excel_ShopRefreshSpend_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ShopRefreshSpend);

            field = type.GetField("spend", flag);
            app.RegisterCLRFieldGetter(field, get_spend_0);
            app.RegisterCLRFieldSetter(field, set_spend_0);
            field = type.GetField("shoptype", flag);
            app.RegisterCLRFieldGetter(field, get_shoptype_1);
            app.RegisterCLRFieldSetter(field, set_shoptype_1);


        }



        static object get_spend_0(ref object o)
        {
            return ((Excel.ShopRefreshSpend)o).spend;
        }
        static void set_spend_0(ref object o, object v)
        {
            ((Excel.ShopRefreshSpend)o).spend = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_shoptype_1(ref object o)
        {
            return ((Excel.ShopRefreshSpend)o).shoptype;
        }
        static void set_shoptype_1(ref object o, object v)
        {
            ((Excel.ShopRefreshSpend)o).shoptype = (System.Int32)v;
        }


    }
}
