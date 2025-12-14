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
    unsafe class Excel_ShopConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ShopConfig);

            field = type.GetField("autorefresh", flag);
            app.RegisterCLRFieldGetter(field, get_autorefresh_0);
            app.RegisterCLRFieldSetter(field, set_autorefresh_0);
            field = type.GetField("freegetids", flag);
            app.RegisterCLRFieldGetter(field, get_freegetids_1);
            app.RegisterCLRFieldSetter(field, set_freegetids_1);
            field = type.GetField("manualrefresh", flag);
            app.RegisterCLRFieldGetter(field, get_manualrefresh_2);
            app.RegisterCLRFieldSetter(field, set_manualrefresh_2);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_3);
            app.RegisterCLRFieldSetter(field, set_id_3);
            field = type.GetField("refhcountevyday", flag);
            app.RegisterCLRFieldGetter(field, get_refhcountevyday_4);
            app.RegisterCLRFieldSetter(field, set_refhcountevyday_4);
            field = type.GetField("shopname", flag);
            app.RegisterCLRFieldGetter(field, get_shopname_5);
            app.RegisterCLRFieldSetter(field, set_shopname_5);
            field = type.GetField("showres", flag);
            app.RegisterCLRFieldGetter(field, get_showres_6);
            app.RegisterCLRFieldSetter(field, set_showres_6);
            field = type.GetField("lvlrange", flag);
            app.RegisterCLRFieldGetter(field, get_lvlrange_7);
            app.RegisterCLRFieldSetter(field, set_lvlrange_7);
            field = type.GetField("tip", flag);
            app.RegisterCLRFieldGetter(field, get_tip_8);
            app.RegisterCLRFieldSetter(field, set_tip_8);
            field = type.GetField("shopresources", flag);
            app.RegisterCLRFieldGetter(field, get_shopresources_9);
            app.RegisterCLRFieldSetter(field, set_shopresources_9);
            field = type.GetField("groupid", flag);
            app.RegisterCLRFieldGetter(field, get_groupid_10);
            app.RegisterCLRFieldSetter(field, set_groupid_10);
            field = type.GetField("shoporder", flag);
            app.RegisterCLRFieldGetter(field, get_shoporder_11);
            app.RegisterCLRFieldSetter(field, set_shoporder_11);


        }



        static object get_autorefresh_0(ref object o)
        {
            return ((Excel.ShopConfig)o).autorefresh;
        }
        static void set_autorefresh_0(ref object o, object v)
        {
            ((Excel.ShopConfig)o).autorefresh = (System.Int32)v;
        }
        static object get_freegetids_1(ref object o)
        {
            return ((Excel.ShopConfig)o).freegetids;
        }
        static void set_freegetids_1(ref object o, object v)
        {
            ((Excel.ShopConfig)o).freegetids = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_manualrefresh_2(ref object o)
        {
            return ((Excel.ShopConfig)o).manualrefresh;
        }
        static void set_manualrefresh_2(ref object o, object v)
        {
            ((Excel.ShopConfig)o).manualrefresh = (System.Int32)v;
        }
        static object get_id_3(ref object o)
        {
            return ((Excel.ShopConfig)o).id;
        }
        static void set_id_3(ref object o, object v)
        {
            ((Excel.ShopConfig)o).id = (System.Int32)v;
        }
        static object get_refhcountevyday_4(ref object o)
        {
            return ((Excel.ShopConfig)o).refhcountevyday;
        }
        static void set_refhcountevyday_4(ref object o, object v)
        {
            ((Excel.ShopConfig)o).refhcountevyday = (System.Int32)v;
        }
        static object get_shopname_5(ref object o)
        {
            return ((Excel.ShopConfig)o).shopname;
        }
        static void set_shopname_5(ref object o, object v)
        {
            ((Excel.ShopConfig)o).shopname = (System.Int32)v;
        }
        static object get_showres_6(ref object o)
        {
            return ((Excel.ShopConfig)o).showres;
        }
        static void set_showres_6(ref object o, object v)
        {
            ((Excel.ShopConfig)o).showres = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_lvlrange_7(ref object o)
        {
            return ((Excel.ShopConfig)o).lvlrange;
        }
        static void set_lvlrange_7(ref object o, object v)
        {
            ((Excel.ShopConfig)o).lvlrange = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_tip_8(ref object o)
        {
            return ((Excel.ShopConfig)o).tip;
        }
        static void set_tip_8(ref object o, object v)
        {
            ((Excel.ShopConfig)o).tip = (System.Int32)v;
        }
        static object get_shopresources_9(ref object o)
        {
            return ((Excel.ShopConfig)o).shopresources;
        }
        static void set_shopresources_9(ref object o, object v)
        {
            ((Excel.ShopConfig)o).shopresources = (System.Int32)v;
        }
        static object get_groupid_10(ref object o)
        {
            return ((Excel.ShopConfig)o).groupid;
        }
        static void set_groupid_10(ref object o, object v)
        {
            ((Excel.ShopConfig)o).groupid = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_shoporder_11(ref object o)
        {
            return ((Excel.ShopConfig)o).shoporder;
        }
        static void set_shoporder_11(ref object o, object v)
        {
            ((Excel.ShopConfig)o).shoporder = (System.Int32)v;
        }


    }
}
