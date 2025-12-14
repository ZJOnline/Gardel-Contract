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
    unsafe class Excel_Recharge_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.Recharge);

            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_0);
            app.RegisterCLRFieldSetter(field, set_icon_0);
            field = type.GetField("rechargeamount2", flag);
            app.RegisterCLRFieldGetter(field, get_rechargeamount2_1);
            app.RegisterCLRFieldSetter(field, set_rechargeamount2_1);
            field = type.GetField("rechargeamount", flag);
            app.RegisterCLRFieldGetter(field, get_rechargeamount_2);
            app.RegisterCLRFieldSetter(field, set_rechargeamount_2);


        }



        static object get_icon_0(ref object o)
        {
            return ((Excel.Recharge)o).icon;
        }
        static void set_icon_0(ref object o, object v)
        {
            ((Excel.Recharge)o).icon = (System.String)v;
        }
        static object get_rechargeamount2_1(ref object o)
        {
            return ((Excel.Recharge)o).rechargeamount2;
        }
        static void set_rechargeamount2_1(ref object o, object v)
        {
            ((Excel.Recharge)o).rechargeamount2 = (System.Int32)v;
        }
        static object get_rechargeamount_2(ref object o)
        {
            return ((Excel.Recharge)o).rechargeamount;
        }
        static void set_rechargeamount_2(ref object o, object v)
        {
            ((Excel.Recharge)o).rechargeamount = (System.Int32)v;
        }


    }
}
