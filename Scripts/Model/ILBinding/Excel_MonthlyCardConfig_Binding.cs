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
    unsafe class Excel_MonthlyCardConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MonthlyCardConfig);

            field = type.GetField("rechargeproductid", flag);
            app.RegisterCLRFieldGetter(field, get_rechargeproductid_0);
            app.RegisterCLRFieldSetter(field, set_rechargeproductid_0);
            field = type.GetField("price", flag);
            app.RegisterCLRFieldGetter(field, get_price_1);
            app.RegisterCLRFieldSetter(field, set_price_1);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_2);
            app.RegisterCLRFieldSetter(field, set_icon_2);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_3);
            app.RegisterCLRFieldSetter(field, set_name_3);
            field = type.GetField("tips", flag);
            app.RegisterCLRFieldGetter(field, get_tips_4);
            app.RegisterCLRFieldSetter(field, set_tips_4);
            field = type.GetField("quality", flag);
            app.RegisterCLRFieldGetter(field, get_quality_5);
            app.RegisterCLRFieldSetter(field, set_quality_5);
            field = type.GetField("desc_tips", flag);
            app.RegisterCLRFieldGetter(field, get_desc_tips_6);
            app.RegisterCLRFieldSetter(field, set_desc_tips_6);


        }



        static object get_rechargeproductid_0(ref object o)
        {
            return ((Excel.MonthlyCardConfig)o).rechargeproductid;
        }
        static void set_rechargeproductid_0(ref object o, object v)
        {
            ((Excel.MonthlyCardConfig)o).rechargeproductid = (System.Int32)v;
        }
        static object get_price_1(ref object o)
        {
            return ((Excel.MonthlyCardConfig)o).price;
        }
        static void set_price_1(ref object o, object v)
        {
            ((Excel.MonthlyCardConfig)o).price = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_icon_2(ref object o)
        {
            return ((Excel.MonthlyCardConfig)o).icon;
        }
        static void set_icon_2(ref object o, object v)
        {
            ((Excel.MonthlyCardConfig)o).icon = (System.String)v;
        }
        static object get_name_3(ref object o)
        {
            return ((Excel.MonthlyCardConfig)o).name;
        }
        static void set_name_3(ref object o, object v)
        {
            ((Excel.MonthlyCardConfig)o).name = (System.Int32)v;
        }
        static object get_tips_4(ref object o)
        {
            return ((Excel.MonthlyCardConfig)o).tips;
        }
        static void set_tips_4(ref object o, object v)
        {
            ((Excel.MonthlyCardConfig)o).tips = (System.Int32)v;
        }
        static object get_quality_5(ref object o)
        {
            return ((Excel.MonthlyCardConfig)o).quality;
        }
        static void set_quality_5(ref object o, object v)
        {
            ((Excel.MonthlyCardConfig)o).quality = (System.Int32)v;
        }
        static object get_desc_tips_6(ref object o)
        {
            return ((Excel.MonthlyCardConfig)o).desc_tips;
        }
        static void set_desc_tips_6(ref object o, object v)
        {
            ((Excel.MonthlyCardConfig)o).desc_tips = (System.Int32)v;
        }


    }
}
